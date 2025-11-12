namespace SmartNurseStation.IGrains.Base;
public interface IBaseManyStateGrain<T>
{
    public Task<List<T>?> GetStateList();

    public Task AddStateList(List<T> list);
    public Task AddState(T onj);

    public Task RemoveStateList(List<T> removeStates);
}