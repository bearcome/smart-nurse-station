using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.PatientCard
{
    public class InfusionCard
    {

        public Guid PatientId { get; set; }
        public double Weight { get; set; }
        public int RemainingMin { get; set; }
        public double Voltage { get; set; }
        public InfusionStateEnum InfusionState { get; set; }
        public MessageLevel MessageLevel { get; set; }
    }
}
