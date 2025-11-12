namespace BootstrapBlazorApp.Shared.Pages.Infusion
{
    public partial class InfusionCardComponent
    {

        private string CareLevelClass => $"carelevel{(byte)(this.PatientCardInfo.PatientCard.CareLevel)}";

    }
}
