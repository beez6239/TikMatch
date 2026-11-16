namespace TikMatchBrowserManager;

public interface IBrowserManager
{
    public  Task<object> GetOrCreateSession(string SessionId, string UserDataDir, string Starturl, string HubUrl);
    public void AttachConnection(string ConnectionId, string sessionId);
    public Task<object> GetConnectionById(string ConnectionId);
    public Task<object> GetSessionById(string SessionId);
    public void DetachConnection(string ConnectionId); 
    public void DeleteSession(string sessionId);
    public Task<List<string>> GetAllIdleSessions();

}