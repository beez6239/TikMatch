using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;


namespace TikUserPostResponseModel;
public class TikUserPostResponse
{
    [JsonPropertyName("data")]
    public ApiResponseData Data { get; set; } = new();

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

public class ApiResponseData
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; set; } = string.Empty;

    [JsonPropertyName("posts")]
    public List<Post> Posts { get; set; } = new();

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}

public class Post
{
    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("cover")]
    public string Cover { get; set; } = string.Empty;

    [JsonPropertyName("cover_dynamic")]
    public string CoverDynamic { get; set; } = string.Empty;

    [JsonPropertyName("play_url")]
    public string PlayUrl { get; set; } = string.Empty;

    [JsonPropertyName("no_watermark")]
    public string NoWatermark { get; set; } = string.Empty;

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("create_time")]
    public long CreateTime { get; set; }

    [JsonPropertyName("author")]
    public Dictionary<string, object> Author { get; set; } = new();

    [JsonPropertyName("music")]
    public Dictionary<string, object> Music { get; set; } = new();

    [JsonPropertyName("stats")]
    public Dictionary<string, object> Stats { get; set; } = new();

    [JsonPropertyName("hashtags")]
    public List<object> Hashtags { get; set; } = new();

    [JsonPropertyName("images")]
    public List<object> Images { get; set; } = new();
}
