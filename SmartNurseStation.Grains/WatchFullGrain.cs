namespace SmartNurseStation.Grains;

public class WatchFullGrain : BaseFullGrain<CatWatch>, IWatchFullGrain
{
    public async Task<List<CatWatch>?> GetListWithAuthority()
    {
        var deptStateLessGrain = GrainFactory.GetGrain<IDepartmentStateLessGrain>(0);
        var deptList = await deptStateLessGrain.GetAuthorityDeptList();
        return StateList?.Where(o => deptList.Select(d => d.DepartmentId).Contains(o.DepartmentId)).ToList();
    }

    public async Task<List<string>?> GetWatchListByGroupId(List<Guid> groupIdList)
    {
        await Task.CompletedTask;
        if (!groupIdList.Any())
            return null;

        var watchList = StateList?.Where(x => groupIdList.Contains(x.GroupId));
        return watchList?.Select(x => x.CatWatchId).ToList();
    }

    public async Task Update(CatWatch watch)
    {
        var existObj = this.StateList?.FirstOrDefault(x => x.CatWatchId == watch.CatWatchId);
        if (existObj == null)
        {
            throw new Exception($"CatWatch {watch.CatWatchId} not exist!");
        }

        existObj.DepartmentId = watch.DepartmentId;
        existObj.WatchAlias = watch.WatchAlias;
        existObj.GroupId = watch.GroupId;
        var batchGrain = GrainFactory.GetGrain<IBatchGrain<CatWatch>>(0);
        await batchGrain.ExecuteUpdateState(existObj);

    }

}