namespace SmartNurseStation.WebServer.Mqtt;
public class MqttServerConnectionValidator : IMqttServerConnectionValidator
{
    private readonly NLog.ILogger _logger;
    public MqttServerConnectionValidator()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }
    public Task ValidateConnectionAsync(MqttConnectionValidatorContext context)
    {
        if (context.Username == Constant.Constants.MqttUser && context.Password == Constant.Constants.MqttPwd)
        {
            context.ReasonCode = MQTTnet.Protocol.MqttConnectReasonCode.Success;
            _logger.Info($"mqtt client {context.ClientId} Connect Success!");
            return Task.CompletedTask;
        }
        context.ReasonCode = MQTTnet.Protocol.MqttConnectReasonCode.NotAuthorized;
        _logger.Warn($"mqtt client {context.ClientId} Connect Failed!");
        return Task.CompletedTask;
    }
}
