

using System.Net;
using System.Text.Json.Serialization;

namespace TikCoreModelsProxy;

public record ProxyClient
{
    public HttpClient? Client {get;set;}
    public volatile bool IsDead;
    public volatile bool Hot; 
    public int FailedCount;
    public string IpAddress {get;set;} = string.Empty;
    public int HotCount;
    public DateTime LastUpdated {get;set;}


     public NetworkCredential? Credentials {get;set;}


    public virtual bool Equals(ProxyClient? other) =>
        other is not null && IpAddress == other.IpAddress;

    public override int GetHashCode() => IpAddress.GetHashCode();
}



public record AuthenticatedProxy
{
    public Uri? proxy {get;set;} = null;
    public NetworkCredential? credentials = null;
}

public record ProxyList
{
    public List<ProxyResult> Results {get;set;} = []; 
}



public record ProxyResult
{
    public string Id { get; set; } = string.Empty;
    
    [JsonPropertyName("proxy_address")]
    public string IpAddress {get;set;} = string.Empty;
     public string Username { get; set; } = string.Empty;
    public string Password { get; set; } = string.Empty;
    public int Port { get; set; }
    public bool Valid { get; set; }

    [JsonPropertyName("last_verification")]
    public DateTime VerifiedAt { get; set; }
    [JsonPropertyName("country_code")]
    public string Country { get; set; } = string.Empty;
     [JsonPropertyName("city_name")]
    public string City { get; set; } = string.Empty;
     [JsonPropertyName("created-at")]
    public string CreatedAt { get; set; } = string.Empty;
}




public class BrowserFingerprint
{
    public string UserAgent { get; set; } = string.Empty;
    public string Accept { get; set; } = string.Empty;
    public string AcceptLanguage { get; set; } = string.Empty;
    public Dictionary<string, string> AdditionalHeaders { get; set; } = [];
}