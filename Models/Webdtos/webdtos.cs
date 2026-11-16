namespace TikMatchWebDtos; 

public class TikTokAccountRequest
{
    public string UserId {get;set;} = string.Empty;
    public string TikTokUsername {get;set;} = string.Empty;
}

public class TikTokAccountResponse
{
    public string UserId { get; set; } = string.Empty;
    public string TikTokUsername { get; set; } = string.Empty;
    public string Status { get; set; } = string.Empty;
    public string CreatedAt { get; set; } = string.Empty;
    public string LastCheckedAt { get; set; } = string.Empty;
    public long DiscoveredAccounts { get; set; }
    public long DeferredSearch { get; set; }

}

