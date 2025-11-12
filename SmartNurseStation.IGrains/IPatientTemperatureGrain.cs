namespace SmartNurseStation.IGrains
{
    public interface IPatientTemperatureGrain : IGrainWithGuidKey
    {
        Task<double?> GetLastTemperature();


        Task SetState(PatientTemperature patientTemperature);

    }
}
