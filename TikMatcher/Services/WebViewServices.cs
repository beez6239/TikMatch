using Datalayer;
using Microsoft.EntityFrameworkCore;
using Serilog;
using TikMatchWebDtos;
using WevViewServices;

namespace TikMatchWebViewService;

public class WebViewService : IWebViewService
{
    private readonly ApplicationDbContext _dbcontext;
    public WebViewService(ApplicationDbContext dbcontext)
    {
        _dbcontext = dbcontext;
    }

    public async Task<AccountsWebViewDto> GetUserAccountsViewDataAsync(Guid UserId, CancellationToken ct)
    {

        try
        {
            var accounts = await _dbcontext.TikTokAccounts.Where(x => x.UserId == UserId).Select(x => new ConnectedAccountDto
            {
                Id = x.TikTokAccountId,
                Initial = string.Empty,
                LastSyncedAt = x.LastCheckedAt,
                Status = x.Status.ToString(),
                Username = x.TikTokUsername

            }).ToListAsync(ct);

            return new AccountsWebViewDto
            {
                TotalConnectedAccounts = accounts.Count.ToString(),
                ConnectedAccounts = accounts
            };


        }
        catch (Exception ex)
        {
            Log.Error(ex, "Failed to get accounts page view data");
        }

        return new();

    }

    public async Task<ProfileWebViewDto> GetUserProfileViewDataAsync(Guid UserId, CancellationToken ct)
    {
        ProfileWebViewDto? dto = null;
        try
        {
            dto = await _dbcontext.Users.Where(x => x.Id == UserId).Include(x => x.Subscription).Include(x => x.UserTikTokAccounts).AsNoTracking().Select(x => new ProfileWebViewDto
        {
            User = new UserProfileDto
            {
                AvatarUrl = string.Empty,
                Email = x.Email ?? string.Empty,
                Username = x.UserName ?? string.Empty,
                Role = string.Empty
            },
            ConnectedAccounts = x.UserTikTokAccounts.Select(x => new ConnectedAccountDto
            {
                Id = x.TikTokAccountId,
                Initial = string.Empty,
                LastSyncedAt = DateTime.UtcNow,
                Status = x.Status.ToString(),
                Username = x.TikTokUsername

            }).ToList(),

            Subscription = new SubscriptionPlanDto
            {
                PlanName = x.Subscription != null ? x.Subscription.Plan.ToString() : string.Empty,
                Description = string.Empty,
                TotalActions = 0,
                UsedActions = 0
            },
            AccountActions = new AccountActionsDto(),
            Preferences = new UserPreferencesDto(),
            Security = new SecuritySettingsDto()


        }).FirstOrDefaultAsync();
            
        }catch(Exception ex)
        {
           Log.Error(ex, "Failed to get profile page view data");
        }

        return dto ?? new();
    }
}