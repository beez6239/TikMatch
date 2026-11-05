
using System.Text.Json;
using OmarThingCommunicators;
using TikFollowersResponseModel;
using TiKFollowingResponseModel;
using TikRegionInfoModel;
using TikUserDataResponseModel;

namespace Tikprofileinfo;

public class ProfileInfo : IProfileInfo
{
    private readonly string? _omarThingApiKey;
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly string OmarThingBaseUrl = "https://dev.omar-thing.site/api/v1/";
    private readonly string BaseFormat = "format=clean";
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions { PropertyNameCaseInsensitive = true};
    public ProfileInfo(string omarThingApiKey, IHttpClientFactory httpClientFactory)
    {
        _omarThingApiKey = omarThingApiKey;
        _httpClientFactory = httpClientFactory;
    }
    

    public async Task<TikTokUserResponse?> GetUserProfileData(CancellationToken ct, string? username = null, string? sec_Id = null, string? user_Id = null)
    {
        var parameters = new Dictionary<string, string?>
        {
             {nameof(username), username},
             {nameof(sec_Id), sec_Id},
             {nameof(user_Id), user_Id}
        };
      
        var selectedparameter = parameters.Where(x => !string.IsNullOrWhiteSpace(x.Value)).Select(x => new
        {
            x.Key,
            x.Value

        }).First();

        if(string.IsNullOrWhiteSpace(selectedparameter.Value)) throw new ArgumentException("All parameter passed values are empty");
        
        var normalizeParameterName = selectedparameter.Key.ToLower();

        var normalizeUrl = $"{OmarThingBaseUrl}/profile?{normalizeParameterName}={selectedparameter.Value}&{BaseFormat}";

        var httprequestmessage = new HttpRequestMessage(HttpMethod.Get, normalizeUrl)
        {
             Headers = {{"X-API-Key", _omarThingApiKey}}
        };

        var client = _httpClientFactory.CreateClient();
        var response = await client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<TikTokUserResponse>(content, _options);
    }



    public async Task<TikRegionInfo?> GetCurrentRegion(CancellationToken ct, string? username = null, string? sec_Id = null)
    {
       var parameters = new Dictionary<string, string?>()
       {
           {nameof(username), username},
           {nameof(sec_Id), sec_Id}
       };
        var selectedparameter = parameters.Where(x => !string.IsNullOrWhiteSpace(x.Value)).Select(x => new
        {
            x.Key,
            x.Value

        }).First();

        if(string.IsNullOrWhiteSpace(selectedparameter.Value)) throw new ArgumentException("All parameter passed values are empty");

        var Url = $"{OmarThingBaseUrl}current_region?{selectedparameter.Key}={selectedparameter.Value}";

        var httprequestmessage = new HttpRequestMessage(HttpMethod.Get,Url)
        {
             Headers = {{"X-API-Key", _omarThingApiKey}}
        }; 

        var client = _httpClientFactory.CreateClient();
        var response =  await client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(ct);

       return JsonSerializer.Deserialize<TikRegionInfo>(content, _options);
    }

    public async Task<TikFollowersResponse?> GetUserFollowers(string username, string? cursor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(username);
        var Url = $"{OmarThingBaseUrl}followers/{nameof(username)}&{nameof(cursor)}={cursor}&{BaseFormat}";

        var httprequestmessage = new HttpRequestMessage()
        {
            Headers = { { "X-API-Key", _omarThingApiKey } }
        };
        var client = _httpClientFactory.CreateClient();
        var response = await client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(ct);
        return JsonSerializer.Deserialize<TikFollowersResponse>(content, _options);
    }

    public async Task<TikFollowingResponse?> GetUserFollowing(string username, string? cursor, CancellationToken ct)
    {
        ArgumentNullException.ThrowIfNullOrEmpty(username);
        var Url = $"{OmarThingBaseUrl}following/{nameof(username)}&{nameof(cursor)}={cursor}&{BaseFormat}";

        var httprequestmessage = new HttpRequestMessage()
        {
            Headers = { { "X-API-Key", _omarThingApiKey } }
        };
        var client = _httpClientFactory.CreateClient();
        var response = await client.SendAsync(httprequestmessage, ct);

        response.EnsureSuccessStatusCode();
        var content = await response.Content.ReadAsStringAsync(ct);

        return JsonSerializer.Deserialize<TikFollowingResponse>(content, _options);
    }
}