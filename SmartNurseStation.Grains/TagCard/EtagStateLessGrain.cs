using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.IGrains.TagCard;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.TagCard;
public class EtagStateLessGrain : BaseStateLessGrain<Etag>, IEtagStateLessGrain
{
    public async Task<List<Etag>> GetListAuthAsync()
    {
        var deptId = this.UserStatus!.DeptId;

        var query = from e in DBContext.Etag
                    where e.DepartmentId == deptId
                    select e;
        return await query.ToListAsync();
    }

    public async Task<PageList<Etag>> GetPageListAuthAsync(PageQuery pageQuery)
    {
        var deptId = this.UserStatus!.DeptId;

        var query = from e in DBContext.Etag
                    where e.DepartmentId == deptId
                    select e;
        return await query.ToPageListAsync<Etag>(pageQuery);
    }

}