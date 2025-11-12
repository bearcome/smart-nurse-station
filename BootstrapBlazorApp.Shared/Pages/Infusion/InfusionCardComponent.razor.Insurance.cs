using SmartNurseStation.ViewModel.PatientCard;

namespace BootstrapBlazorApp.Shared.Pages.Infusion
{
    public partial class InfusionCardComponent
    {
        private string InsuranceClass => this.PatientCardInfo.PatientCard.MedicalInsurance == SmartNurseStation.Common.EnumModel.MedicalInsuranceEnum.RuralCooperation ? "insurance-nh" :
            PatientCardInfo.PatientCard.MedicalInsurance == SmartNurseStation.Common.EnumModel.MedicalInsuranceEnum.Employee ? "insurance-yb" : "insurance-zf";
    }
}
