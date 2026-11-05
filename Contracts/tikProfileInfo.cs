
using TikFollowersResponseModel;
using TiKFollowingResponseModel;
using TikRegionInfoModel;
using TikUserDataResponseModel;

namespace OmarThingCommunicators;

public interface IProfileInfo
{
    public Task<TikTokUserResponse?> GetUserProfileData(CancellationToken ct, string? username = null, string? sec_Id = null, string? user_Id = null);
    public Task<TikFollowersResponse?> GetUserFollowers(string username, string? cursor, CancellationToken ct);
    public Task<TikFollowingResponse?> GetUserFollowing(string username, string? cursor, CancellationToken ct);
    public Task<TikRegionInfo?> GetCurrentRegion(CancellationToken ct, string? username = null, string? sec_Id = null);
}