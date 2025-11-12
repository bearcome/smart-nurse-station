using SmartNurseStation.MauiShared.IServices;
using SmartNurseStation.ViewModel.BarCode;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.MauiShared.Pages.Mobile;
public partial class InfusionPumpBind : IDisposable
{

    [Inject]
    [NotNull]
    private IQrcodeScanService? QrcodeScanService { get; set; }

    private PatientCard? PatientCard { get; set; }

    private InfusionPump? InfusionPump { get; set; }


    private bool AutoConfirm;
    private bool DisposedValue;

    private bool DisableBindBtn => AutoConfirm || ProcessValue != 100;
    private int ProcessValue
    {
        get
        {
            return (PatientCard == null && InfusionPump == null) ?
            0 : (PatientCard != null && InfusionPump != null) ? 100 : 50;
        }
        set { }
    }

    protected override void OnInitialized()
    {
        QrcodeScanService.ReceivedFunc -= ScanPatientOrPump;
        QrcodeScanService.ReceivedFunc += ScanPatientOrPump;
    }
    private async Task ScanPatientOrPump(string content)
    {
        var barcode = new BarCodeModel(content);
        if (barcode.IsPatientBarCode())
        {
            var patientId = barcode.ReadPatientId();
            var res = await HttpService.GetFromJsonAsync<PatientCard>($"patient/card/{patientId}");
            if (res != null)
            {
                PatientCard = res;
                await this.InvokeAsync(() => this.StateHasChanged());
            }
        }
        else if (barcode.IsInfusionPumpBarCode())
        {
            Guid infusionPumpId = barcode.ReadInfusionPumpId();
            if (infusionPumpId == default)
                return;

            var res = await HttpService.GetFromJsonAsync<InfusionPump>($"infusionpump/{infusionPumpId}");
            if (res != null)
            {
                InfusionPump = res;
                await this.InvokeAsync(() => this.StateHasChanged());
            }
        }

        if (AutoConfirm && ProcessValue == 100)
        {
            await BindPatientPump();
        }
    }


    private async Task BindPatientPump()
    {
        if (ProcessValue != 100)
        {
            await ToastService.Warning("无效操作", "请输入完整信息！");
            return;
        }

        PumpBind pumpBind = new PumpBind
        {
            PumpNetId = InfusionPump!.NetId,
            PatientId = PatientCard!.PatientId,
            InfusionPumpId = InfusionPump.InfusionPumpId
        };

        var res = await HttpService.PostAsJsonAsync<PumpBind>("infusionpump/bind", pumpBind);
        if (res)
        {
            await ToastService.Success("绑定成功", "绑定成功");
            Reset();
            await Task.Delay(1000);
            await this.InvokeAsync(() => this.StateHasChanged());

        }
        else
        {
            await ToastService.Warning("操作失败", "请先解除原有绑定");
        }
    }


    private void Reset()
    {
        PatientCard = null;
        InfusionPump = null;
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!DisposedValue)
        {
            if (disposing)
            {
                QrcodeScanService.ReceivedFunc -= ScanPatientOrPump;
            }

            DisposedValue = true;
        }
    }


    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}