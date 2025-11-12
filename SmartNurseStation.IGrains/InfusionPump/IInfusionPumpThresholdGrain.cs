namespace SmartNurseStation.IGrains.InfusionPump;

public interface IInfusionPumpThresholdGrain : IBaseFullGrain<InfusionPumpThreshold>
{
    Task<bool> CrossThreshold(double previous, double current);
    Task<bool> Update(InfusionPumpThreshold pumpThreshold);
    Task<bool> RemoveState(Guid pumpThresholdId);
}