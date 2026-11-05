using System.Text.Json.Serialization;
using TikCoreModels;

namespace TikFollowersResponseModel;

public class TikFollowersResponse
{
    [JsonPropertyName("data")]
    public TikFollowersData Data { get; set; } = new();

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}



public class TikFollowersData : TikFollowBase
{
    [JsonPropertyName("followers")]
    public List<TikFollower> Followers { get; set; } = [];
}


public class TikFollower : TikFollowerBase
{}