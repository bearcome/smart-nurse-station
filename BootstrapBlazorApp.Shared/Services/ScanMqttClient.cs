using MQTTnet;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Shared.Services
{
    public class ScanMqttClient : MqttClientService
    {
        public ScanMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
