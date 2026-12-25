using System.Net;
using System.Net.Http.Json;
using TikCoreModelsProxy;
using TikMatchWebShare;

namespace WebShareProxy;

public class WebShare : IWebShare
{
    readonly IHttpClientFactory _clientFactory;
    private string? _ProxyApiUrl = string.Empty;
    private string? _WebShareSecretKey = string.Empty;

    public WebShare(IHttpClientFactory clientFactory, string ProxyApiUrl, string WebShareSecretKey)
    {
        _clientFactory = clientFactory;
        _ProxyApiUrl = ProxyApiUrl;
        _WebShareSecretKey = WebShareSecretKey;
    }


    public async Task<ProxyList?> GetWebShareProxiesAsync(int? start , int? end)
    {

        var client = _clientFactory.CreateClient("WebClient");
        client.DefaultRequestHeaders.Add("Authorization", $"{_WebShareSecretKey}");
        
        return await client.GetFromJsonAsync<ProxyList>(_ProxyApiUrl);
    }

    public async Task<List<AuthenticatedProxy>?> GetAuthenticatedProxiesAsync(int? start, int? end)
    {
        var proxies = await GetWebShareProxiesAsync(start, end) ?? throw new NullReferenceException("Proxies not found"); ;

        return proxies?.Results.Select(x => new AuthenticatedProxy
        {
            proxy = new Uri($"http://{x.IpAddress}:{x.Port}"),
            credentials = new NetworkCredential(x.Username, x.Password)
            
        }).ToList();
    }
}