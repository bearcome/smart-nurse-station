using System.Security.Claims;
using SmartNurseStation.Constant;

namespace SmartNurseStation.WebServer.AppCode;
public static class UserStatusManager
{
    public static UserStatus? GetUserStatus(this ControllerBase controllerBase)
    {
        return controllerBase.HttpContext.GetUserStatus();
    }
    public static UserStatus? GetUserStatus(this HttpContext httpContext)
    {
        var claims = httpContext.User?.Claims;
        var userId = claims?.FirstOrDefault(o => o.Type == Constants.ClaimTypes_UserId)?.Value;
        var deptId = claims?.FirstOrDefault(o => o.Type == Constants.ClaimTypes_DeptId)?.Value;
        var roles = claims?.FirstOrDefault(o => o.Type == ClaimTypes.Role)?.Value;
        var groupStr = claims?.FirstOrDefault(o => o.Type == ClaimTypes.GroupSid)?.Value;

       

        if (!Guid.TryParse(userId, out Guid userIdGuid) || !Guid.TryParse(deptId, out Guid deptIdGuid) || string.IsNullOrEmpty(roles))
            return null;

        var userStatus = new UserStatus { UserId = userIdGuid, DeptId = deptIdGuid, Roles = roles };
        if (Guid.TryParse(groupStr, out Guid groupId))
            userStatus.GroupId = groupId;

        return userStatus;
    }
}
