using Microsoft.AspNetCore.Mvc.Filters;
using Orleans.Runtime;
using SmartNurseStation.Constant;

namespace SmartNurseStation.WebServer.Filters;

public class AsyncActionFilter : ActionFilterAttribute, IAsyncActionFilter
{
    public override async Task OnActionExecutionAsync(ActionExecutingContext context, ActionExecutionDelegate next)
    {

        //向Orleans上下文中传递 UserStatus
        var userStatus = context.HttpContext.GetUserStatus();
        if (userStatus != null)
            RequestContext.Set(Constants.OrleansUserContextKey, userStatus);


        await next();

    }

}
