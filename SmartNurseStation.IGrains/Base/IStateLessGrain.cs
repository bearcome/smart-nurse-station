using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.Base;

public interface IStateLessGrain<T> : IGrainWithIntegerKey where T : class
{

    Task<T?> FindAsync(params object[] keyValues);


    Task<int> GetCountAsync();


    Task<List<T>> GetListAsync();

    Task<PageList<T>> GetPageListAsync(PageQuery pageQuery);
}