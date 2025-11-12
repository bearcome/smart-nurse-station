using MQTTnet;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Shared.Services
{
    public class InfusionMqttClient : MqttClientService
    {
        public InfusionMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
