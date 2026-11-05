
using TikMatchEnums;

namespace Model.SearchModels;



public class SearchProfileMessage
{
    public Guid JobId { get; set; }

    public Guid TenantId { get; set; }

    public Guid TikTokAccountId { get; set; }

    public string TikTokUserId { get; set; } = string.Empty;

    public string Username { get; set; } = string.Empty;

    public bool IsValidForFollow { get; set; }

    public bool IsValidForNextSearch { get; set; }

    public DateTime DiscoveredAt { get; set; }

    public SearchType SearchType { get; set; }
}