
using System.Text.Json.Serialization;

namespace Mdoel.Tele; 

public class TeleChannelResponse
{
    public bool ok {get;set;} 
    public List<ChannelResults> result {get;set;} = [];

}

public class ChannelResults
{
  [JsonPropertyName("channel_post")]
   public TeleChannelPost ChannelContent { get; set; } = new();
}

public class ChannelChat
{
    public long id { get; set; }
    public string title { get; set; } = string.Empty;
    public string type { get; set; } = string.Empty;
}

public class TeleChannelPost
{
    public ChannelChat chat { get; set; } = new();
    public long date { get; set; }
    public string text { get; set; } = string.Empty;
}
