using Microsoft.Extensions.DependencyInjection;
using Orleans;
using SmartNurseStation.DBModel;
using SmartNurseStation.Grains.DataTransfer.Tools;
using SmartNurseStation.IGrains.DataTransfer;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.DataTransfer
{
    public class DataTransferGrain : Grain, IDataTransferGrain
    {
        public DataTransferGrain()
        {

        }


        public async Task<PageList<Patient>> QueryPatient(PageQuery pageQuery)
        {
            using ApiHelper apiHelper = ServiceProvider.GetService<ApiHelper>()!;
            return await apiHelper.QueryPatientPageList(pageQuery);
        }
    }
}
