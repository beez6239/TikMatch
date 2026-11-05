
using System.Text;
using System.Text.Json;
using ContractsTasksRunner;
using ContractsTeleCommunicators;
using Mdoel.Tele;

namespace TikCoreTeleCommunicator;

public class TeleCommunicator : ITeleCommunicator
{
    private readonly string _chatId; 
    private readonly string _token; 
    private readonly string _sendMessageUrl = "https://api.telegram.org/bot{TOKEN}/sendMessage";
    private readonly IHttpClientFactory  _clientfactory;
    private readonly ITaskRunner _taskrunner; 
    private readonly JsonSerializerOptions _options = new JsonSerializerOptions{  PropertyNameCaseInsensitive = true};
    public TeleCommunicator(string chatId, string token, IHttpClientFactory clientfactory, ITaskRunner taskrunner)
    {
        _chatId = chatId; 
        _token = token;
        _clientfactory = clientfactory;
        _taskrunner = taskrunner;
    }

    public async Task<bool> SendMessageToTele(string message)
    {
       if(string.IsNullOrEmpty(message)) throw new InvalidOperationException("Message is empty ");

       var validurl = _sendMessageUrl.Replace("{TOKEN}", _token);
       var payload = new
       {
           chat_id = _chatId, 
           text = message
       };

        var client = _clientfactory.CreateClient();

        var jsonpayload = JsonSerializer.Serialize(payload);
        var request = new HttpRequestMessage(HttpMethod.Post, validurl)
        {
             Content = new StringContent(jsonpayload, Encoding.UTF8, "application/json")
        };

        var response = await client.SendAsync(request);

        return response.IsSuccessStatusCode; 
    }

    public async Task<string> RetrieveTeleMessages(string email)
    {
        var getupdateurl = "https://api.telegram.org/bot<token>/getUpdates";
        var validurl = getupdateurl.Replace("<token>", _token);

        var client = _clientfactory.CreateClient();
        var requestmessage = new HttpRequestMessage(HttpMethod.Get, validurl)
        {
            Headers = { { "Accept", "application/json" } }
        };

        var response = await client.SendAsync(requestmessage);

        response.EnsureSuccessStatusCode();

        var content = await response.Content.ReadAsStringAsync();


        var teleresponse = JsonSerializer.Deserialize<TeleChannelResponse>(content, _options);
        var results = teleresponse?.result.ToList();

        var delay = TimeSpan.FromSeconds(45);

        //timeout cts 
        var cts = new CancellationTokenSource(TimeSpan.FromMinutes(5));

        var code = await _taskrunner.RunTaskWithRetry(async () => await FindTwoStepCode(email, results), delay, cts.Token);

        if (string.IsNullOrEmpty(code)) throw new Exception("The final result from channel chat is empty");


        return code;
    }


    public async Task<string> FindTwoStepCode(string email, List<ChannelResults>? results)
    {
        var recentmessage = results?.Select(x => x).Select(x => x.ChannelContent).OrderByDescending(x => DateTimeOffset.FromUnixTimeSeconds(x.date)).FirstOrDefault() ?? throw new Exception("No recent message found.. Please check again");
         

        var text = recentmessage.text;
        var subtext = string.Empty;

        int index = text.IndexOf(':');

        if(index >= 0)
        {
            var newindex = index + 1;
            subtext = text[newindex..] ?? throw new NullReferenceException("Two step code was not found");
        }

        return subtext;
        
    }

}