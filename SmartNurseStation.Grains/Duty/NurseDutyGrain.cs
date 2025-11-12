using SmartNurseStation.IGrains.Duty;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.Duty;

public class NurseDutyGrain:BaseGrain, INurseDutyGrain
{
    List<NurseDuty>? StateList;

    public override void Participate(IGrainLifecycle lifecycle)
    {
        base.Participate(lifecycle);
        _ = lifecycle.Subscribe(GetType().FullName, GrainLifecycleStage.SetupState, async ct => await Init());

    }
    protected virtual async Task Init()
    {
        StateList = await EFHelper.GetListAsync<NurseDuty>(x=>x.NurseId == this.GetPrimaryKey());
    }

    public async Task<List<SelectItem<Guid>>?>  GetDutyBedList()
    {
        if (StateList == null)
            return null;

        List<SelectItem<Guid>> selectItems = new List<SelectItem<Guid>>();
        foreach (var item in StateList)
        {
            var bedGrain = GrainFactory.GetGrain<IBedGrain>(item.BedId);
            var bed = await bedGrain.GetState();

            selectItems.Add(new SelectItem<Guid> { Name=bed.BedNO, Value = bed.BedId });
        }

        return selectItems;
    }

    public async Task UpdateList(List<NurseDuty>? list)
    {
        var batchGrain = GrainFactory.GetGrain<IBatchGrain<NurseDuty>>(0);
        if (StateList != null && StateList.Any())
        {
            await batchGrain.ExecuteDeleteStateList(StateList);
            StateList = null;
        }

        if (list != null && list.Any())
        {
            await batchGrain.ExecuteAddStateList(list);
            StateList = list;
        }
    }
}