using Microsoft.OpenApi.Models;
using SmartNurseStation.Constant;
using Swashbuckle.AspNetCore.SwaggerGen;

namespace SmartNurseStation.WebServer.AppCode
{
    /// <summary>
    /// Swagger插件 需要验证的方法中加入head参数token,platformKey
    /// 默认全都需要 token,platformKey  没有AllowAnonymousAttribute  则需要head参数token ,platformKey
    /// </summary>
    public class HttpHeaderOperation : IOperationFilter
    {
        public void Apply(OpenApiOperation operation, OperationFilterContext context)
        {
            var methodInfo = context.MethodInfo;

            bool isAuthorize = methodInfo.IsDefined(typeof(AuthorizeAttribute), true);
            bool isAllowAnonymous = methodInfo.IsDefined(typeof(AllowAnonymousAttribute), true) || methodInfo.DeclaringType!.IsDefined(typeof(AllowAnonymousAttribute), true);
            if (isAuthorize || (!isAuthorize && !isAllowAnonymous))
            {
                operation.Parameters.Add(new OpenApiParameter()
                {
                    //添加Authorization头部参数
                    Name = Constants.JwtTokenName,
                    In = ParameterLocation.Header,
                    Required = false
                });
            }
        }
    }
}
