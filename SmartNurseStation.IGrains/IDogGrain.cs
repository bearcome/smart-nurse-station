namespace SmartNurseStation.IGrains
{
    public interface IDogGrain : IGrainWithGuidKey //,ILifecycleParticipant
    {
        Task Wang();
    }
}
