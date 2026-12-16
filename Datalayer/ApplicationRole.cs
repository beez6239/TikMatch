using Microsoft.AspNetCore.Identity;
namespace TikTokDbModels;
public class ApplicationRole : IdentityRole<Guid>
{
     public ApplicationRole() : base ()
     {}
     public ApplicationRole(string roleName) : base (roleName) {}
}