namespace SmartNurseStation.Grains.InfusionPump;

public class PatientPumpRelStateLessGrain : BaseStateLessGrain<PatientInfusionPumpRel>, IPatientPumpRelStateLessGrain
{
    public async Task<PatientInfusionPumpRel?> GetByPumpId(Guid infusionPumpId) => await EFHelper.GetAsync<PatientInfusionPumpRel>(o => o.InfusionPumpId == infusionPumpId);
    public async Task<PatientInfusionPumpRel?> GetByPatientId(Guid patientId) => await EFHelper.GetAsync<PatientInfusionPumpRel>(o => o.PatientId == patientId);
}
