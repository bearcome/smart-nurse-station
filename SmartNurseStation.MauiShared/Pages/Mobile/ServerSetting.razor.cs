using BootstrapBlazorApp.Lib.IServices;
using Microsoft.AspNetCore.Authorization;
using SmartNurseStation.MauiShared.IServices;
using SmartNurseStation.MauiShared.Models;
using SmartNurseStation.ViewModel.BarCode;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.MauiShared.Pages.Mobile;
[AllowAnonymous]
public partial class ServerSetting
{
    [Inject]
    [NotNull]
    private AppSettings? AppSettings { get; set; }
    [Inject]
    [NotNull]
    private IAppSettingsManager? AppSettingsManager { get; set; }

    [Inject]
    [NotNull]
    private IAuthService? AuthService { get; set; }
    [Inject]
    [NotNull]
    NavigationManager? NavigationManager { get; set; }

    private async Task SaveSettings()
    {
        AppSettingsManager.SetAction(AppSettings);
        await ToastService.Warning("保存完成", "应用重启后生效！");
    }

    

    private async Task Logout()
    {
        await AuthService.Logout();
        NavigationManager.NavigateTo("/mobile/login");
    }
}