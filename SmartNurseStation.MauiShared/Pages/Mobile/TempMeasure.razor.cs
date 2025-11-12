using Microsoft.AspNetCore.Authorization;
using MQTTnet.Server.Internal;
using SmartNurseStation.Common;
using SmartNurseStation.Constant;
using SmartNurseStation.ViewModel.BarCode;
using SmartNurseStation.ViewModel.PatientCard;
using SmartNurseStation.ViewModel.Temperature;
using SmartNurseStation.MauiShared.IServices;

namespace SmartNurseStation.MauiShared.Pages.Mobile
{
    public partial class TempMeasure :IDisposable
    {
        [Inject]
        [NotNull]
        private ITemperatureScanService? TemperatureScanService { get; set; }
        [Inject]
        [NotNull]
        private IQrcodeScanService? QrcodeScanService { get; set; }

        
        private PatientCard? PatientCard { get; set; }

        private double? temperature { get; set; }


        private bool AutoSubmit;
        private bool _disposedValue;

        private bool DisableSubmitBtn => AutoSubmit || ProcessValue != 100;
        private int ProcessValue
        {
            get
            {
                return (PatientCard == null && temperature == null) ?
                0 : (PatientCard != null && temperature != null) ? 100 : 50;
            }
            set { }
        }

        protected override void OnInitialized()
        {
            TemperatureScanService.ReceivedFunc -= OnTemperatureScan;
            QrcodeScanService.ReceivedFunc -= OnQrcodeScan;
            TemperatureScanService.ReceivedFunc += OnTemperatureScan;
            QrcodeScanService.ReceivedFunc += OnQrcodeScan;
        }

        private async Task OnTemperatureScan(string content)
        {
            if (double.TryParse(content, out double value))
            {
                temperature = value;
                await this.InvokeAsync(()=>this.StateHasChanged());
            }
            if (AutoSubmit && ProcessValue == 100)
            {
                await SubmitTemperature();
            }
        }

        private async Task OnQrcodeScan(string content)
        {
            var barcode = new BarCodeModel(content);
            if (!barcode.IsPatientBarCode())
                return;

            var patientId = barcode.ReadPatientId();
            var res = await HttpService.GetFromJsonAsync<PatientCard>($"patient/card/{patientId}");
            if (res != null)
            {
                PatientCard = res;
                await this.InvokeAsync(() => this.StateHasChanged());
            }

            if (AutoSubmit && ProcessValue == 100)
            {
                await SubmitTemperature();
            }
        }

        private async Task SubmitTemperature()
        {
            if (ProcessValue != 100)
            {
                await ToastService.Warning("无效操作", "请输入完整信息！");
                return;
            }

            var res = await HttpService.PostAsJsonAsync($"temperature",
                new TempModel
                {
                    PatientId = PatientCard!.PatientId,
                    Temperature = temperature!.Value
                });

            if (res)
            {
                await ToastSuccess();
                Reset();
                await Task.Delay(1000);
                await this.InvokeAsync(() => this.StateHasChanged());

            }
            else
            {
                await ToastFail();
            }
        }

        private void Reset()
        {
            PatientCard = null;
            temperature = null;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    TemperatureScanService.ReceivedFunc -= OnTemperatureScan;
                    QrcodeScanService.ReceivedFunc -= OnQrcodeScan;
                }

                // TODO: 释放未托管的资源(未托管的对象)并重写终结器
                // TODO: 将大型字段设置为 null
                _disposedValue = true;
            }
        }

        // // TODO: 仅当“Dispose(bool disposing)”拥有用于释放未托管资源的代码时才替代终结器
        // ~TempMeasure()
        // {
        //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        //     Dispose(disposing: false);
        // }

        public void Dispose()
        {
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
