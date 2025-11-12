using MQTTnet;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Shared.Services
{
    public class TempMqttClient : MqttClientService
    {
        public TempMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
