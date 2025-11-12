namespace SmartNurseStation.Grains.Base;
public abstract class BaseFullGrain<T> : BaseGrain where T : class
{

    protected List<T>? StateList;


    public override void Participate(IGrainLifecycle lifecycle)
    {
        base.Participate(lifecycle);
        _ = lifecycle.Subscribe(GetType().FullName, GrainLifecycleStage.SetupState, async ct => await Init());

    }
    protected virtual async Task Init()
    {
        StateList = await EFHelper.GetListAsync<T>(null);
    }

    public Task<List<T>?> GetStateList()
    {
        return Task.FromResult(StateList);
    }

    public async Task AddState(T obj)
    {
        await EFHelper.InsertAsync(obj);
        if (StateList != null)
            StateList.Add(obj);
        else
            StateList = new List<T>() { obj };
    }
    public async Task AddStateList(List<T> list)
    {
        await EFHelper.InsertListAsync(list);
        if (StateList != null)
            StateList.AddRange(list);
        else
            StateList = new List<T>(list);
    }
    public async Task AddStateList(T state)
    {
        await EFHelper.InsertAsync(state);
        if (StateList != null)
            StateList.Add(state);
        else
            StateList = new List<T>() { state };
    }

    public async Task RemoveStateList(List<T> removeStates)
    {
        await EFHelper.DeleteListAsync<T>(removeStates);
        await Init();
    }
    public async Task RemoveState(T removeState)
    {
        await EFHelper.DeleteAsync<T>(removeState);
        await Init();
    }

}
