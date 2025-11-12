using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using SmartNurseStation.Constant;

namespace SmartNurseStation.WebServer.Jwt
{
    public class JwtBearerEvent : JwtBearerEvents
    {
        public JwtBearerEvent()
        {

        }


        public override Task AuthenticationFailed(AuthenticationFailedContext context)
        {
            //context.HttpContext.RequestServices.GetService<>();
            return base.AuthenticationFailed(context);
        }

        public override Task Challenge(JwtBearerChallengeContext context)
        {
            return Task.CompletedTask;
        }

        public override Task Forbidden(ForbiddenContext context)
        {
            return Task.CompletedTask;
        }

        public override Task MessageReceived(MessageReceivedContext context)
        {
            var token = context.Request.Headers[Constants.JwtTokenName];

            context.Token = token.FirstOrDefault();
            return Task.CompletedTask;
        }

        /// <summary>
        /// 请求时token验证
        /// </summary>
        /// <param name="context"></param>
        /// <returns></returns>
        public override Task TokenValidated(TokenValidatedContext context)
        {
            var claims = (context.SecurityToken as JwtSecurityToken)?.Claims;
            var userId = claims?.FirstOrDefault(o => o.Type == Constants.ClaimTypes_UserId)?.Value;
            if (!string.IsNullOrEmpty(userId))
            {
                context.HttpContext.User = new ClaimsPrincipal(new ClaimsIdentity(claims));
                context.Success();
            }
            else
            {
                //context.Result = new JsonResult(ResponseModel.Unauthorized);
                context.Fail("Unauthorized");
            }

            return Task.CompletedTask;
        }
    }
}
