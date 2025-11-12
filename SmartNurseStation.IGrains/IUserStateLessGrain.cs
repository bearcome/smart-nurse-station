using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.User;

namespace SmartNurseStation.IGrains
{
    public interface IUserStateLessGrain : IStateLessGrain<User>
    {
        Task<User?> GetUser(LoginModel loginModel);
        Task<PageList<UserView>> GetPageList(PageQuery<UserQuery> pageQuery);

        Task AddUser(User user);
    }
}
