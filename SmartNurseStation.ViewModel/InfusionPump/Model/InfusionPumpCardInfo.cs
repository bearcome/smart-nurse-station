using System.ComponentModel;

namespace SmartNurseStation.ViewModel.InfusionPump.Model
{
    public class InfusionPumpCardInfo : INotifyPropertyChanged
    {

        private PatientCard.PatientCard _patientCard;
        public PatientCard.PatientCard PatientCard { get => _patientCard; set { _patientCard = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PatientCard))); } }

        private InfusionPumpStatus _infusionPumpStatus;
        public InfusionPumpStatus InfusionPumpStatus { get => _infusionPumpStatus; set { _infusionPumpStatus = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InfusionPumpStatus))); } }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
