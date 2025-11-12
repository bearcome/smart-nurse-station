using System.Text.Json;
using MQTTnet;
using MQTTnet.Client;
using NLog;
using SmartNurseStation.Constant;
using SmartNurseStation.ViewModel.BarCode;

namespace Devices
{
    internal class PDAClient
    {
        private IMqttClient _mqttClient;
        private JsonSerializerOptions _jsonSerializerOptions;
        private readonly ILogger _logger;
        public PDAClient(IMqttClient mqttClient, JsonSerializerOptions jsonSerializerOptions)
        {
            _jsonSerializerOptions = jsonSerializerOptions;
            _mqttClient = mqttClient;
            _logger = LogManager.GetCurrentClassLogger();
        }
        public async Task Start()
        {
            while (true)
            {
                await Publish();
                await Task.Delay(10000);

            }

        }

        public async Task Publish()
        {

            var msg = new MqttApplicationMessageBuilder()
                   .WithPayload($"{BarCodeModel.PatientBarCodePrefix}:1dac37fd-3ed3-4b00-bc30-99275a2993a0")
                   .WithTopic(string.Format(Constants.PDAScanPubFormat, Guid.Empty))
                   .WithAtMostOnceQoS()
                   .Build();
          
            var msg2 = new MqttApplicationMessageBuilder()
                  .WithPayload($"{BarCodeModel.InfusionPumpBarCodePrefix}:1a31eacc-7d3d-4da5-ba73-5dfb5a38e379")
                  .WithTopic(string.Format(Constants.PDAScanPubFormat, Guid.Empty))
                  .WithAtMostOnceQoS()
                  .Build();
            await _mqttClient.PublishAsync(msg);
            _logger.Info("扫描 患者二维码");
            await Task.Delay(1000);
            //await _mqttClient.PublishAsync(msg1);
            //_logger.Info("扫描 输液秤二维码");
            //await Task.Delay(1000);
            await _mqttClient.PublishAsync(msg2);
            _logger.Info("扫描 输液泵二维码");


        }
    }
}
