namespace SmartNurseStation.Grains.InfusionPump;
public class InfusionPumpThresholdGrain:BaseFullGrain<InfusionPumpThreshold>, IInfusionPumpThresholdGrain
{
    public async Task<bool> CrossThreshold(double previous, double current)
    {
        return await Task.FromResult(this.StateList !=null && this.StateList.Any(x => x.WeightThreshold >= current && x.WeightThreshold < previous));
    }

    public async Task<bool> Update(InfusionPumpThreshold pumpThreshold)
    {
        var oldState = this.StateList?.FirstOrDefault(o=>o.InfusionThresholdId == pumpThreshold.InfusionThresholdId);

        if (oldState == null)
            throw new Exception($"InfusionPumpThreshold does not Exist! {pumpThreshold.InfusionThresholdId}");

        var batchGrain = GrainFactory.GetGrain<IBatchGrain<InfusionPumpThreshold>>(0);
        await batchGrain.ExecuteUpdateState(pumpThreshold);
        oldState.WeightThreshold = pumpThreshold.WeightThreshold;
        return true;
    }

    public async Task<bool> RemoveState(Guid pumpThresholdId)
    {
        var oldState = this.StateList?.FirstOrDefault(o => o.InfusionThresholdId == pumpThresholdId);

        if (oldState == null)
            return true;

        var batchGrain = GrainFactory.GetGrain<IBatchGrain<InfusionPumpThreshold>>(0);
        await batchGrain.ExecuteDeleteState(oldState);
        StateList!.Remove(oldState);

        return true;

    }
}