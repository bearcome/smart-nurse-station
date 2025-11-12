using SmartNurseStation.ViewModel.PatientCard;

namespace BootstrapBlazorApp.Shared.Pages.Infusion
{
    public partial class InfusionCardComponent : BaseComponent
    {
        [Parameter]
        public PatientCardInfo PatientCardInfo { get; set; }


        protected override void OnInitialized()
        {
            base.OnInitialized();
            PatientCardInfo.PropertyChanged += StateChanged;
        }
        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
        }

        private void StateChanged(object? sender, PropertyChangedEventArgs e)
        {
            this.InvokeAsync(() => this.StateHasChanged());
        }



        


    }
}
