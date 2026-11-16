


using System.Collections.Concurrent;
using System.Net;
using Browser;
using CamoufoxNet;
using Microsoft.Playwright;
using Serilog;

namespace TikMatchBrowserManager;

public class BrowserManager : IBrowserManager
{

    private ConcurrentDictionary<string, BrowserSession> _Sessions { get; set; } = [];
    private ConcurrentDictionary<string, string> _ConnectionMap { get; set; } = [];
    private IPlaywright? _pw; 
    // private IBrowserContext? _browsercontext; 
    private CamoufoxOptions _options;

    public BrowserManager()
    {
        _options = new CamoufoxOptions
        {
            Humanize = true,
            Window = (1270, 720),
            SlowMo = 1.5f,
            Proxy = new ProxyOptions
            {
                Username = "",
                Password = "",
                Server = ""
            },

            PersistentContextPath = ""
        };
    }

    public async Task<object> GetOrCreateSession(string SessionId, string UserDataDir, string Starturl, string HubUrl)
    {
        if (_Sessions.TryGetValue(SessionId, out var session))
        {
            session.IsConnected = true;
            session.LastUsed = DateTime.UtcNow;
            Log.Logger.Information($"Session with Id {SessionId} is now active.....  ");

            return session;
        }
        _pw ??= await Playwright.CreateAsync();

        var context = await Camoufox.LaunchPersistentContextAsync(_pw, UserDataDir, _options);

        var sessioncts = new CancellationTokenSource();
        var streamcts = new CancellationTokenSource();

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

    public void DeleteSession(string sessionId)
    {
        throw new NotImplementedException();
    }

  

    public Task<List<string>> GetAllIdleSessions()
    {
        throw new NotImplementedException();
    }

    public Task<object> GetConnectionById(string ConnectionId)
    {
        throw new NotImplementedException();
    }

    public Task<object> GetSessionById(string SessionId)
    {
        throw new NotImplementedException();
    }
}