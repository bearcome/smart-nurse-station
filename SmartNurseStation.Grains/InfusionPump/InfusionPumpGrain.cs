using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.Grains.InfusionPump;

public class InfusionPumpGrain : BaseStateGrainNotNull<DBModel.InfusionPump>, IInfusionPumpGrain
{
    private InfusionPumpStatus InfusionPumpState = new();
    /// <summary>
    /// 暂存 待合并的任务
    /// 暂存<DefaultDurationMs>毫秒 超时则认为命令失效/失败  清空<DefaultDurationMs>
    /// 未超时 <DefaultDurationMs>时间内 收到确认成功消息 则执行合并 清空  <DefaultDurationMs>
    /// 未超时 <DefaultDurationMs>时间内 收到确认失败消息 则清空  <DefaultDurationMs>
    /// </summary>
    private List<PumpConfigExecution> MergeTaskCache = new();

#warning 等待时长 需实测调整  有可能出现命令下发成功 但反馈超时
    public const int DefaultDurationMs = 2000;


    protected override async Task Init()
    {

        var netId = this.GetPrimaryKeyLong(out string extDeptKey);
        if (Guid.TryParse(extDeptKey, out Guid deptId))
        {
            State = await DBContext.InfusionPump.FirstOrDefaultAsync(o => o.NetId == netId && o.DepartmentId == deptId);
        }

        if (State == null)
            throw new Exception($"{nameof(InfusionPumpGrain)} PrimaryKey {netId}  ExtKey {extDeptKey} does not exist!");
        InfusionPumpState.PumpNetId = State.NetId;
    }

    public Task<InfusionPumpStatus> GetStatus()
    {
        return Task.FromResult(this.InfusionPumpState);
    }



    public async Task<bool> Accept(HubReport hubReport)
    {
        var previous = GetSurplusVal();
        var changed = hubReport.MergeStatus(this.InfusionPumpState);
        var current = GetSurplusVal();

        await IsCrossThreshold(previous, current);
        return changed;
    }

    /// <summary>
    /// 剩余量
    /// </summary>
    /// <returns></returns>
    private short GetSurplusVal()
    {
        return (short)(InfusionPumpState.Preset - InfusionPumpState.Cumulative);
    }
    private async Task IsCrossThreshold(short previousVal,short currentVal)
    {
        var thresholdGrain = GrainFactory.GetGrain<IInfusionPumpThresholdGrain>(0);
        var crossThreshold = await thresholdGrain.CrossThreshold(previousVal, currentVal);
        this.InfusionPumpState.IsCrossThreshold = crossThreshold;
        
    }
   
    public async Task MakeConfig(byte flag, InfusionPumpStatus infusionPumpStatus)
    {
        var order = PumpConfigFactory.MakeConfig((byte)this.GetPrimaryKeyLong(out  _ ), flag, infusionPumpStatus);
        if (order == null)
            return;

        PumpConfigExecution pumpConfigExecution = new PumpConfigExecution
        {
            CommandStatus = CommandStatusEnum.Generated,
            InfusionPumpStatusArg = infusionPumpStatus,
            UpdateAction = PumpConfigFactory.GetAction(flag)
        };
        MergeTaskCache.Add(pumpConfigExecution);

        var infusionPumpHubGrain = GrainFactory.GetGrain<IInfusionPumpHubGrain>(0);
        await infusionPumpHubGrain.Push(order);

        _ = Task.Factory.StartNew(async() => {await ClearCache();}).Unwrap();

    }

    private async Task ClearCache()
    {
        await Task.Delay(DefaultDurationMs);
        MergeTaskCache.Clear();
    }

    public async Task MakeCommand(PumpCommandEnum pumpCommand)
    {
        var order = PumpCommandFactory.MakeCommand((byte)this.GetPrimaryKeyLong(out _), pumpCommand);

        PumpConfigExecution? pumpConfigExecution = PumpCommandFactory.GenerateExecution(pumpCommand);
        if (pumpConfigExecution == null)
            return;

        MergeTaskCache.Add( pumpConfigExecution);

        var infusionPumpHubGrain = GrainFactory.GetGrain<IInfusionPumpHubGrain>(0);
        await infusionPumpHubGrain.Push(order);

        _ = Task.Factory.StartNew(async () => { await ClearCache(); }).Unwrap();

    }

    public async Task<bool> Confirm()
    {
        await Task.CompletedTask;
        var first = MergeTaskCache.FirstOrDefault();
        if (first != null)
        {
            first.UpdateAction(InfusionPumpState, first.InfusionPumpStatusArg);
            MergeTaskCache.Remove(first);
            return true;
        }

        return false;
    }
    public Task ConfirmFail()
    {
        var first = MergeTaskCache.FirstOrDefault();
        if (first != null)
        {
            MergeTaskCache.Remove(first);
        }
        return Task.CompletedTask;
    }
    public async Task UnBind()
    {
        var patientPumpStateLessGrain = GrainFactory.GetGrain<IPatientPumpRelStateLessGrain>(0);
        var rel = await patientPumpStateLessGrain.GetByPumpId(State.InfusionPumpId);
        if (rel == null)
            return;

        var relGrain = GrainFactory.GetGrain<IPatientInfusionPumpRelGrain>(State.InfusionPumpId);
        await relGrain.DeleteDeactivate();
    }
}
