using SmartNurseStation.ViewModel.User;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class UserController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public UserController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<UserView>>> GetBedPageList([FromQuery] PageQuery<UserQuery> pageQuery)
    {
        var userStatus = this.GetUserStatus();
        pageQuery.SearchModel.DepartmentId = userStatus!.DeptId;

        var userStateLessGrain = _clusterClient.GetGrain<IUserStateLessGrain>(0);
        return new ResponseModel<PageList<UserView>>(await userStateLessGrain.GetPageList(pageQuery));
    }


    [HttpPost]
    public async Task<ResponseModel> AddUser([FromBody] UserAddEdit userEdit)
    {

        var user = new User
        {
            DepartmentId = userEdit.DeptmentId,
            RealName = userEdit.RealName,
            RoleId = userEdit.RoleId,
            UserId = userEdit.UserId,
            UserName = userEdit.UserName,
            UserPassword = userEdit.UserPassword,
            GroupId = userEdit.Group
        };

        var userStateLessGrain = _clusterClient.GetGrain<IUserStateLessGrain>(0);
        await userStateLessGrain.AddUser(user);

        return ResponseModel.Ok;
    }




    [HttpDelete("{userId}")]
    public async Task<ResponseModel> DeleteBed(Guid userId)
    {
        var userGrain = _clusterClient.GetGrain<IUserGrain>(userId);
        await userGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }

    [HttpPut("pwd")]
    public async Task<ResponseModel> PwdUpdate([FromBody] UserPwdEdit pwdModel)
    {
        var userStatus = this.GetUserStatus();
        var userGrain = _clusterClient.GetGrain<IUserGrain>(userStatus!.UserId);
        var validOriginalPwd = await userGrain.EnsurePwd(pwdModel.UserPasswordOriginal);
        if (!validOriginalPwd)
        {
            return new ResponseModel { Message = "原密码不正确", StateCode = ResponseStateCode.PasswordInvalid };
        }
        await userGrain.UpdatePwd(pwdModel.UserPasswordNew);

        return ResponseModel.Ok;
    }
}

