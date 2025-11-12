using SmartNurseStation.IGrains.Group;

namespace SmartNurseStation.Grains.Group;
public class GroupBedStateLessGrain : BaseStateLessGrain<DBModel.GroupBed>, IGroupBedStateLessGrain
{

    public async Task<List<GroupBed>?> GetGroupBedByGroup(Guid groupId)
    {
        return await EFHelper.GetListAsync<GroupBed>(x=>x.GroupId == groupId);
    }
}
