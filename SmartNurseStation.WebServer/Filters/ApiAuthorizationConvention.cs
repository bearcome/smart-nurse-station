using Microsoft.AspNetCore.Mvc.ApplicationModels;

namespace SmartNurseStation.WebServer.Filters;

/// <summary>
/// 针对Api 添加授权过滤器
/// </summary>
public class ApiAuthorizationConvention : IApplicationModelConvention
{

    private readonly AsyncAuthorizationFilterAttribute _authorizationFilterAttribute;

    /// <summary>
    /// 
    /// </summary>
    /// <param name="asyncAuthorizationFilterAttribute"></param>
    public ApiAuthorizationConvention(AsyncAuthorizationFilterAttribute asyncAuthorizationFilterAttribute)
    {
        _authorizationFilterAttribute = asyncAuthorizationFilterAttribute;
    }

    /// <summary>
    /// 
    /// </summary>
    /// <param name="application"></param>
    public void Apply(ApplicationModel application)
    {
        //遍历所有的 Controller
        foreach (var controller in application.Controllers)
        {
            if (controller.ControllerType.IsDefined(typeof(ApiControllerAttribute), false))
                controller.Filters.Add(_authorizationFilterAttribute);
            
        }


    }
}