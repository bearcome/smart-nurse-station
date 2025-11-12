using MQTTnet.Client;
using MQTTnet.Client.Options;
using MQTTnet.Client.Receiving;
using SmartNurseStation.ViewModel.Mqtt;


namespace SmartNurseStation.WebServer.Mqtt;

public abstract class AbstractMqttClient : IDisposable
{
    protected readonly IMqttClient _mqttClient;
    protected readonly IMqttClientOptions _mqttClientOptions;
    protected readonly IMqttApplicationMessageReceivedHandler _mqttApplicationMessageReceivedHandler;
    protected readonly MqttTopicOptions _mqttTopicOptions;
    protected readonly NLog.ILogger _logger;
    public AbstractMqttClient(IMqttFactory mqttFactory, IMqttClientOptions mqttClientOptions,
        IMqttApplicationMessageReceivedHandler mqttApplicationMessageReceivedHandler,
        MqttTopicOptions mqttTopicOptions)
    {
        _mqttClient = mqttFactory.CreateMqttClient();
        _mqttClientOptions = mqttClientOptions;
        _mqttApplicationMessageReceivedHandler = mqttApplicationMessageReceivedHandler;
        _mqttTopicOptions = mqttTopicOptions;
        _logger = LogManager.GetCurrentClassLogger();
    }

    public async Task StartAsync(string subscribeTopic)
    {

        try
        {
            await _mqttClient.ConnectAsync(_mqttClientOptions);
            var res = await _mqttClient.SubscribeAsync(subscribeTopic);
            _mqttClient.UseApplicationMessageReceivedHandler(_mqttApplicationMessageReceivedHandler);
        }
        catch (Exception e)
        {
            _logger.Error(e);
        }


    }

    public void Dispose() => _mqttClient.Dispose();

}
