

using System.Text.Json.Serialization;
using TikFollowersResponseModel;
using TikCoreModels;

namespace TiKFollowingResponseModel;

public class TikFollowingResponse
{
    [JsonPropertyName("data")]
    public TikFollowersData Data { get; set; } = new();

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}


public class TikFollowingData : TikFollowBase
{
    [JsonPropertyName("following")]
    public List<TikFollowing> Following { get; set; } = [];
}


public class TikFollowing : TikFollowerBase
{}