namespace SmartNurseStation.IGrains.InfusionPump
{
    public interface IPatientPumpRelStateLessGrain : IStateLessGrain<PatientInfusionPumpRel>
    {

        Task<PatientInfusionPumpRel?> GetByPumpId(Guid infusionPumpId);
        Task<PatientInfusionPumpRel?> GetByPatientId(Guid patientId);
    }
}
