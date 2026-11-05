using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;

namespace TikCommentResponseModel;
public class TikCommentResponse
{
    [JsonPropertyName("data")]
    public CommentResponseData Data { get; set; } = new();

    [JsonPropertyName("status")]
    public string Status { get; set; } = string.Empty;
}

public class CommentResponseData
{
    [JsonPropertyName("aweme_id")]
    public string AwemeId { get; set; } = string.Empty;

    [JsonPropertyName("comments")]
    public List<CommentItem> Comments { get; set; } = new();

    [JsonPropertyName("count")]
    public int Count { get; set; }

    [JsonPropertyName("has_more")]
    public bool HasMore { get; set; }

    [JsonPropertyName("next_cursor")]
    public string NextCursor { get; set; } = string.Empty;
}

public class CommentItem
{
    [JsonPropertyName("comment")]
    public string Comment { get; set; } = string.Empty;

    [JsonPropertyName("comment_id")]
    public string CommentId { get; set; } = string.Empty;

    [JsonPropertyName("created_at")]
    public long CreatedAt { get; set; }

    [JsonPropertyName("likes")]
    public int Likes { get; set; }

    [JsonPropertyName("nickname")]
    public string Nickname { get; set; } = string.Empty;

    [JsonPropertyName("pinned")]
    public bool Pinned { get; set; }

    [JsonPropertyName("replies_count")]
    public int RepliesCount { get; set; }

    [JsonPropertyName("sec_uid")]
    public string SecUid { get; set; } = string.Empty;

    [JsonPropertyName("user_id")]
    public string UserId { get; set; } = string.Empty;

    [JsonPropertyName("username")]
    public string Username { get; set; } = string.Empty;
}
