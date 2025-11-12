using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using SmartNurseStation.ViewModel.PatientCard;
using SmartNurseStation.ViewModel.Tag;

namespace SmartNurseStation.IGrains
{
    public interface IPatientGrain : IBaseGrain<Patient>, IGrainWithGuidKey
    {

        Task<Bed> GetBed();
        Task<bool> IsUsingPump();
        Task UnBindPump();
        Task<PatientCardInfo> GetPatientInflusionCard();
        Task<InfusionPumpCardInfo> GetPatientInflusionPumpCard();

        Task<InfusionPumpStatus> GetInfusionPumpStatus();
        Task<PatientCard> GetPatientCard();

        Task<List<Guid>?> GetRelatedGroupList();

        Task<string> GetPatientCardTopic();
        Task Leave();
    }
}
