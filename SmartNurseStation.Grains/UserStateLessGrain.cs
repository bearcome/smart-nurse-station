using SmartNurseStation.Common;
using SmartNurseStation.Common.Extensions;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.User;

namespace SmartNurseStation.Grains
{
    [StatelessWorker]
    public class UserStateLessGrain : BaseStateLessGrain<User>, IUserStateLessGrain
    {
        private readonly MD5Helper _md5Helper;

        public UserStateLessGrain(MD5Helper md5Helper)
        {
            _md5Helper = md5Helper;
        }

        public async Task<User?> GetUser(LoginModel loginModel)
        {
            var encPwd = _md5Helper.Encypt(loginModel.Password);
            return await DBContext.User.FirstOrDefaultAsync(o => o.UserName == loginModel.UserName && o.UserPassword == encPwd);
        }

        public async Task AddUser(User user)
        {
            user.UserPassword = _md5Helper.Encypt(user.UserPassword);
            var batchGrain = GrainFactory.GetGrain<IBatchGrain<User>>(0);
            await batchGrain.ExecuteAddState(user);
        }

        public async Task<PageList<UserView>> GetPageList(PageQuery<UserQuery> pageQuery)
        {
            var query = from user in DBContext.User
                        join dept in DBContext.Department on user.DepartmentId equals dept.DepartmentId
                        where user.DepartmentId == pageQuery.SearchModel.DepartmentId
                        select new UserView
                        {
                            DeptmentId = user.DepartmentId,
                            DeptmentName = dept.DeptmentName,
                            RealName = user.RealName,
                            RoleId = user.RoleId,
                            RoleName = Role.GetRoleById(user.RoleId).RoleName,
                            UserId = user.UserId,
                            UserName = user.UserName
                        };
            if (!string.IsNullOrEmpty(pageQuery.SearchModel.RealName))
            {
                query = query.Where(o => o.RealName.Contains(pageQuery.SearchModel.RealName));
            }

           
            return await query.ToPageListSearchAsync<UserView, UserQuery>(pageQuery);

        }


    }
}
