using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.Duty;
public interface INurseDutyGrain:IGrainWithGuidKey
{
    Task<List<SelectItem<Guid>>?> GetDutyBedList();

    Task UpdateList(List<NurseDuty>? list);
}