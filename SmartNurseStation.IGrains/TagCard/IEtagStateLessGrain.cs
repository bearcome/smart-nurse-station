using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.TagCard;
public interface IEtagStateLessGrain : IStateLessGrain<Etag>
{
    Task<List<Etag>> GetListAuthAsync();
    Task<PageList<Etag>> GetPageListAuthAsync(PageQuery pageQuery);
}