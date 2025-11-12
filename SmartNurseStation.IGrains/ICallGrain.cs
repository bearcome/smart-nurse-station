using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.ViewModel.CallSystem;

namespace SmartNurseStation.IGrains
{
    public interface ICallGrain : IGrainWithIntegerKey
    {
        Task<CallState> GetState();

        /// <summary>
        /// 更新状态
        /// </summary>
        /// <returns></returns>
        Task Update(CallStateEnum callStateEnum);



    }
}
