using System.Threading.Channels;
using Browser;
using ContractsTikMatchhub;
using Microsoft.Playwright;
using Microsoft.AspNetCore.SignalR;
using TikMatchBrowserManager;
using Serilog;
using ContractsTasksRunner;
using TikMatchWebDtos;

namespace SignaRStream;

public class StreamHub : Hub
{
    private readonly IBrowserManager _manager;
    private readonly ITaskRunner _runner;
    public StreamHub(IBrowserManager manager, ITaskRunner runner)
    {
        _manager = manager;
        _runner = runner;
    }

    public async Task AddSessionToGroupHub(string sessionId)
    {
        await Groups.AddToGroupAsync(Context.ConnectionId, sessionId);
    }

    public async Task DisconnectSessionStream(string sessionId)
    {
        var sessionobject =  _manager.GetSessionById(sessionId);
        if(sessionobject is BrowserSession session)
        {
            session.IsConnected = false;
            session.DisconnectedAt = DateTime.UtcNow;
        }
    }


    public ChannelReader<byte[]> RequestStream(string sessionId, string StartUrl)
    {
        var connectionId = Context.ConnectionId;
        if (string.IsNullOrEmpty(sessionId)) throw new ArgumentNullException(sessionId);

        var localchannel = Channel.CreateBounded<byte[]>(new BoundedChannelOptions(100)
        {
            FullMode = BoundedChannelFullMode.DropOldest,
            SingleReader = true,
            SingleWriter = true
        });


        _ = Task.Run(async () =>
        {
            var sessionObject = await _manager.GetOrCreateSession(sessionId, string.Empty);


            if (sessionObject is BrowserSession session && session.Context is not null)
            {
                //attach session
                _manager.AttachConnection(connectionId, session.SessionId);

                if (session.Page == null)
                {

                    await _runner.RunTaskWithRetry<IResponse?>(async () =>
                    {
                        if(session.Page != null)
                        {
                            await session.Page.CloseAsync();
                        }
                        session.Page = await session.Context.NewPageAsync();

                        return await session.Page.GotoAsync(StartUrl, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded, Timeout = 60000 });

                    }, TimeSpan.FromSeconds(5), session?.StreamCts?.Token ?? CancellationToken.None);

                    await session!.StartStreamAsync(CancellationToken.None);


                }


                await foreach (var frame in session.SessionFrameChannel.Reader.ReadAllAsync(session.StreamCts!.Token))
                {
                    await localchannel.Writer.WriteAsync(frame);
                }
            }

        }, CancellationToken.None);

      return localchannel.Reader;


    }

    public async Task CreatorClick(int x, int y)
    {
        try
        {
            var con = _manager.GetConnectionById(Context.ConnectionId);
             Console.WriteLine($"Client click request for   {Context.ConnectionId} ");
            
            if (con is BrowserSession session)
            {
                if (session.Page == null) return;
                await session.Page.Mouse.ClickAsync(x, y);
            }

        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to process click event for {0}", Context.ConnectionId);
        }

    }



    public async Task ClientWheel(int x, int y)
    {
        try
        {
            var con = _manager.GetConnectionById(Context.ConnectionId);
             Console.WriteLine($"Client click request for  {Context.ConnectionId} ");
            
            if (con is BrowserSession session)
            {
                if (session.Page == null) return;
                await session.Page.Mouse.WheelAsync(x, y);
            }

        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to process click event for {0}", Context.ConnectionId);
        }

    }





    public async Task CreatorType(string x)
    {
        try
        {
            if(string.IsNullOrWhiteSpace(x)) return;
            var con = _manager.GetConnectionById(Context.ConnectionId);

            if(con is BrowserSession session)
            {
                if(session.Page == null) return;
                await session.Page.Keyboard.TypeAsync(x, new() {Delay = 5 }); 
            }
        }catch(Exception ex)
        {
            Log.Error(ex, "Failed to process typing event for {0}", Context.ConnectionId);
        }
    }

    public async Task ClientKeyPress(string x)
    {
        try
        {
            if(string.IsNullOrWhiteSpace(x)) return;
            var con = _manager.GetConnectionById(Context.ConnectionId);

            if(con is BrowserSession session)
            {
                if(session.Page == null) return;
                await session.Page.Keyboard.PressAsync(x, new() {Delay = 2 }); 
            }
        }catch(Exception ex)
        {
            Log.Error(ex, "Failed to process typing event for {0}", Context.ConnectionId);
        }
        
    }


    // public async Task ClientEnterKeyPress()
    // {
    //     try
    //     {
    //         var con = _manager.GetConnectionById(Context.ConnectionId);

    //         if(con is BrowserSession session)
    //         {
    //             if(session.Page == null) return;
    //             await session.Page.Keyboard.PressAsync("Enter", new() {Delay = 5 }); 
    //         }
    //     }catch(Exception ex)
    //     {
    //         Log.Error(ex, "Failed to process typing event for {0}", Context.ConnectionId);
    //     }
        
    // }




    public async Task ClientKeyShortCut(ShortCut shortCut)
    {
        var keys = new List<string>();

        try
        {
            ArgumentNullException.ThrowIfNull(shortCut);

            if (shortCut.Alt) keys.Add("Alt");
            if (shortCut.Ctrl) keys.Add("Ctrl");
            if (shortCut.Meta) keys.Add("Meta");
            if (shortCut.Shift) keys.Add("Shift");
            if (!string.IsNullOrEmpty(shortCut.Key)) keys.Add(shortCut.Key);

            if (keys.Count <= 0) return;

            var sessionObject = _manager.GetConnectionById(Context.ConnectionId);

            if(sessionObject is BrowserSession session)
            {
               string combo = string.Join("+", keys);
               session.Page?.Keyboard.PressAsync(combo, new() { Delay = 5});
            }

        }
        catch (Exception ex)
        {
            Log.Error(ex, "failed to process shortcut event for {0}", Context.ConnectionId);
        }
       

    }

    public override async Task OnDisconnectedAsync(Exception? exception)
    {
        try
        {
            var sessionObject = _manager.GetConnectionById(Context.ConnectionId);
            if (sessionObject is BrowserSession session)
            {
                session.DisconnectedAt = DateTime.UtcNow;
                session.IsConnected = false;

                _manager.DetachConnection(Context.ConnectionId);
            }

            await base.OnDisconnectedAsync(exception);

        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to disconnect session for {0}", Context.ConnectionId);
        }


    }







}
