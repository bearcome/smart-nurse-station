using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains;

[StatelessWorker]
public abstract class BaseStateLessGrain<T> : BaseGrain where T : class
{


    public async Task<T?> FindAsync(params object[] keyValues)
    {
        return await EFHelper.FindAsync<T>(keyValues);
    }


    public async Task<int> GetCountAsync()
    {
        return await EFHelper.GetCountAsync<T>(null);
    }


    public async Task<List<T>> GetListAsync()
    {
        return await EFHelper.GetListAsync<T>(null);
    }

    public async Task<PageList<T>> GetPageListAsync(PageQuery pageQuery)
    {
        var query = from t in DBContext.Set<T>()
                    select t;
        return await query.ToPageListAsync<T>(pageQuery);
    }
}