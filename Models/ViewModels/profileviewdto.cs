
namespace TikMatchWebDtos;

public class ProfileWebViewDto
{
    public UserProfileDto User { get; set; } = new();

    public SubscriptionPlanDto Subscription { get; set; } = new();

    public List<ConnectedAccountDto> ConnectedAccounts { get; set; } = new();

    public SecuritySettingsDto Security { get; set; } = new();

    public UserPreferencesDto Preferences { get; set; } = new();

    public AccountActionsDto AccountActions { get; set; } = new();
}


public class AccountsWebViewDto
{
     
     public string TotalConnectedAccounts {get;set;} = string.Empty;
     public List<ConnectedAccountDto> ConnectedAccounts { get; set; } = new();
}



public class UserProfileDto
{
    public string Username { get; set; } = string.Empty;

    public string Email { get; set; } = string.Empty;

    public string AvatarUrl { get; set; } = string.Empty;

    public string Role { get; set; } = string.Empty;
}

public class SubscriptionPlanDto
{
    public string PlanName { get; set; } = string.Empty;

    public string Description {get;set;} = string.Empty;

    public int UsedActions { get; set; }

    public int TotalActions { get; set; }

    public decimal UsagePercentage =>
        TotalActions > 0
            ? Math.Round((decimal)UsedActions / TotalActions * 100, 2)
            : 0;
}

public class ConnectedAccountDto
{
    public Guid Id { get; set; }

    public string Platform { get; set; } = "TikTok";

    public string Username { get; set; } = string.Empty;

    public string Initial { get; set; } = string.Empty;

    public DateTime? LastSyncedAt { get; set; }

    public string Status { get; set; } = string.Empty;
}

public class SecuritySettingsDto
{
    public bool CanChangePassword { get; set; } = true;
}

public class UserPreferencesDto
{
    public bool EmailNotifications { get; set; }

    public bool DarkMode { get; set; }
}

public class AccountActionsDto
{
    public bool CanLogout { get; set; } = true;

    public bool CanDeleteAccount { get; set; } = true;
}
