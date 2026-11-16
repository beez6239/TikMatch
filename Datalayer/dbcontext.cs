using System.Security.Cryptography.X509Certificates;
using ApplicationDbContextUser;
using FileModels;
using Microsoft.AspNetCore.Identity.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore;
using TikTokDbModels;

namespace Datalayer;

public class ApplicationDbContext : IdentityDbContext<ApplicationUser, ApplicationRole, Guid>
{
   public ApplicationDbContext(DbContextOptions<ApplicationDbContext> options) : base (options)
   {}

   public DbSet<TikTokAccount> TikTokAccounts {get;set;}
   public DbSet<AccountDiscovered> AccountsDiscovered {get;set;}
   public DbSet<DeferredSearch> DeferredSearch  {get;set;}
   public DbSet<AutomationUsage> AutomationsUsage  {get;set;}
   public DbSet<PlanLimit> PlanLimits  {get;set;}
   public DbSet<Subscription> Subscriptions  {get;set;}
   public DbSet<UsagePeriod> UsagePeriods  {get;set;}
   public DbSet<UserLimitOverride> UserLimitOverrides  {get;set;}
   public DbSet<SystemFile> SystemFiles {get;set;}


    protected override void OnModelCreating(ModelBuilder builder)
    {
        base.OnModelCreating(builder);

        builder.Entity<ApplicationUser>( entity =>
        {
            entity.HasMany(x => x.UserTikTokAccounts).WithOne().HasForeignKey(x => x.TikTokAccountId);

        });

        builder.Entity<TikTokAccount>( entity =>
        {
            entity.HasIndex(x => x.UserId);
            entity.HasMany(x => x.DiscoveredAccounts).WithOne().HasForeignKey(x => x.TikTokAccountId);

            entity.HasMany(x => x.DeferredSearch).WithOne().HasForeignKey(x => x.TikTokAccountId);
        });

        builder.Entity<AccountDiscovered>(entity =>
        {
            entity.HasIndex(x => x.UserId);
            entity.HasIndex(x => new { x.TikTokAccountId, x.UserId }).IsUnique();
        });


        builder.Entity<DeferredSearch>(entity =>
        {
            entity.HasIndex(x => new { x.TikTokAccountId, x.UserId }).IsUnique();
        });

        builder.Entity<AutomationUsage>(entity =>
        {
            entity.HasIndex(x => new { x.TikTokAccountId, x.UsageDate }).IsUnique();

        });


        builder.Entity<UsagePeriod>(entity =>
        {
            entity.HasIndex(x => new { x.UserId, x.PeriodStart }).IsUnique();
            entity.HasIndex(x => x.UserId).IsUnique();
        });

        builder.Entity<PlanLimit>().HasData(
    new PlanLimit
    {
        Plan = TikMatchEnums.Tier.Starter,
        MaxConnectedAccounts = 1,
        DailyFollowLimit = 40,                // Max safe limit for 1 TikTok account
        DailySearchLimit = 50,                // Generous data discovery (~100-150 API calls)
        MaxActiveOperations = 2,
        MaxAdmittedProfilesPerPeriod = 500, 
        MaxPendingDeferredSearches = 5,
    },
    new PlanLimit
    {
        Plan = TikMatchEnums.Tier.Pro,
        MaxConnectedAccounts = 3,
        DailyFollowLimit = 120,               // 40 follows/day per account
        DailySearchLimit = 200,               // ~400-600 API calls/day
        MaxActiveOperations = 5,
        MaxAdmittedProfilesPerPeriod = 2500,
        MaxPendingDeferredSearches = 15,
    },
    new PlanLimit
    {
        Plan = TikMatchEnums.Tier.Scale,
        MaxConnectedAccounts = 10,
        DailyFollowLimit = 400,               // 40 follows/day per account
        DailySearchLimit = 600,               // ~1,200-1,800 API calls/day
        MaxActiveOperations = 15,
        MaxAdmittedProfilesPerPeriod = 10000,
        MaxPendingDeferredSearches = 40,
    },
    new PlanLimit
    {
        Plan = TikMatchEnums.Tier.Enterprise,
        MaxConnectedAccounts = 30,
        DailyFollowLimit = 1200,              // 40 follows/day per account
        DailySearchLimit = 2000,              // ~4,000-6,000 API calls/day
        MaxActiveOperations = 30,
        MaxAdmittedProfilesPerPeriod = 35000,
        MaxPendingDeferredSearches = 100,
    }
);


      builder.Entity<Subscription>(entity =>
       {
           entity.HasIndex(x => x.UserId).IsUnique();
           entity.HasIndex(x => x.Status);
           entity.HasIndex(x => new { x.CurrentPeriodEnd, x.CurrentPeriodStart });

       });


     builder.Entity<UserLimitOverride>(entity =>
       {
           entity.HasIndex(x => x.UserId).IsUnique();
       });

       builder.Entity<SystemFile>(entity =>
       {
           entity.HasOne<TikTokAccount>().WithOne();
       });

       

    }

} 
