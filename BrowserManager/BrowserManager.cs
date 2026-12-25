


using System.Collections.Concurrent;
using System.Threading.Tasks;
using Browser;
using CamoufoxNet;
using Microsoft.Playwright;
using Serilog;
using TikCoreModelsProxy;

namespace TikMatchBrowserManager;

public class BrowserManager : IBrowserManager
{

    private ConcurrentDictionary<string, BrowserSession> _Sessions { get; set; } = [];
    private ConcurrentDictionary<string, string> _ConnectionMap { get; set; } = [];

    private ConcurrentDictionary<string, CancellationTokenSource> ActiveStreamscts {get;set;} = [];
    private ConcurrentDictionary<string, CancellationTokenSource> ActiveSessionscts {get;set;} = []; 


    private readonly ProxyClient? _proxyClient = null!;

    
    private IPlaywright? _pw; 
    // private IBrowserContext? _browsercontext; 
    private CamoufoxOptions _options;

    public BrowserManager(AuthenticatedProxy proxy)
    {
        _options = new CamoufoxOptions
        {
            Humanize = true,
            Window = (1270, 720),
            SlowMo = 1.5f,
            Proxy = new ProxyOptions
            {
                Username = proxy.credentials?.UserName ?? string.Empty,
                Password = proxy.credentials?.Password ?? string.Empty,
                Server = proxy.proxy?.ToString() ?? string.Empty
            },

            // PersistentContextPath = ""
        };
    }

    public async Task<object> GetOrCreateSession(string SessionId, string UserDataDir)
    {
        if (_Sessions.TryGetValue(SessionId, out var session))
        {
            session.IsConnected = true;
            session.LastUsed = DateTime.UtcNow;
            Log.Logger.Information($"Session with Id {SessionId} is now active..... ");

            return session;
        }
        _pw ??= await Playwright.CreateAsync();

        var context = await Camoufox.LaunchPersistentContextAsync(_pw, UserDataDir, _options).WaitAsync(TimeSpan.FromSeconds(30));

        var sessioncts = new CancellationTokenSource();
        var streamcts = new CancellationTokenSource();

        ActiveStreamscts[SessionId] = streamcts;
        ActiveSessionscts[SessionId] = sessioncts;

        var newsession = new BrowserSession
        {
            SessionId = SessionId,
            Context = context,
            LastUsed = DateTime.UtcNow,
            IsConnected = true,
            SessionCts = sessioncts,
            StreamCts = streamcts,
        };

        _Sessions[SessionId] = newsession;

        return newsession;
    }

    public void AttachConnection(string ConnectionId, string sessionId)
    {
        Console.WriteLine($"Attaching Con Id {ConnectionId}");

        _ConnectionMap[ConnectionId] = sessionId;
        if (_Sessions.TryGetValue(sessionId, out var session))
        {
            session.Connections.TryAdd(ConnectionId, 0);
        }
    }

    public void DetachConnection(string ConnectionId)
    {
        if(_ConnectionMap.TryRemove(ConnectionId, out var sessionId))
        {
            if (_Sessions.TryGetValue(sessionId, out var session))
            {
                session.Connections.TryRemove(ConnectionId, out _);
            }
        }
    }

    public async Task DeleteSession(string sessionId)
    {
        if (_Sessions.TryGetValue(sessionId, out var session))
        {
            if (ActiveSessionscts.TryRemove(sessionId, out var _))
            {
                await session.CloseSession();
            }
        }
    }

    public async Task CloseSessionStream(string sessionId)
    {
        if (_Sessions.TryGetValue(sessionId, out var session))
        {
            if (ActiveStreamscts.TryRemove(sessionId, out var _))
            {
                await session.StopStream();
            }
        }
    }

    public object? GetConnectionById(string ConnectionId)
    {
        if (_ConnectionMap.TryGetValue(ConnectionId, out var sessionId))
        {
            if(_Sessions.TryGetValue(sessionId, out var session))
            {
                return session; 
            }
        }
        return null;
    }

    public object? GetSessionById(string SessionId)
    {
        if(_Sessions.TryGetValue(SessionId, out var session))
        {
            return session;
        }
        return null;
    }


    public Task<List<string>> GetAllIdleSessions()
    {
        throw new NotImplementedException();
    }



}