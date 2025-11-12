using SmartNurseStation.ViewModel.Duty;

namespace SmartNurseStation.IGrains.Duty;
public interface INurseDutyStateLessGrain:IStateLessGrain<NurseDuty>
{
    Task<List<DutyView>> GetDutyListAuth();
}