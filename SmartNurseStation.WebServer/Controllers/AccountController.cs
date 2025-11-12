using System.Security.Claims;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using SmartNurseStation.Constant;
using SmartNurseStation.WebServer.Jwt;

namespace SmartNurseStation.WebServer.Controllers;
#pragma warning disable CA1416 // 验证平台兼容性

[AllowAnonymous]
public class AccountController : Controller
{
    private readonly IClusterClient _clusterClient;
    private readonly JwtSetting _jwtSetting;
    public AccountController(IClusterClient clusterClient, JwtSetting jwtSetting)
    {
        _clusterClient = clusterClient;
        _jwtSetting = jwtSetting;
    }

    [HttpGet]
    public IActionResult Login()
    {
        return View();
    }


    [HttpPost]
    public async Task<IActionResult> Login(string userName, string password)
    {
        var userStateLessGrain = _clusterClient.GetGrain<IUserStateLessGrain>(0);
        var result = await userStateLessGrain.GetUser(new LoginModel { Password = password, UserName = userName });

        if (result == null)
            return View();

        var role = Role.GetRoleById(result.RoleId);
        var claims = new[]
        {
            new Claim(ClaimTypes.Name, result.UserName),
            new Claim(Constants.ClaimTypes_UserId,result.UserId.ToString()),
            new Claim(Constants.ClaimTypes_DeptId,result.DepartmentId.ToString()),
            new Claim(ClaimTypes.Role,role.RoleCode)
        };

        AuthenticationProperties authenticationProperties = new AuthenticationProperties
        {
            ExpiresUtc = DateTime.Now.AddMinutes(_jwtSetting.JwtExpiresMinute),

        };

        var identity = new ClaimsIdentity(CookieAuthenticationDefaults.AuthenticationScheme);
        identity.AddClaims(claims);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity), authenticationProperties);
        return Redirect("/");
    }
    [HttpGet]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync();
        return Redirect("/Account/Login");
    }
}
