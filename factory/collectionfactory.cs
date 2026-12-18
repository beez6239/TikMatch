using ContractsTasksRunner;
using ContractsTeleCommunicators;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using TikContracts;
using TikCores;
using TaskRunners;
using TikCoreTeleCommunicator;
using OmarThingCommunicators;
using Tikprofileinfo;
using ContractsTikContent;
using TikContents;
using Microsoft.Extensions.Logging;
using TikMatchBrowserManager;
using SignaRStream;
using ContractsRepository;
using DatalayerRepository;
using DataLayer.Seeders;
using WevViewServices;

namespace CollectionFactory;


public static class Factory
{
    public static IServiceCollection AddMyServices(this IServiceCollection collection)
    {
        
        
        
        
        collection.AddScoped<ITikCore, TikCore>();
        collection.AddScoped<IRefreshTokenRepo, RefreshTokenRepo>();
        collection.AddScoped<IDataBaseExecution, DataBaseExecution>();
        collection.AddScoped<StartupDataSeeder>();


        collection.AddSingleton<ITaskRunner, TaskRunner>();

        collection.AddSingleton<IBrowserManager, BrowserManager>();
   

        //register tele communicator
        collection.AddSingleton<ITeleCommunicator>(sp =>
        {
            var configuration = sp.GetRequiredService<IConfiguration>();

            var httpclient = sp.GetRequiredService<IHttpClientFactory>();

            var taskrunner = sp.GetRequiredService<ITaskRunner>();


            var token = configuration.GetSection("TeleCommunicator")["Token"] ?? throw new KeyNotFoundException("Telegram token not found");

            var chatId = configuration.GetSection("TeleCommunicator")["ChatId"] ?? throw new KeyNotFoundException("Telegram chatId not found");
             

            return new TeleCommunicator(chatId, token, httpclient, taskrunner);

        });

        collection.AddSingleton<IProfileInfo>(sp =>
        {
            var httpclientfactory = sp.GetRequiredService<IHttpClientFactory>();
            var configuration = sp.GetRequiredService<IConfiguration>();
            var apikey = configuration.GetSection("OmarThing")["Key"] ?? throw new KeyNotFoundException("Omar thing api key not found");
            
            return new ProfileInfo(apikey.Trim(), httpclientfactory);
        });

        collection.AddSingleton<ITikContent>(sp =>
        {
            var httpclientfactory = sp.GetRequiredService<IHttpClientFactory>();
            var configuration = sp.GetRequiredService<IConfiguration>();
            var apikey = configuration.GetSection("OmarThing")["Key"] ?? throw new KeyNotFoundException("Omar thing api key not found");

            return new TikContent(apikey.Trim(), httpclientfactory);

        });



        return collection;
    }

}
