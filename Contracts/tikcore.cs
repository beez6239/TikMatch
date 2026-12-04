
namespace TikContracts;

public interface ITikCore
{

    public Task<bool> TikSessionLogout(object page, CancellationToken ct);

    public Task<bool> FollowFriend(object page, string Username, CancellationToken ct);

    public Task<bool> VerifyFollow(object page, string Username, CancellationToken ct);

    public Task<bool> UnFollowFriend(object page, string Username, CancellationToken ct);


    public Task<string> VerifyLogin(object page, CancellationToken ct);


}


