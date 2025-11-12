using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using NLog;
using NLog.Extensions.Logging;
using SmartNurseStation.Client.Model;
using SmartNurseStation.Common;

namespace Devices
{
    class Program
    {
        static async Task Main(string[] args)
        {
            var host = new HostBuilder()
               .ConfigureServices((hostBuilderContext, services) =>
               {
                   services.AddTransient<HttpClient>((provider) =>
                       new HttpClient { BaseAddress = new Uri(hostBuilderContext.Configuration.GetValue<string>("serverBaseAddress")) }
                   );
                   services.AddHostedService<CallClientService>();

                   services.Configure<ClientOptions>(hostBuilderContext.Configuration.GetSection("clientInfo"));
                   services.AddSingleton<PDAClient>();
                   services.AddSingleton<IMqttFactory, MqttFactory>();
                   services.AddSingleton<IMqttClient>(provider => provider.GetService<IMqttFactory>()!.CreateMqttClient());
                   services.AddTransient<IMqttClientOptions>(proiver => new MqttClientOptionsBuilder()
                        .WithTcpServer("localhost", 1883)
                        .WithClientId(Guid.NewGuid().ToString())
                        .WithCredentials(SmartNurseStation.Constant.Constants.MqttUser, SmartNurseStation.Constant.Constants.MqttPwd)
                        .Build()
                    );
                   services.AddSingleton<JsonHelper>();
                   services.AddSingleton<JsonSerializerOptions>(p =>
                   {
                       var jsonOptions = new JsonSerializerOptions();
                       JsonHelper.JsonOptionAction(jsonOptions);
                       return jsonOptions;
                   });

               })
               .ConfigureAppConfiguration(configureBuilder =>
               {
                   configureBuilder.AddJsonFile("appsettings.json");

               })
               .ConfigureLogging(logggingBuilder =>
               {
                   logggingBuilder.ClearProviders();
                   logggingBuilder.AddNLog();
                   LogManager.LoadConfiguration("Nlog.config");
               })
               .Build();
            await host.RunAsync();

        }


    }
}
