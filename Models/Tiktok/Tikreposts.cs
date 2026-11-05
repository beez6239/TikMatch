using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TikRepostResponseModel;
public class TikRepostResponse
{
    [JsonPropertyName("data")]
    public RepostResponseData Data { get; set; } = new();

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

public class RepostResponseData
{
    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; set; } = string.Empty;

    [JsonPropertyName("reposts")]
    public List<RepostItem> Reposts { get; set; } = new();

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}

public class RepostItem
{
    [JsonPropertyName("author")]
    public AuthorDetails Author { get; set; } = new();

    [JsonPropertyName("cover")]
    public string Cover { get; set; } = string.Empty;

    [JsonPropertyName("cover_dynamic")]
    public string CoverDynamic { get; set; } = string.Empty;

    [JsonPropertyName("create_time")]
    public long CreateTime { get; set; }

    [JsonPropertyName("desc")]
    public string Desc { get; set; } = string.Empty;

    [JsonPropertyName("duration")]
    public int Duration { get; set; }

    [JsonPropertyName("hashtags")]
    public List<string> Hashtags { get; set; } = new();

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("images")]
    public List<object> Images { get; set; } = new();

    [JsonPropertyName("music")]
    public MusicDetails Music { get; set; } = new();

    [JsonPropertyName("no_watermark")]
    public string NoWatermark { get; set; } = string.Empty;

    [JsonPropertyName("play_proxy")]
    public string PlayProxy { get; set; } = string.Empty;

    [JsonPropertyName("play_url")]
    public string PlayUrl { get; set; } = string.Empty;

    [JsonPropertyName("repost_date")]
    public long RepostDate { get; set; }

    [JsonPropertyName("stats")]
    public RepostStats Stats { get; set; } = new();

    [JsonPropertyName("type")]
    public string Type { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public class AuthorDetails
{
    [JsonPropertyName("avatar")]
    public string Avatar { get; set; } = string.Empty;

    [JsonPropertyName("followers")]
    public int Followers { get; set; }

    [JsonPropertyName("id")]
    public string Id { get; set; } = string.Empty;

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;

    [JsonPropertyName("verified")]
    public bool Verified { get; set; }
}

public class MusicDetails
{
    [JsonPropertyName("author")]
    public string Author { get; set; } = string.Empty;

    [JsonPropertyName("original")]
    public bool Original { get; set; }

    [JsonPropertyName("title")]
    public string Title { get; set; } = string.Empty;

    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;
}

public class RepostStats
{
    [JsonPropertyName("comments")]
    public int Comments { get; set; }

    [JsonPropertyName("likes")]
    public int Likes { get; set; }

    [JsonPropertyName("reposts")]
    public int Reposts { get; set; }

    [JsonPropertyName("saves")]
    public int Saves { get; set; }

    [JsonPropertyName("shares")]
    public int Shares { get; set; }

    [JsonPropertyName("views")]
    public int Views { get; set; }
}
