namespace SmartNurseStation.Grains.Base;

/// <summary>
/// State 不能空 初始化如果是空则报错
/// </summary>
/// <typeparam name="T"></typeparam>
public abstract class BaseStateGrainNotNull<T> : BaseGrain where T : class
{
    [NotNull]
    protected T? State;

    public override void Participate(IGrainLifecycle lifecycle)
    {
        base.Participate(lifecycle);
        _ = lifecycle.Subscribe(GetType().FullName, GrainLifecycleStage.SetupState, async ct => await Init());

    }
    protected virtual async Task Init()
    {
        if (this is IGrainWithGuidKey)
        {
            State = await EFHelper.FindAsync<T>(this.GetPrimaryKey());
        }
        else if (this is IGrainWithStringKey)
        {
            State = await EFHelper.FindAsync<T>(this.GetPrimaryKeyString());
        }
        else if (this is IGrainWithIntegerKey)
        {
            State = await EFHelper.FindAsync<T>(this.GetPrimaryKeyLong());
        }
        if (State == null)
            throw new NotImplementedException($"{this.GetType()} 初始化失败  PrimaryKey:{this.GetPrimaryKey()}\t {this.GetPrimaryKeyString()}\t{this.GetPrimaryKeyLong()}");

    }

    public async Task<bool> IsExist()
    {
        return await Task.FromResult(State != null);
    }

    public Task<T> GetState()
    {
        return Task.FromResult(State!);
    }

    public async Task UpdateState(T newState)
    {
        if (newState == null)
            throw new NullReferenceException($" {this.GetType()} {nameof(UpdateState)} {typeof(T)} should not be null! ");


        var batchGrain = GrainFactory.GetGrain<IBatchGrain<T>>(0);
        if (State == null)
        {
            State = newState;
            await batchGrain.ExecuteAddState(State);
        }
        else
        {
            State = newState;
            await batchGrain.ExecuteUpdateState(State);
        }

    }

    public virtual async Task DeleteDeactivate()
    {
        if (State != null)
        {
            var batchGrain = GrainFactory.GetGrain<IBatchGrain<T>>(0);
            await batchGrain.ExecuteDeleteState(State!);
            State = default;
        }
        this.DeactivateOnIdle();
    }


}
