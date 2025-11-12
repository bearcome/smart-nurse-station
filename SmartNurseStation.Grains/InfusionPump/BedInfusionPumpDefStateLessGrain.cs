namespace SmartNurseStation.Grains.InfusionPump;


public class BedInfusionPumpDefStateLessGrain : BaseStateLessGrain<BedInfusionPumpDef>, IBedInfusionPumpDefStateLessGrain
{

    public async Task<BedInfusionPumpDef?> GetBedPumpByBedId(Guid bedId)
    {
        return await DBContext.BedInfusionPumpDef.FirstOrDefaultAsync(x => x.BedId == bedId);
    }

    public async Task<BedInfusionPumpDef?> GetBedPumpByPumpId(Guid pumpId)
    {
        return await DBContext.BedInfusionPumpDef.FirstOrDefaultAsync(x => x.InfusionPumpId == pumpId);
    }
}
