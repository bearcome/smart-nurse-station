using System.ComponentModel;
using SmartNurseStation.ViewModel.CallSystem;

namespace SmartNurseStation.ViewModel.PatientCard
{
    /// <summary>
    /// 病人实时交互展示 信息卡
    /// </summary>
    public class PatientCardInfo : INotifyPropertyChanged
    {
        private PatientCard _patientCard;
        public PatientCard PatientCard { get => _patientCard; set { _patientCard = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(PatientCard))); } }


        //private InfusionCard _infusionCard;
        //public InfusionCard InfusionCard { get => _infusionCard; set { _infusionCard = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(InfusionCard))); } }


        private CallState _callState;
        public CallState CallState { get => _callState; set { _callState = value; PropertyChanged?.Invoke(this, new PropertyChangedEventArgs(nameof(CallState))); } }

        public event PropertyChangedEventHandler? PropertyChanged;
    }
}
