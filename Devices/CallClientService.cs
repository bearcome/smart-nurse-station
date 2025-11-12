using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;
using NLog;
using SmartNurseStation.Client.Model;
using SmartNurseStation.ViewModel.CallSystem;

namespace Devices
{
    class CallClientService : IHostedService
    {
        private readonly IOptions<ClientOptions> _clientInfoOption;
        private readonly IServiceProvider _serviceProvider;
        private readonly JsonSerializerOptions _jsonSerializerOptions;
        private readonly ILogger _logger;
        Random random = new Random();

        public CallClientService(IOptions<ClientOptions> clientInfoOption, IServiceProvider serviceProvider, JsonSerializerOptions jsonSerializerOptions)
        {
            _clientInfoOption = clientInfoOption;
            _serviceProvider = serviceProvider;
            _jsonSerializerOptions = jsonSerializerOptions;
            _logger = LogManager.GetCurrentClassLogger();
        }

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _ = StartJob();
            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken) => Task.CompletedTask;

        private async Task StartJob()
        {
            CallerInfo callInfo = new CallerInfo
            {
                CallerNumber = 1,
                DepartmentId = _clientInfoOption.Value.DepartmentId
            };

            HttpClient httpClient = _serviceProvider.GetService<HttpClient>()!;

            while (true)
            {
                callInfo.CallerNumber = (byte)random.Next(1, 20);
                await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/calling", callInfo, _jsonSerializerOptions);
                _logger.Info($"{callInfo.CallerNumber}床呼叫中！");
                await Task.Delay(10000);
                callInfo.CallerNumber = (byte)random.Next(1, 20);
                await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/calling", callInfo, _jsonSerializerOptions);
                _logger.Info($"{callInfo.CallerNumber}床呼叫中！");
                await Task.Delay(10000);
                callInfo.CallerNumber = (byte)random.Next(1, 20);
                await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/answer", callInfo, _jsonSerializerOptions);
                _logger.Info($"{callInfo.CallerNumber}床已接听！");
                await Task.Delay(10000);
                callInfo.CallerNumber = (byte)random.Next(1, 20);
                await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/answer", callInfo, _jsonSerializerOptions);
                _logger.Info($"{callInfo.CallerNumber}床已接听！");


                await Task.Delay(10000);

            }
        }
    }
}
