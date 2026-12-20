
using TikMatchWebDtos;

namespace WevViewServices;

public interface IWebViewService
{
    public Task<ProfileWebViewDto> GetUserProfileViewDataAsync(Guid UserId, CancellationToken ct);
    public Task<AccountsWebViewDto> GetUserAccountsViewDataAsync(Guid UserId, CancellationToken ct);
}