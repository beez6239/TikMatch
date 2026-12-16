
using FileModels;
using TikMatchEnums;

namespace TikTokDbModels;


public class TikTokAccount
{
    public Guid TikTokAccountId {get;set;} 
    public Guid UserId {get;set;} //fk
    public Guid SystemFileId {get;set;}
    public string TikTokUsername {get;set;} = string.Empty;
    public TikTokAccountStatus Status {get;set;} 
    public DateTime CreatedAt {get;set;}
    public DateTime LastCheckedAt {get;set;}
    public string? PersistenceDir {get;set;} = string.Empty;

    public ICollection<AccountDiscovered> DiscoveredAccounts {get;set;} = [];
    public ICollection<DeferredSearch> DeferredSearch {get;set;} = [];
    public SystemFile AccountDirectory {get;set;} = new();

}


public class AccountDiscovered
{
    public Guid AccountDiscoveredId { get; set; }
    public Guid TikTokAccountId { get; set; }
    public string TikTokUsername { get; set; } = string.Empty;
    public Guid UserId { get; set; }
    public bool IsValidForFollow { get; set; }
    public bool IsValidForNextSearch { get; set; }
    public DateTime DiscoveredAt { get; set; }
    public bool IsFollowed { get; set; }
    public DateTime LastProcessed { get; set; }
}



public class DeferredSearch
{
    public Guid DeferredSearchId { get; set; }

    public Guid JobId { get; set; }

    public Guid TikTokAccountId { get; set; }

    public Guid UserId { get; set; }

    public string TikTokUsername { get; set; } = string.Empty;

    public bool IsValidForFollow { get; set; }

    public bool IsValidForNextSearch { get; set; }

    public DateTime DiscoveredAt { get; set; }

    public DateTime DeferredAt { get; set; }

    public SearchType SearchType { get; set; }

    public DeferredSearchStatus Status { get; set; }
    
}


public class AutomationUsage
{
    public Guid AutomationUsageId { get; set; }
    public Guid UserId { get; set; }
    public Guid TikTokAccountId { get; set; }
    public DateOnly UsageDate { get; set; }

    public long ProfilesObserved { get; set; }
    public long FollowOperations { get; set; }
    public long SearchOperations { get; set; }
}


public class PlanLimit
{
    public Guid PlanLimitId { get; set; }
    public Tier Plan { get; set; }                       // unique

    public long DailySearchLimit { get; set; }
    public long DailyFollowLimit { get; set; }
    public long MaxAdmittedProfilesPerPeriod { get; set; }
    public int  MaxActiveOperations { get; set; }
    public int  MaxPendingDeferredSearches { get; set; }
    public int  MaxConnectedAccounts { get; set; }
}



public class Subscription
{
    public Guid SubscriptionId { get; set; }
    public Guid UserId { get; set; }                     // unique
    public Tier Plan { get; set; }
    public SubscriptionStatus Status { get; set; }
    public DateTime CurrentPeriodStart { get; set; }
    public DateTime CurrentPeriodEnd { get; set; }
    public string? ProviderCustomerId { get; set; }
    public string? ProviderSubscriptionId { get; set; }


}


public class UsagePeriod
{
    public Guid UsagePeriodId { get; set; }
    public Guid UserId { get; set; }
    public DateTime PeriodStart { get; set; }
    public long ProfilesAdmitted { get; set; }
}


public class UserLimitOverride
{
    public Guid UserLimitOverrideId { get; set; }
    public Guid UserId { get; set; }                     // unique
    public long? DailySearchLimit { get; set; }
    public long? DailyFollowLimit { get; set; }
    public long? MaxAdmittedProfilesPerPeriod { get; set; }
}

