
using System.Text.Json.Serialization;

namespace TikRegionInfoModel;

public class TikRegionInfo
{
    [JsonPropertyName("data")]
    public RegionData Regiondata {get;set;} = new();
    [JsonPropertyName("status")]
    public string Status {get;set;} = string.Empty;
}

public class RegionData
{
    [JsonPropertyName("region")]
    public string Region { get; set; } = string.Empty;
    [JsonPropertyName("region_name")]
    public string RegionName { get; set; } = string.Empty;
    
    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}