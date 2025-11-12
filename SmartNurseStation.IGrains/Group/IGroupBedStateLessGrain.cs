namespace SmartNurseStation.IGrains.Group;
public interface IGroupBedStateLessGrain : IStateLessGrain<DBModel.GroupBed>
{
    Task<List<GroupBed>?> GetGroupBedByGroup(Guid groupId);
}