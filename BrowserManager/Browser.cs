using System.Collections.Concurrent;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading.Channels;
using System.Threading.Tasks;
using Microsoft.Playwright;
using Serilog;

namespace Browser;

public class BrowserSession
{
    public IBrowserContext? Context { get; set; }  
    public IPage? Page { get; set; }
    public string SessionId { get; set; } = string.Empty;
    public bool IsConnected { get; set; } = false;
    public DateTime? LastUsed { get; set; }
    public DateTime? DisconnectedAt { get; set; }

    public ConcurrentDictionary<string, byte> Connections = [];

    public CancellationTokenSource? SessionCts { get; set; } = default!;
    public CancellationTokenSource? StreamCts { get; set; } = default!;

    public Channel<byte[]> SessionFrameChannel { get; set; }

    private readonly int TargetFps = 50;
    private int StreamStarted = 0;

    private Task? _StreamTask;


    public BrowserSession()
    {
        SessionFrameChannel = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = true
        });
    }


    public async Task StartStreamAsync(CancellationToken ct)
    {
        if (Interlocked.Exchange(ref StreamStarted, 1) == 1)
            return;
        try
        {
            if (_StreamTask is { IsCompleted: true }) return;
            StreamCts?.Dispose();

            var cts = new CancellationTokenSource();
            var combinedcts = CancellationTokenSource.CreateLinkedTokenSource(cts.Token, ct);
            StreamCts = combinedcts;

            _StreamTask = RunStreamAsync(combinedcts.Token);

        }catch(Exception ex)
        {
              Log.Logger.Error($"{ex.ToString}");
        }
    }

    private async Task RunStreamAsync(CancellationToken cts)
    {
        try
        {
            await foreach (var frame in GetSessionFrameStreams(cts))
            {
                if (frame.Length <= 0 || frame == null)
                    continue;

                await SessionFrameChannel.Writer.WriteAsync(frame, cts);
            }
        }
        catch (OperationCanceledException) when (cts.IsCancellationRequested)
        {
            Log.Logger.Warning("Stream was stopped normally.. ");
        }
        catch (Exception ex)
        {
            Log.Logger.Error($"{ex.ToString}");
        }

    }



    public async Task StopStream()
    {
        if (Interlocked.Exchange(ref StreamStarted, 0) == 0)
            return;
        try
        {
            if(StreamCts is null) return; 

            StreamCts.Cancel();
            if(_StreamTask is not null)
               await _StreamTask; 

            StreamCts.Dispose();
            StreamCts = null;
            _StreamTask = null; 

        }
        catch (Exception ex)
        {
            Log.Logger.Error($"{ex.ToString}");
        }
    }


    public async Task CloseSession()
    {
        try
        {
            await StopStream();
            if (Page != null)
                await Page.Context.DisposeAsync();


            SessionFrameChannel.Writer.TryComplete();
        }
        catch (Exception ex)
        {
            Log.Logger.Error(ex, "Error while trying to close session with Id {SessionId}", SessionId);
        }
    }


    private async IAsyncEnumerable<byte[]> GetSessionFrameStreams([EnumeratorCancellation] CancellationToken cts)
    {

        while (!cts.IsCancellationRequested)
        {
            var stopwatch = Stopwatch.StartNew();
            byte[] screenshot = null!;
            try
            {

                if (Page == null || Page.IsClosed)
                {
                    await Task.Delay(500, cts);
                    continue;
                }

                await Page.SetViewportSizeAsync(450, 720);

                screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Type = ScreenshotType.Jpeg,
                     
                    FullPage = false,
                    Quality = 60,
                    Scale =  ScreenshotScale.Css
                });

                if (screenshot.Length == 0 || screenshot == null)
                {
                    await Task.Delay(500, cts);
                    continue;
                }
            }

            catch (OperationCanceledException)
            {
                Log.Logger.Warning("Stream stoppped normally for browser with ID: {SessionId}", SessionId);
            }
            catch (PlaywrightException ex)
            {
                Log.Logger.Error(ex, "Error while trying to get session frame Id {SessionId}", SessionId);
            }
            catch (Exception ex)
            {
                Log.Logger.Fatal(ex, "Error while trying to get session frame Id {SessionId}", SessionId);
            }

            yield return screenshot;

            var frametime = 1000 / TargetFps;
            var elaspedtime = (int)stopwatch.ElapsedMilliseconds;

            var delay = frametime - elaspedtime;
            if (delay > 0)
                await Task.Delay(delay, cts);
        }

    }
}
