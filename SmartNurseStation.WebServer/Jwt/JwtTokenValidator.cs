using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;

namespace SmartNurseStation.WebServer.Jwt;

/// <summary>
/// JWT token 认证
/// </summary>
public class JwtTokenValidator : JwtSecurityTokenHandler, ISecurityTokenValidator
{
    private readonly NLog.ILogger _logger;
    public JwtTokenValidator()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }

    //验证token
    ClaimsPrincipal ISecurityTokenValidator.ValidateToken(string securityToken, TokenValidationParameters validationParameters, out SecurityToken validatedToken)
    {
        return base.ValidateToken(securityToken, validationParameters, out validatedToken);
    }
}