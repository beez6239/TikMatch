using System.Threading.Channels;
using Browser;
using ContractsTikMatchhub;
using Microsoft.Playwright;
using Microsoft.AspNetCore.SignalR;
using TikMatchBrowserManager;
using System.Runtime.InteropServices;

namespace SignaRStream;

public class StreamHub : Hub<ITikMatchHub>
{
    private readonly IBrowserManager _manager; 
    public StreamHub(IBrowserManager manager)
    {
      _manager = manager; 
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


    public ChannelReader<byte[]> RequestStream(string sessionId, string StartUrl , CancellationToken ct)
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


            if (sessionObject is BrowserSession session && session is not null)
            {
                if (session.Page != null)
                {
                    await session.Page.GotoAsync(StartUrl, new PageGotoOptions { WaitUntil = WaitUntilState.DOMContentLoaded });
                }

                await session.StartStreamAsync(ct);

                await foreach (var frame in session.SessionFrameChannel.Reader.ReadAllAsync(session.StreamCts!.Token))
                {
                    await localchannel.Writer.WriteAsync(frame);
                }
            }

        }, CancellationToken.None);

      return localchannel.Reader;



    }

    public override async Task OnDisconnectedAsync(Exception exception)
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
        catch (Exception)
        {
          //
        }


    }







}
