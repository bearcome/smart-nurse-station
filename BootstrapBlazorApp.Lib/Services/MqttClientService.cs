using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Client.Options;

namespace BootstrapBlazorApp.Lib.Services
{
    public class MqttClientService : IDisposable
    {
        private readonly IMqttClient _mqttClient;
        private readonly IMqttClientOptions _mqttClientOptions;

        private List<string> _subscribTopicList = new List<string>();
        private bool _disposedValue;

        public MqttClientService(IMqttClientOptions mqttClientOptions,
            IMqttFactory mqttFactory)
        {
            _mqttClientOptions = mqttClientOptions;
            _mqttClient = mqttFactory.CreateMqttClient();
        }

        public async Task StartAsync()
        {

            if (!_mqttClient.IsConnected && !_disposedValue)
                await _mqttClient.ConnectAsync(_mqttClientOptions);

            _mqttClient.UseDisconnectedHandler(async e =>
            {
                await Task.Delay(5000);
                await _mqttClient.ConnectAsync(_mqttClientOptions);
                foreach (var topicFilter in _subscribTopicList)
                {
                    await _mqttClient.SubscribeAsync(topicFilter);
                }
            });



        }
        public void UseApplicationMessageReceivedHandler(Func<MqttApplicationMessageReceivedEventArgs, Task> handler)
        {
            _mqttClient.UseApplicationMessageReceivedHandler(handler);
        }

        public async Task SubscribeAsync(string subscribTopic)
        {
            if(_disposedValue)
                return;
            _subscribTopicList.Add(subscribTopic);
            await _mqttClient.SubscribeAsync(subscribTopic);
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    _mqttClient.Dispose();
                }
                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }


    }
}
