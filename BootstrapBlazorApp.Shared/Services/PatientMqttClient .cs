using MQTTnet;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Shared.Services
{
    public class PatientMqttClient : MqttClientService
    {
        public PatientMqttClient(IMqttClientOptions mqttClientOptions, IMqttFactory mqttFactory) : base(mqttClientOptions, mqttFactory)
        {

        }
    }
}
