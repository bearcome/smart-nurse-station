namespace SmartNurseStation.WebServer.Mqtt
{
    public class MqttServerStartedHandler : IMqttServerStartedHandler
    {
        private readonly ILogger _logger;
        public MqttServerStartedHandler()
        {
            _logger = LogManager.GetCurrentClassLogger();
        }
        public Task HandleServerStartedAsync(EventArgs eventArgs)
        {
            _logger.Info("Mqtt Server Started!");
            return Task.CompletedTask;
        }
    }
}
