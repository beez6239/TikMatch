
using System.Collections.Concurrent;
using System.Net;
using HttpRequestClone;
using Polly;
using TikCoreModelsProxy;
using TiKMatcherHttpHandler;
using TikMatchWebShare;

namespace FinderProxyPool;

public class ProxyPool : IProxyPool
{
     readonly ConcurrentDictionary<ProxyClient, object> _handlers = [];
     readonly ConcurrentDictionary<ProxyClient, object> _deadProxies = [];
     readonly ConcurrentDictionary<ProxyClient, object> _hotProxies = [];

     long _count = -1;
     readonly int MaxRetry = 30;
     readonly IHttpClientFactory _clientfactory;
     readonly IWebShare _webshare;
     readonly SemaphoreSlim _Lock = new (1,1);


    public ProxyPool(IHttpClientFactory clientfactory, IWebShare webshare)
    {
        _webshare = webshare;
        _clientfactory = clientfactory;
    }

    public async Task<List<ProxyClient>> GetAvailableClientHandlers()
    {
        List<AuthenticatedProxy>? proxies = [];

        try
        {
            proxies = await _webshare.GetAuthenticatedProxiesAsync(null, null);
        }
        catch (Exception ex)
        {
            Console.WriteLine(ex.Message);
        }

        if (proxies != null && proxies.Count > 0)
        {
            return [ ..proxies.Select(x =>
            {

                string? Username = x.credentials?.UserName;
                string? Password = x.credentials?.Password;


                var socket = new SocketsHttpHandler
                {
                    MaxConnectionsPerServer = 100,
                    PooledConnectionLifetime = TimeSpan.FromMinutes(5),
                    EnableMultipleHttp2Connections = true,
                    UseProxy = true,
                    AutomaticDecompression = DecompressionMethods.GZip | DecompressionMethods.Deflate | DecompressionMethods.Brotli,
                    Proxy = new WebProxy
                    {
                        Address = new Uri($"http://{x.proxy?.Host}:{x.proxy?.Port}"),
                        Credentials = new NetworkCredential
                        {
                            UserName = Username,
                            Password = Password
                        }
                    },
                };


                var firewall = new HttpCustomHandler(){ InnerHandler = socket};

                return new ProxyClient
                {
                    Client = new HttpClient(firewall),
                    FailedCount = 0,
                    LastUpdated = DateTime.UtcNow,
                    IpAddress = x.proxy?.Host ?? string.Empty, 
                     Credentials = new NetworkCredential{
                          UserName = Username, Password = Password
                     }
                };

            })];
        }
        return [];
    }
 

    public async ValueTask<ProxyClient?> GetNetProxy()
    {
        try
        {
            if (_handlers.IsEmpty)
            {
                await InitHandler();
            }

            var handlercopy = _handlers.Keys.ToList();
            int totalproxies = handlercopy.Count;

            if (totalproxies <= 0) return null;

            long ticket = Interlocked.Increment(ref _count);
            for (int i = 0; i < totalproxies; i++)
            {
                var robin = (int)((ticket + i) % handlercopy.Count);
                if (!_deadProxies.TryGetValue(handlercopy[robin], out _)) return handlercopy[robin];
            }

            throw new InvalidOperationException("All proxies are dead... ");

        }
        catch (Exception ex)

        {
            Console.WriteLine(ex?.InnerException?.Message);
            return null;
        }

    }

    // private void TrackStatus(DelegateResult<HttpResponseMessage> result, ProxyClient proxy)
    // {
    //     var response = result.Result;
    //     if (response.IsSuccessStatusCode)
    //     {
    //         UpdateSuccessCount(proxy);
    //         TelemetryData.SuccessfulRequestsCounter.Add(1, TelemetryData.GetTagList(proxy.IpAddress, (int)response.StatusCode));
    //     }else

    //     if (response.StatusCode == HttpStatusCode.BadGateway || response.StatusCode == HttpStatusCode.Forbidden)
    //     {
    //         UpdateFailedCount(proxy);
    //         TelemetryData.OtherFailedRequestsCounter.Add(1, TelemetryData.GetTagList(proxy.IpAddress, (int)response.StatusCode));

    //     }else

    //     if (response.StatusCode == HttpStatusCode.TooManyRequests)
    //     {
    //         MarkProxyAsHot(proxy);
    //         TelemetryData.TooManyRequestCounter.Add(1, TelemetryData.GetTagList(proxy.IpAddress, (int)response.StatusCode));
    //     }else

    //     if (response.StatusCode == HttpStatusCode.ProxyAuthenticationRequired)
    //     {
    //         MarkProxyAsHot(proxy);
    //         TelemetryData.AuthenticationFailedCounter.Add(1, TelemetryData.GetTagList(proxy.IpAddress, (int)response.StatusCode));
    //     }
    // }






    private void MarkProxyAsDead(ProxyClient client)
    {
        Interlocked.Exchange(ref client.IsDead, true);
        client.LastUpdated = DateTime.UtcNow;
        _deadProxies.TryAdd(client, 0);
        _handlers.TryRemove(client, out _);
        //  TelemetryData.ProxyDeadCounter.Add(1, new TagList { { "Ip", $"{client.IpAddress}" } });

    }

    public async Task InitHandler()
    {
        await _Lock.WaitAsync();
        try
        {
            if (_handlers.IsEmpty)
            {
                var proxies = await GetAvailableClientHandlers() ?? throw new InvalidOperationException("No proxies found... ");
                foreach (var proxy in proxies)
                {
                    _handlers.TryAdd(proxy, 0);
                }
                Console.WriteLine($"{proxies.Count} proxies found... ");
            }
        }
        finally
        {
            _Lock.Release();
        }
    }



    public void RestoreProxy(ProxyClient client)
    {
        Interlocked.Exchange(ref client.IsDead, false);
        Interlocked.Exchange(ref client.Hot, false);
        client.LastUpdated = DateTime.UtcNow;
        Interlocked.Exchange(ref client.FailedCount, 0);

        _deadProxies.TryRemove(client, out _);
        _hotProxies.TryRemove(client, out _);

        _handlers.TryAdd(client, 0);
        //  TelemetryData.ProxyRestoreCounter.Add(1, new TagList{{"Ip", $"{client.IpAddress}"}});
       
       
    }

    private void MarkProxyAsHot(ProxyClient client)
    {

        Interlocked.Exchange(ref client.Hot, true);
        client.LastUpdated = DateTime.UtcNow;

        Interlocked.Increment(ref client.HotCount);
        _hotProxies.TryAdd(client, 0);

        _handlers.TryRemove(client, out _);
        // TelemetryData.ProxyHotCounter.Add(1, new TagList { { "Ip", $"{client.IpAddress}" } });

    }

    public async Task<HttpResponseMessage> ProxySendAsync(HttpRequestMessage request, List<string> useragent, CancellationToken ct)
    {
      
        var policy = RetryPolicy() ?? throw new NullReferenceException("Retry policy is null");

        var polly = new Context();

        return await policy.ExecuteAsync(async (context) =>
        {
            var proxy = await GetNetProxy();

            //assign current proxy to context
            context["Proxy"] = proxy;
            var client = proxy != null ? proxy.Client : _clientfactory.CreateClient("WebClient");

            //deep copy
            var newrequest = HttpClone.CloneHttpMessage(request, useragent);

            //short cts for slow proxies 
            using var proxtcts = new CancellationTokenSource(TimeSpan.FromSeconds(20));

            //link with global cts
            using var combinedcts = CancellationTokenSource.CreateLinkedTokenSource(proxtcts.Token, ct);



            // try
            // {

                if (client == null) throw new InvalidOperationException("Http handler not found");
                HttpResponseMessage? response = null;
              
            //     //telemetry 
            //     using (var activity = TelemetryData._activitySource.StartActivity(TelemetryData.ActivitySourceName, ActivityKind.Client))
            //     {
            //         activity?.SetTag("schema", "http");
            //         activity?.SetTag("type", "proxy");
            //         var stopwatch = Stopwatch.StartNew();
            //         try
            //         {
            //             response = await client.SendAsync(newrequest, HttpCompletionOption.ResponseHeadersRead, combinedcts.Token);
            //         }
            //         catch (OperationCanceledException) when (proxtcts.IsCancellationRequested)
            //         {
            //             if (proxy != null) UpdateFailedCount(proxy);
            //             throw new TimeoutException("Proxy Request Timeout.. ");
            //         }
            //         catch (Exception ex)
            //         {
            //             activity?.SetStatus(ActivityStatusCode.Error, ex.Message);
            //             activity?.AddException(ex);
            //             throw;
            //         }
            //         finally
            //         {
            //             TelemetryData.AverageTimePerRequestGram.Record(stopwatch.ElapsedMilliseconds);
            //             stopwatch.Stop();
            //         }

            //     }
                return response!;
            // }
            // catch (Exception)
            // {
            //     if (proxy != null) UpdateFailedCount(proxy);
            //     throw;
            // }

        }, polly);

    }

    public void UpdateFailedCount(ProxyClient client)
    {

        var count = Interlocked.Increment(ref client.FailedCount);
        if (count >= MaxRetry)
        {
            MarkProxyAsDead(client);
        }
    }


    static void UpdateSuccessCount(ProxyClient client)
    {
        Interlocked.Exchange(ref client.FailedCount, 0);
    }


    protected virtual IAsyncPolicy<HttpResponseMessage> RetryPolicy()
    {
        return Policy<HttpResponseMessage>.Handle<HttpRequestException>()
       .Or<TimeoutException>()
       .OrResult(r => r.StatusCode == HttpStatusCode.RequestTimeout || r.StatusCode == HttpStatusCode.Forbidden
                  || r.StatusCode == HttpStatusCode.MethodNotAllowed || r.StatusCode == HttpStatusCode.TooManyRequests || r.StatusCode == HttpStatusCode.ProxyAuthenticationRequired
       )

       .WaitAndRetryAsync(3, retries => TimeSpan.FromSeconds(Math.Pow(1, retries)), onRetryAsync: (delegateResult, sleepduration, context) =>
       {
           string DefaultError = "Network Error";

           string StatusCode = string.Empty;

           if (delegateResult.Result != null)
           {

               StatusCode = ((int)delegateResult.Result.StatusCode).ToString();
               DefaultError = delegateResult.Result.ReasonPhrase ?? "Bad Status Code";
           }
           else if (delegateResult.Exception != null)
           {

               DefaultError = delegateResult.Exception.InnerException?.Message ?? delegateResult.Exception.Message;

               if (context.TryGetValue("Proxy", out var p) && p is ProxyClient proxy)
               {
                //    TrackStatus(delegateResult, proxy);
               }
           }


           Console.WriteLine($"{DefaultError} . {StatusCode} ");

           return Task.CompletedTask;

       });

    }

    public List<ProxyClient> GetDeadProxies()
    {
       return [.._deadProxies.Keys];
    }

    public List<ProxyClient> GetHotProxies()
    {
        return [.. _hotProxies.Keys];
    }

    public int GetLiveProxyCount()
    {
        return _handlers.Count;
    }
}