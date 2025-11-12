namespace SmartNurseStation.IGrains.InfusionPump;

public interface IBedInfusionPumpDefStateLessGrain : IStateLessGrain<BedInfusionPumpDef>
{
    Task<BedInfusionPumpDef?> GetBedPumpByBedId(Guid bedId);

    Task<BedInfusionPumpDef?> GetBedPumpByPumpId(Guid pumpId);
}