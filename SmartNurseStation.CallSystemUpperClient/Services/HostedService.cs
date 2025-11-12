using Microsoft.Extensions.Hosting;

namespace SmartNurseStation.Client.Services;

public class HostedService : IHostedService
{
    private readonly CallService _callService;
    private readonly InfusionPumpService _infusionPumpService;
    public HostedService(CallService callService, InfusionPumpService infusionPumpService)
    {
        _callService = callService;
        _infusionPumpService = infusionPumpService;
    }
    public async Task StartAsync(CancellationToken cancellationToken)
    {
        _ = _callService.StartAsync();
        _ = _infusionPumpService.StartAsync();
        await Task.CompletedTask;
    }
    public Task StopAsync(CancellationToken cancellationToken)
    {
        return Task.CompletedTask;
    }
}