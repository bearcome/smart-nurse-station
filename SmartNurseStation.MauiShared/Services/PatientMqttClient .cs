using BootstrapBlazorApp.Lib.Services;
using MQTTnet;
using MQTTnet.Client.Options;

namespace SmartNurseStation.MauiShared.Services
{
    public class PatientMqttClient : MqttClientService
    {
        public PatientMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
