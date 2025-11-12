namespace SmartNurseStation.IGrains.Base;

public interface IBaseFullGrain<T> : IGrainWithIntegerKey
{
    Task<List<T>?> GetStateList();
    Task AddState(T obj);
    
    Task AddStateList(List<T> list);
    Task RemoveStateList(List<T> removeStates);
    Task RemoveState(T removeState);
}