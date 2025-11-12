using Microsoft.AspNetCore.Mvc.Abstractions;
using Microsoft.AspNetCore.Mvc.Controllers;
using Microsoft.AspNetCore.Mvc.Filters;
using SmartNurseStation.Constant;

namespace SmartNurseStation.WebServer.Filters;

/// <summary>
/// 授权筛选器最先运行，用于确定是否已针对当前请求为当前用户授权。 如果请求未获授权，它们可以让管道短路。
/// </summary>
public class AsyncAuthorizationFilterAttribute : Attribute, IAsyncAuthorizationFilter
{

    public AsyncAuthorizationFilterAttribute()
    {
    }


    private Dictionary<ActionDescriptor, bool> _context = new Dictionary<ActionDescriptor, bool>();

    /// <summary>
    /// 接口请求拦截
    /// </summary>
    /// <param name="context"></param>
    /// <returns></returns>
    public Task OnAuthorizationAsync(AuthorizationFilterContext context)
    {

        if (!(context.ActionDescriptor is ControllerActionDescriptor controllerActionDescriptor))
        {
            return Task.CompletedTask;
        }
        if (_context.TryGetValue(context.ActionDescriptor, out bool authoize))
        {
            if (authoize)
            {
                SetUserStatus(context);
            }
            else
            {
                context.HttpContext.User = new();
            }
            return Task.CompletedTask;
        }


        var methodInfo = controllerActionDescriptor.MethodInfo;
        bool isAuthorize = methodInfo.IsDefined(typeof(AuthorizeAttribute), true);
        bool isAllowAnonymous = methodInfo.IsDefined(typeof(AllowAnonymousAttribute), true) || methodInfo.DeclaringType!.IsDefined(typeof(AllowAnonymousAttribute), true);

        if (!isAuthorize && isAllowAnonymous)
        {
            _context.TryAdd(context.ActionDescriptor, false);
            context.HttpContext.User = new();
        }
        else
        {
            _context.TryAdd(context.ActionDescriptor, true);
            SetUserStatus(context);
        }
        return Task.CompletedTask;
    }

    private void SetUserStatus(AuthorizationFilterContext context)
    {
        var userId = context.HttpContext.User.FindFirst(Constants.ClaimTypes_UserId)?.Value;
        if (string.IsNullOrEmpty(userId) || !Guid.TryParse(userId, out Guid res))
        {
            context.Result = new JsonResult(ResponseModel.Unauthorized);
        }
    }

}
