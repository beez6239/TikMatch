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

    public CancellationTokenSource SessionCts { get; set; } = default!;
    public CancellationTokenSource StreamCts { get; set; } = default!;

    public Channel<byte[]> SessionFrameChannel { get; set; }

    private readonly int TargetFps = 50;
    private int StreamStarted = 0;

    private Task _StreamTask;


    public BrowserSession()
    {
        SessionFrameChannel = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = true
        });
    }


    public async Task StartStreamAsync()
    {
        if (Interlocked.Exchange(ref StreamStarted, 1) == 1)
            return;
        try
        {
            if (_StreamTask is { IsCompleted: true }) return;

            StreamCts.Dispose();

            var cts = new CancellationTokenSource();
            StreamCts = cts;

            _StreamTask = RunStreamAsync(cts.Token);
        }
        finally
        {

        }



    }



    public async Task RunStreamAsync(CancellationToken cts)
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



    public void StopStream()
    {
        if (Interlocked.Exchange(ref StreamStarted, 0) == 0)
            return;
        try
        {
            StreamCts.Cancel();
            StreamCts.Dispose();

        }
        catch (Exception ex)
        {
            Log.Logger.Error($"{ex.ToString}");
        }
        finally
        {
            SessionFrameChannel.Writer.TryComplete();
        }
    }



    public async Task CloseSession()
    {
        if (Page == null) return;
        try
        {
            await Page.Context.CloseAsync();
            SessionCts.Cancel();
            SessionCts.Dispose();

            DisconnectedAt = DateTime.UtcNow;
            IsConnected = false;

        }
        catch (Exception ex)
        {
            Log.Logger.Error($"{ex.ToString}");
        }
    }



    public async IAsyncEnumerable<byte[]> GetSessionFrameStreams([EnumeratorCancellation] CancellationToken cts)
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

                screenshot = await Page.ScreenshotAsync(new PageScreenshotOptions
                {
                    Type = ScreenshotType.Jpeg,
                    FullPage = true,
                    Quality = 60
                });

                if (screenshot.Length == 0 || screenshot == null)
                {
                    await Task.Delay(500, cts);
                    continue;
                }
            }

            catch (OperationCanceledException)
            {
                Log.Logger.Warning($"Stream stoppped normally for browser with ID: [{SessionId}] ");
            }
            catch (PlaywrightException ex)
            {
                Log.Logger.Error($"{ex.ToString}");
            }
            catch (Exception ex)
            {
                Log.Logger.Fatal($"{ex.ToString}");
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
