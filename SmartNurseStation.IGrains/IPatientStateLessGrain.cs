using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Patient;

namespace SmartNurseStation.IGrains
{
    public interface IPatientStateLessGrain : IStateLessGrain<Patient>, IGrainWithIntegerKey
    {
        Task<List<Patient>?> GetPatientListAuth();
        Task<List<Patient>?> GetPatientUsingPumpAuth();
        Task<PageList<PatientInfo>> GetPantientInfoListAuth(PageQuery<PatientQuery> pageQuery);
        Task<int> GetPatientCountAuth();

        Task<Patient?> GetPatientByBedId(Guid bedId);
    }
}
