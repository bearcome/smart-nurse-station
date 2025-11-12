
namespace SmartNurseStation.IGrains.Group;
public interface IGroupGrain : IBaseGrain<DBModel.Group>, IGrainWithGuidKey
{
    Task ClearGroupBed();
}