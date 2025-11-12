using SmartNurseStation.MauiShared.IServices;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.MauiShared.Pages.InfusionPumpPage;

public partial class InfusionPumpCard
{

    [Parameter]
    [NotNull]
    public InfusionPumpCardInfo? InfusionPumpCardInfo { get; set; }

    [Inject]
    [NotNull]
    public IVibrationService? VibrationService { get; set; }



    protected override void OnInitialized()
    {
        base.OnInitialized();

        InfusionPumpCardInfo.PropertyChanged -= StateChanged;
        InfusionPumpCardInfo.PropertyChanged += StateChanged;
    }

    protected override Task OnAfterRenderAsync(bool firstRender)
    {
         return base.OnAfterRenderAsync(firstRender);
    }

    private void StateChanged(object? sender, PropertyChangedEventArgs e)
    {
        this.InvokeAsync(() => this.StateHasChanged());
        
        if (InfusionPumpCardInfo.InfusionPumpStatus.IsCrossThreshold)
        {
            this.InvokeAsync(async () => {
                await VibrationService.Vibrate();
                await AutoAlarm(@$"{InfusionPumpCardInfo.PatientCard.BedNO}床药液剩余量
                            {InfusionPumpCardInfo.InfusionPumpStatus.Preset - InfusionPumpCardInfo.InfusionPumpStatus.Cumulative}ml,
                            剩余时间{TimeLeftSpeechText()} ");

            });
           
        }
        
    }

    private async Task ShowConfigForm()
    {
        if (InfusionPumpCardInfo.InfusionPumpStatus.RunStatus == RunStatusEnum.ShutDown)
            return;

        var op = new DialogOption()
        {
            Title = $"设备控制-{InfusionPumpCardInfo.PatientCard.BedNO}床-{InfusionPumpCardInfo.InfusionPumpStatus.PumpNetId}泵",
            ShowFooter = false,
            Size = Size.ExtraSmall,
             
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<CommandForm>(new Dictionary<string, object?>
        {
            { nameof(CommandForm.PumpNetId),InfusionPumpCardInfo.InfusionPumpStatus.PumpNetId},
            { nameof(CommandForm.InfusionPumpCardInfo),InfusionPumpCardInfo}
        }).Render();

        await DialogService.Show(op);
    }


}
