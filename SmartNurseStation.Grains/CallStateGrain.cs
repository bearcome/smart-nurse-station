using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.ViewModel.CallSystem;

namespace SmartNurseStation.Grains
{
    public class CallGrain : BaseGrain, ICallGrain
    {
        private CallState _callState = new CallState { CallStatus = CallStateEnum.Normal, UpdateTime = DateTime.Now };



        public Task Update(CallStateEnum callStateEnum)
        {
            _callState.CallStatus = callStateEnum;
            _callState.UpdateTime = DateTime.Now;
            return Task.CompletedTask;

        }

        public Task<CallState> GetState() => Task.FromResult(_callState);
    }
}
