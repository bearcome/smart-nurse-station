using SmartNurseStation.IGrains.Group;

namespace SmartNurseStation.Grains.Group;
/// <summary>
/// 
/// </summary>
public class GroupBedGrain: BaseFullGrain<GroupBed>, IGroupBedGrain
{


    public async Task RemoveGroup(Guid groupId)
    {
        var delList = StateList?.Where(x => x.GroupId == groupId).ToList();
        if (delList != null)
        {
            var batchGrain = GrainFactory.GetGrain<IBatchGrain<GroupBed>>(0);
            await batchGrain.ExecuteDeleteStateList(delList);
            StateList!.RemoveAll(x => x.GroupId == groupId);
        }
    }

    public async Task<List<string>?> GetWatchListRelated(Guid bedId)
    {
        var groupList =  StateList?.Where(x => x.BedId == bedId).Select(x => x.GroupId).ToList();
        if (groupList == null || !groupList.Any())
            return null;

        var watchFullGrain = GrainFactory.GetGrain<IWatchFullGrain>(0);
        return await watchFullGrain.GetWatchListByGroupId(groupList);
    }

    public async Task<List<Guid>?> GetBedListRelated(Guid groupId)
    {
        await Task.CompletedTask;
        return StateList?.Where(x => x.GroupId == groupId).Select(x=>x.BedId).ToList();
    }


    public async Task<List<Guid>?> GetRelatedGroupList(Guid bedId)
    {
        await Task.CompletedTask;
        return StateList?.Where(x => x.BedId == bedId).Select(x => x.GroupId).ToList();
    }
}