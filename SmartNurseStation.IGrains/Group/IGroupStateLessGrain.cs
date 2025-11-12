using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.Group;
public interface IGroupStateLessGrain:IStateLessGrain<DBModel.Group>
{
    Task<PageList<DBModel.Group>> GetPageListAuth(PageQuery pageQuery);
    Task<List<DBModel.Group>> GetListAuth();
}