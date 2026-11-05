
using System.Text.Json;
using ContractsTikContent;
using TikCommentResponseModel;
using TikRepostResponseModel;
using TikUserPostResponseModel;

namespace TikContents;

public class TikContent : ITikContent
{
    private readonly string? _omarThingKey = null;
    private readonly IHttpClientFactory _httpClientFactory; 
    private readonly string OmarThingBaseUrl = "https://dev.omar-thing.site/api/v1/";
    private readonly string BaseFormat = "format=clean";
    public TikContent(string omarThingKey, IHttpClientFactory httpClientFactory)
    {
        _omarThingKey = omarThingKey;
        _httpClientFactory = httpClientFactory;
    }
    public async Task<TikUserPostResponse?> GetUserPosts(string username, string cursor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(username);
        var Url = $"{OmarThingBaseUrl}posts?{nameof(username)}={username}&{nameof(cursor)}={cursor}&{BaseFormat}";

        var httprequestmessage = new HttpRequestMessage(HttpMethod.Get, Url)
        {
              Headers = {{"X-API-Key", _omarThingKey?.Trim()}}
        };

        var client = _httpClientFactory.CreateClient();
        var response = await  client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<TikUserPostResponse>(content);


    }

    public async Task<TikRepostResponse?> GetUserReposts(string username, string cursor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(username);

        var Url = $"{OmarThingBaseUrl}reposts?{nameof(username)}={username}&{nameof(cursor)}={cursor}&{BaseFormat}";
        
        var httprequestmessage = new HttpRequestMessage(HttpMethod.Get, Url)
        {
              Headers = {{"X-API-Key", _omarThingKey}}
        };

        var client = _httpClientFactory.CreateClient();

        var response = await  client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<TikRepostResponse>(content);
    }

    public async Task<TikCommentResponse?> GetVideoComments(string VideoId, string? filter, string cursor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(VideoId);

        var Filter = filter ?? "top";

        var Url = $"{OmarThingBaseUrl}comments?video={VideoId}&filter={Filter}&{nameof(cursor)}={cursor}&{BaseFormat}";
        
        var httprequestmessage = new HttpRequestMessage(HttpMethod.Get, Url)
        {
              Headers = {{"X-API-Key", _omarThingKey}}
        };

        var client = _httpClientFactory.CreateClient();
        var response = await  client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<TikCommentResponse>(content);
        
    }

}