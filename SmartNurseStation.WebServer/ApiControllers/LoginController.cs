using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using Microsoft.IdentityModel.Tokens;
using SmartNurseStation.Constant;
using SmartNurseStation.WebServer.Jwt;

namespace SmartNurseStation.WebServer.ApiControllers;


[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class LoginController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;
    private readonly JwtSetting _jwtSetting;
    private readonly JwtTokenValidator _jwtTokenValidator;
    public LoginController(IClusterClient clusterClient, JwtSetting jwtSetting, JwtTokenValidator jwtTokenValidator)
    {
        _clusterClient = clusterClient;
        _jwtSetting = jwtSetting;
        _jwtTokenValidator = jwtTokenValidator;
        _logger = LogManager.GetCurrentClassLogger();
    }

    /// <summary>
    /// 登录
    /// </summary>
    /// <param name="loginModel"></param>
    /// <returns></returns>
    [HttpPost]
    public async Task<ResponseModel<string>> Login([FromBody] LoginModel loginModel)
    {
        var userStateLessGrain = _clusterClient.GetGrain<IUserStateLessGrain>(0);
        var result = await userStateLessGrain.GetUser(loginModel);

        if (result == null)
            return ResponseModel<string>.ArgsInvalid;

        var role = Role.GetRoleById(result.RoleId);
        var claims = new[]
        {
                new Claim(ClaimTypes.Name, result.UserName),
                new Claim(Constants.ClaimTypes_UserId,result.UserId.ToString()),
                new Claim(Constants.ClaimTypes_DeptId,result.DepartmentId.ToString()),
                new Claim(ClaimTypes.Role,role.RoleCode),
                new Claim(ClaimTypes.GroupSid,result.GroupId?.ToString()??"")
            };

        var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(_jwtSetting.JwtSecretKey));
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);
        var expiry = DateTime.Now.AddMinutes(_jwtSetting.JwtExpiresMinute);

        var token = new JwtSecurityToken(
            _jwtSetting.JwtIssuer,
            _jwtSetting.JwtAudience,
            claims,
            expires: expiry,
            signingCredentials: creds
        );

        //RefreshToken
        //var refClaims = new[]
        //{
        //    new Claim("role","refresh")
        //};
        //var refreshToken = new JwtSecurityToken(
        //    _jwtSetting.JwtIssuer,
        //    _jwtSetting.JwtAudience,
        //    claims,
        //    expires: expiry,
        //    signingCredentials: creds
        //);
        return new ResponseModel<string>(_jwtTokenValidator.WriteToken(token));
    }

}