using BootstrapBlazorApp.Lib.Services;
using MQTTnet;
using MQTTnet.Client.Options;

namespace SmartNurseStation.MauiShared.Services
{
    public class InfusionPumpMqttClient : MqttClientService
    {
        public InfusionPumpMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
