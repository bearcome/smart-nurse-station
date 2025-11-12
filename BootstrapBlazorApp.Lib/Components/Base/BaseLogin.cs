
using BootstrapBlazorApp.Lib.Components.Base;
using BootstrapBlazorApp.Lib.IServices;

namespace BootstrapBlazorApp.Lib.Components.Base;

public class BaseLogin : BaseComponent
{
    [Inject]
    protected IAuthService AuthService { get; set; }

    [Inject]
    [NotNull]
    protected NavigationManager? NavigationManager { get; set; }

    [Inject]
    [NotNull]
    protected MessageService? MessageService { get; set; }

    protected LoginModel loginModel = new LoginModel();


    protected async Task<bool> HandleLogin(string redirectUrl)
    {
        var result = await AuthService.Login(loginModel);

        if (result != null && result.StateCode == ResponseStateCode.OK)
        {
            NavigationManager.NavigateTo(redirectUrl);
            return true;
        }
        else
        {
            await MessageService.Show(new MessageOption()
            {
                Color = Color.Danger,
                Content = "用户名或密码无效",
                Icon = "fa fa-exclamation-circle",
                ShowDismiss = true,
                Delay = 2000,
                ForceDelay = true
            });
        }
        return false;
    }
}