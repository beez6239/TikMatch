namespace TikMatchBrowserManager;

public interface IBrowserManager
{
    public  Task<object> GetOrCreateSession(string SessionId, string UserDataDir, string Starturl, string HubUrl);
    public void AttachConnection(string ConnectionId, string sessionId);
    public object? GetConnectionById(string ConnectionId);
    public object? GetSessionById(string SessionId);
    public void DetachConnection(string ConnectionId); 
    public Task DeleteSession(string sessionId);
    public  Task CloseSessionStream(string sessionId);
    public Task<List<string>> GetAllIdleSessions();

}