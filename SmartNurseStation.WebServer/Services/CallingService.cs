using SmartNurseStation.ViewModel.CallSystem;
using SmartNurseStation.ViewModel.Mqtt;

namespace SmartNurseStation.WebServer.Services;

public class CallingService
{

    private readonly IClusterClient _clusterClient;
    private readonly IMqttServer _mqttServer;
    private readonly JsonHelper _jsonHelper;
    private readonly MqttTopicOptions _mqttTopicOptions;
    public CallingService(IClusterClient clusterClient, IMqttServer mqttServer, JsonHelper jsonHelper, MqttTopicOptions mqttTopicOptions)
    {
        _clusterClient = clusterClient;
        _mqttServer = mqttServer;
        _jsonHelper = jsonHelper;
        _mqttTopicOptions = mqttTopicOptions;
    }

    public async Task UpdateCallState(CallState callState, Guid departmentId, int callerNumber)
    {

        var topic = _mqttTopicOptions.GetPhonePubFilter(departmentId); ;
        var msg = new MqttApplicationMessageBuilder()
          .WithTopic(topic)
          .WithAtMostOnceQoS()
          .WithPayload(_jsonHelper.Serialize(callState))
          .Build();
        await _mqttServer.PublishAsync(msg);

        var callGrain = _clusterClient.GetGrain<ICallGrain>(callerNumber);
        await callGrain.Update(callState.CallStatus);

    }


}