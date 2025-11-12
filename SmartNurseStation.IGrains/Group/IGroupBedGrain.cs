namespace SmartNurseStation.IGrains.Group;
public interface IGroupBedGrain: IBaseFullGrain<GroupBed>
{
    public Task RemoveGroup(Guid groupId);

    public Task<List<string>?> GetWatchListRelated(Guid bedId);

    public Task<List<Guid>?> GetBedListRelated(Guid GroupId);

    public Task<List<Guid>?> GetRelatedGroupList(Guid bedId);
}