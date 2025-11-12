using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains
{
    public class NurseStateLessGrain : BaseStateLessGrain<Nurse>, INurseStateLessGrain
    {
        public async Task<PageList<Nurse>> GetPageListAuth(PageQuery pageQuery)
        {
            var userStatus = this.UserStatus!;
            var query = from nurse in DBContext.Nurse
                        where nurse.DepartmentId == userStatus.DeptId
                        select nurse;

            return await query.ToPageListAsync(pageQuery);
        }

        public async Task<List<Nurse>> GetListAuth()
        {
            var userStatus = this.UserStatus!;
            var query = from nurse in DBContext.Nurse
                        where nurse.DepartmentId == userStatus.DeptId
                        select nurse;

            return await query.ToListAsync();
        }

    }
}
