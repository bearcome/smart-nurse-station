using SmartNurseStation.IGrains.Group;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.Group;
public class GroupStateLessGrain:BaseStateLessGrain<DBModel.Group>, IGroupStateLessGrain
{

    public async Task<PageList<DBModel.Group>> GetPageListAuth(PageQuery pageQuery)
    {
        var query = from g in DBContext.Group
                    where g.DepartmentId == this.UserStatus!.DeptId
                    select g;

        return await query.ToPageListAsync(pageQuery);

    }

    public async Task<List<DBModel.Group>> GetListAuth()
    {
        return await EFHelper.GetListAsync<DBModel.Group>(x => x.DepartmentId == this.UserStatus!.DeptId);
    }
}
