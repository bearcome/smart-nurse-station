using System.Text.Json;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;
using NLog;
using NLog.Extensions.Logging;
using OrleansExtension;
using SmartNurseStation.Client.Model;
using SmartNurseStation.Client.Services;
using SmartNurseStation.Common;
using SmartNurseStation.Constant;
using SmartNurseStation.IGrains;
using SmartNurseStation.ViewModel.Mqtt;

namespace SmartNurseStation.Client;

class Program
{
    static async Task Main(string[] args)
    {
        await Task.Delay(10000);

        var host = new HostBuilder()
            .UseWindowsService()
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
            .ConfigureServices((hostBuilderContext, services) =>
            {
                services.AddOrlenasClusterClient(hostBuilderContext.Configuration, typeof(IDogGrain)).Wait();
                services.AddTransient<HttpClient>((provider) =>
                {
                    var serverOptions = provider.GetService<IOptions<ServerOptions>>()!;
                    return new HttpClient
                    {
                        BaseAddress = new Uri($"{serverOptions.Value.Scheme}://{serverOptions.Value.ServerHost}:{serverOptions.Value.WebPort}")
                    };

                });
               
                
                
                services.AddSingleton<CallService>();
                services.Configure<ServerOptions>(hostBuilderContext.Configuration.GetSection($"{nameof(ServerOptions)}"));
                services.Configure<ClientOptions>(hostBuilderContext.Configuration.GetSection($"{nameof(ClientOptions)}"));


             
                services.Configure<PumpHubOptions>(hostBuilderContext.Configuration.GetSection($"{nameof(PumpHubOptions)}"));
                services.AddSingleton<InfusionPumpSerialPort>();
                services.AddSingleton<InfusionPumpService>();
                services.AddSingleton<InfusionPumpStickyBagService>();
                services.AddSingleton<MqttTopicOptions>();
                services.AddSingleton<IMqttClient>(provider => {
                    var serverOptions = provider.GetService<IOptions<ServerOptions>>()!;
                    var mqttClient = new MqttFactory().CreateMqttClient();
                    var mqttClientOption = new MqttClientOptionsBuilder()
                        .WithClientId(Guid.NewGuid().ToString())
                        .WithTcpServer(serverOptions.Value.ServerHost, serverOptions.Value.MqttPort)
                        .WithCredentials(Constants.MqttUser, Constants.MqttPwd)
                        .Build();

                    mqttClient.ConnectAsync(mqttClientOption);
                    mqttClient.UseDisconnectedHandler(e =>
                    {
                        Task.Delay(5000);
                        return mqttClient.ConnectAsync(mqttClientOption);
                    });

                    return mqttClient;
                });

                services.AddMemoryCache();
                services.AddSingleton<JsonHelper>();
                services.AddSingleton<JsonSerializerOptions>(p =>
                {
                    var jsonOptions = new JsonSerializerOptions();
                    JsonHelper.JsonOptionAction(jsonOptions);
                    return jsonOptions;
                });

                services.AddHostedService<HostedService>();
                
            })

            .Build();
        
        await host.RunAsync();
    }
}