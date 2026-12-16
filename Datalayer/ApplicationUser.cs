using Microsoft.AspNetCore.Identity;
using TikTokDbModels;
namespace ApplicationDbContextUser;
public class ApplicationUser : IdentityUser<Guid>
{
    
    public Subscription? Subscription {get;set;} = null;
    public ICollection<TikTokAccount> UserTikTokAccounts {get;set;} = [];

}