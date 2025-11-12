namespace SmartNurseStation.WebServer.Mqtt;

public class MqttClientDisconnectedHandler : IMqttServerClientDisconnectedHandler
{
    private readonly NLog.ILogger _logger;
    public MqttClientDisconnectedHandler()
    {
        _logger = LogManager.GetLogger("ClientDisconnectedHandler");
    }
    public Task HandleClientDisconnectedAsync(MqttServerClientDisconnectedEventArgs eventArgs)
    {
        _logger.Info($"ClientId\t{eventArgs.ClientId} Disconnected!");
        return Task.CompletedTask;
    }
}
