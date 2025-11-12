namespace SmartNurseStation.IGrains.Base
{
    public interface IBatchGrain<T> : IGrainWithIntegerKey where T : class
    {
        #region 定时器延时执行
        Task PushNewState(T newState);
        Task PushNewStateList(IEnumerable<T> newStates);
        Task PushUpdateState(T updateState);
        Task PushUpdateStateList(IEnumerable<T> updateStates);
        Task PushDeleteState(T deleteState);
        Task PushDeleteStateList(IEnumerable<T> deleteStates);
        #endregion

        #region 立即执行  不暂存
        Task<T> ExecuteAddRetState(T newState);
        Task ExecuteAddState(T newState);
        Task ExecuteAddStateList(IEnumerable<T> newStates);
        Task ExecuteUpdateState(T updateState);
        Task ExecuteUpdateStateList(IEnumerable<T> updateStates);
        Task ExecuteDeleteState(T deleteState);
        Task ExecuteDeleteStateList(IEnumerable<T> deleteStates);
        #endregion

    }
}
