using BootstrapBlazorApp.Lib.Components.Base;
using Microsoft.AspNetCore.Authorization;

namespace SmartNurseStation.MauiShared.Pages.Mobile;

[AllowAnonymous]
public partial class MobileLogin:BaseLogin
{
    [Inject]
    [NotNull]
    private IAppSettingsManager? AppSettingsManager { get; set; }

    private bool RememberPwd { get; set; }

    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);
        if (firstRender)
        {
            loginModel.UserName = AppSettingsManager.ReadKey($"{nameof(LoginModel)}.{nameof(LoginModel.UserName)}","");
            loginModel.Password = AppSettingsManager.ReadKey($"{nameof(LoginModel)}.{nameof(LoginModel.Password)}","");
        }
    }

    private async Task HandleLogin(EditContext editContext)
    {
        var success = await HandleLogin();

        if (success && RememberPwd)
        {
            AppSettingsManager.SetKeyValue($"{nameof(LoginModel)}.{nameof(LoginModel.UserName)}", loginModel.UserName);
            AppSettingsManager.SetKeyValue($"{nameof(LoginModel)}.{nameof(LoginModel.Password)}", loginModel.Password);
            NavigationManager.NavigateTo("/");
        }
        

    }
    protected async Task<bool> HandleLogin()
    {
        var result = await AuthService.Login(loginModel);

        if (result != null && result.StateCode == ResponseStateCode.OK)
        {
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