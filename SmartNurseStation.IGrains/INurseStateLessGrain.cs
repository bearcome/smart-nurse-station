using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains;

public interface INurseStateLessGrain : IStateLessGrain<Nurse>
{
    Task<PageList<Nurse>> GetPageListAuth(PageQuery pageQuery);
    Task<List<Nurse>> GetListAuth();
}