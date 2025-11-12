namespace SmartNurseStation.IGrains
{
    public interface ILastMedicalAdviceGrain : IGrainWithGuidKey
    {

        Task<MedicalAdvice?> GetLastState();
        Task SetLastState(MedicalAdvice state);
    }
}
