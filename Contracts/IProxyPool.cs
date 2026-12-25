
using TikCoreModelsProxy;

namespace TikMatchWebShare; 

public interface IWebShare
{
    public Task<List<AuthenticatedProxy>?> GetAuthenticatedProxiesAsync(int? start, int? end);
}


public interface IProxyPool
{
    public ValueTask<ProxyClient?> GetNetProxy();
    public List<ProxyClient> GetDeadProxies();
    public int GetLiveProxyCount();
    public  Task InitHandler();
    public Task<List<ProxyClient>> GetAvailableClientHandlers();
    public List<ProxyClient> GetHotProxies();
    public void RestoreProxy(ProxyClient client);
    public Task<HttpResponseMessage> ProxySendAsync(HttpRequestMessage request, List<string> useragent, CancellationToken ct);
}