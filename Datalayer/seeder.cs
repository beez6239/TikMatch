using ApplicationDbContextUser;
using Microsoft.AspNetCore.Identity;
using TikTokDbModels;

namespace DataLayer.Seeders;

public class StartupDataSeeder(RoleManager<ApplicationRole> roleManager)
{
    private readonly RoleManager<ApplicationRole> _roleManager = roleManager;
    private readonly List<string> Roles = ["Admin", "Creator"];

    public async Task SeedRolesAsync()
    {
        foreach(var role in Roles)
        {
            if(!await _roleManager.RoleExistsAsync(role)) 
                await _roleManager.CreateAsync(new ApplicationRole(role));
        }

    }
}