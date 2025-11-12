using SmartNurseStation.IGrains.Group;

namespace SmartNurseStation.Grains.Group;
public class GroupGrain:BaseStateGrainNotNull<DBModel.Group>,IGroupGrain
{
    public override async Task DeleteDeactivate()
    {
        await ClearGroupBed();
        await base.DeleteDeactivate();
    }

    public async Task ClearGroupBed()
    {
        var groupBedGrain = GrainFactory.GetGrain<IGroupBedGrain>(0);
        await groupBedGrain.RemoveGroup(this.State.GroupId);
    }
}