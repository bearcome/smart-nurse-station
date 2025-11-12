using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.CallSystem
{
    public class CallState
    {
        public int CallerNO { get; set; }
        public CallStateEnum CallStatus { get; set; }
        public DateTime UpdateTime { get; set; }
    }
}
