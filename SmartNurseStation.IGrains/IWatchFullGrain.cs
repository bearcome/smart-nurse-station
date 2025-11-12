namespace SmartNurseStation.IGrains;

public interface IWatchFullGrain : IBaseFullGrain<CatWatch>,IGrainWithIntegerKey
{
    Task Update(CatWatch watch);

    Task<List<CatWatch>?> GetListWithAuthority();

    Task<List<string>?> GetWatchListByGroupId(List<Guid> groupIdList);
}