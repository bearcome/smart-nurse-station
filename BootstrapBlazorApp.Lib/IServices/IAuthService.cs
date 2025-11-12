namespace BootstrapBlazorApp.Lib.IServices;

public interface IAuthService
{
    Task<ResponseModel<string>> Login(LoginModel loginModel);
    Task Logout();

}
