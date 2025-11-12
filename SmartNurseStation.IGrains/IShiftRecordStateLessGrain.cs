using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.ShiftRecord;

namespace SmartNurseStation.IGrains;

public interface IShiftRecordStateLessGrain : IStateLessGrain<NursingShiftRecord>
{
    Task<List<NursingShiftRecord>> GetLatestList(int count);

    Task<PageList<NursingShiftRecord>> GetPageList(PageQuery<ShirtRecordQuery> pageQuery);
}