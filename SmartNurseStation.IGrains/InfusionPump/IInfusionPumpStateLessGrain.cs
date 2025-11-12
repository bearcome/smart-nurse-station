using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.IGrains.InfusionPump;

public interface IInfusionPumpStateLessGrain : IStateLessGrain<DBModel.InfusionPump>
{
    Task<List<DBModel.InfusionPump>> GetFreePumpList(Guid deptId);
    Task<byte> GetMaxPumpId();

    Task<bool> ExistPumpId(byte netId);

    Task<List<PumpView>> GetListWithDefBed();
}