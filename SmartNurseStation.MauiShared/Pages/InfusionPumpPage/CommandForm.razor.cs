using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.MauiShared.Pages.InfusionPumpPage
{
    public partial class CommandForm:IDisposable
    {
        private bool _disposedValue;

        [Parameter]
        public byte PumpNetId { get; set; }

        [Parameter]
        [NotNull]
        public InfusionPumpCardInfo? InfusionPumpCardInfo { get; set; }
        [Inject]
        [NotNull]
        public JsonHelper? JsonHelper { get; set; }


        private HeatingEnum? HeatingSelectVal = HeatingEnum.NoHeating;
        private short HeatingVal = 0;

        protected override void OnInitialized()
        {
            base.OnInitialized();
            if (InfusionPumpCardInfo.InfusionPumpStatus.Heating <= (byte)HeatingEnum.Heating3)
            {
                HeatingSelectVal = (HeatingEnum)InfusionPumpCardInfo.InfusionPumpStatus.Heating;
            }
            else
            {
                HeatingVal = InfusionPumpCardInfo.InfusionPumpStatus.Heating;
            }

            InfusionPumpCardInfo.PropertyChanged -= StatusUpdateHandler;
            InfusionPumpCardInfo.PropertyChanged += StatusUpdateHandler;
        }

        private void StatusUpdateHandler(object? sender, PropertyChangedEventArgs e)
        {
            this.InvokeAsync(() => this.StateHasChanged());
        }


        private async Task SendCommand(PumpCommandEnum val)
        {
            var command = new PumpCommand
            {
                PumpId = PumpNetId,
                Command = val
            };
            
            await base.PostAsJsonAsync<PumpCommand>("infusionpump/command", command);
        }

        private async Task ResetCumulative()
        {
            var pumpStatus = new InfusionPumpStatus
            {
                Cumulative = 0x00,
            };
            await base.PostAsJsonAsync<InfusionPumpStatus>($"infusionpump/config/{PumpNetId}/{0x04}", pumpStatus);
        }

        private async Task SendConfig(byte flag)
        {
            var jsonStr = JsonHelper.Serialize<InfusionPumpStatus>(InfusionPumpCardInfo.InfusionPumpStatus);
            await base.PostAsJsonAsync<InfusionPumpStatus>($"infusionpump/config/{PumpNetId}/{flag}", InfusionPumpCardInfo.InfusionPumpStatus);
        }



        private Task HeatingSelectChanged(SelectedItem selectedItem)
        {
            if (HeatingSelectVal != null)
            {
                InfusionPumpCardInfo.InfusionPumpStatus.Heating = (short)HeatingSelectVal;
            }
            HeatingVal = default;
            return Task.CompletedTask;
        }
        private Task HeatingNumberChanged(short val)
        {
            InfusionPumpCardInfo.InfusionPumpStatus.Heating = val;
            HeatingSelectVal = default;
            return Task.CompletedTask;
        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    InfusionPumpCardInfo.PropertyChanged -= StatusUpdateHandler;
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
