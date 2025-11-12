using MQTTnet.AspNetCore.Extensions;

namespace SmartNurseStation.WebServer.Mqtt;

public static class MqttExtension
{
    public static void AddMqttServer(this IServiceCollection services, IConfiguration configuration)
    {
        services.AddSingleton<MqttServerConnectionValidator>();
        services.AddHostedMqttServerWithServices(mqttServerOptionBuilder =>
        {
            ILogger _logger = LogManager.GetLogger("MqttServer");
            var mqttServerId = Guid.NewGuid().ToString();
            mqttServerOptionBuilder
                .WithoutDefaultEndpoint()
                .WithDefaultEndpointPort(configuration.GetValue<int>("MqttServerPort"))
                .WithClientId(mqttServerId)
                .WithConnectionValidator(mqttServerOptionBuilder.ServiceProvider.GetService<MqttServerConnectionValidator>());
            _logger.Info($"MqttServer Started! ClientId:{mqttServerId}");
        });
        services.AddMqttConnectionHandler();
        services.AddConnections();

        services.AddSingleton<IMqttFactory>(new MqttFactory());
        services.AddSingleton<IMqttServerClientDisconnectedHandler, MqttClientDisconnectedHandler>();

    }

    public static void UseMqttServer(this IApplicationBuilder app)
    {

        app.UseMqttServer(opt =>
        {
            opt.UseApplicationMessageReceivedHandler(e =>
            {
                ILogger _logger = LogManager.GetLogger("ApplicationMessageReceivedHandler");
                _logger.Info($"ClientId\t{e.ClientId}");
                _logger.Info($"Topic\t{e.ApplicationMessage.Topic}");
                _logger.Info($"Qos\t{e.ApplicationMessage.QualityOfServiceLevel}");
                _logger.Info($"Payload:\t{Encoding.UTF8.GetString(e.ApplicationMessage.Payload)}");
            });
            opt.UseClientConnectedHandler(e =>
            {

                ILogger _logger = LogManager.GetLogger("ClientConnectedHandler");
                _logger.Info($"ClientId\t{e.ClientId} Connected!");
            });
            opt.UseClientDisconnectedHandler(app.ApplicationServices.GetService<IMqttServerClientDisconnectedHandler>());
        });
    }
}