
using TikCoreModels;
namespace TikContracts;

public interface ITikCore
{
    public Task<bool> TikSessionLogin(TikLogin tiklogin, string Url, CancellationToken ct);
    
    // public Task InitPage();

    public Task<bool> TikSessionLogout(TikLogin tiklogin, CancellationToken ct);
    public Task<bool> FollowFriend(string Username, CancellationToken ct);
    public Task<bool> UnFollowFriend(string Username, CancellationToken ct);
    public Task<bool> SendMessage(string Username, CancellationToken ct);
    public Task<string> GetSession();
}


