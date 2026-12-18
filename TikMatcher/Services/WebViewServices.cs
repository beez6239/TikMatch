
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
    public async Task<ProfileWebDto> GetUserProfileViewData(Guid UserId)
    {
        ProfileWebDto? dto = null;
        try
        {
            dto = await _dbcontext.Users.Where(x => x.Id == UserId).Include(x => x.Subscription).Include(x => x.UserTikTokAccounts).AsNoTracking().Select(x => new ProfileWebDto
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
           Log.Error(ex, "Failed to get user view data");
        }

        return dto ?? new();
    }
}