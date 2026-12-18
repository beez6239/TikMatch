
using TikMatchWebDtos;

namespace WevViewServices;

public interface IWebViewService
{
    public Task<ProfileWebDto> GetUserProfileViewData(Guid UserId);
}