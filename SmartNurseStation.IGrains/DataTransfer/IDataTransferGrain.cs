using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.DataTransfer
{
    public interface IDataTransferGrain : IGrainWithIntegerKey
    {
        Task<PageList<Patient>> QueryPatient(PageQuery pageQuery);

        //Task<Patient> FindPatient(string id);

        //Task ReadMedicalAdvice();

        //Task ReadNursingItem();

        //Task InsertTemperature();


    }
}
