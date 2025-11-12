namespace SmartNurseStation.IGrains.Base
{
    public interface IBaseGrain<T>
    {
        Task<bool> IsExist();
        Task<T> GetState();
        //调用前 自己验证 原state 与 新 state 是同一个（Id）
        Task UpdateState(T state);
        Task DeleteDeactivate();
    }
}
