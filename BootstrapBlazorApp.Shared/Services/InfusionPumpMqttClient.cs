using MQTTnet;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Shared.Services
{
    public class InfusionPumpMqttClient : MqttClientService
    {
        public InfusionPumpMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
