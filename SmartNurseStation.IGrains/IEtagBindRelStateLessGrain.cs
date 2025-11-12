using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.BedModel;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.ETagBind;

namespace SmartNurseStation.IGrains
{
    public interface IEtagBindRelStateLessGrain : IStateLessGrain<EtagBindRel>
    {
        Task<PageList<EtagBindView>> GetPageListAuth(PageQuery pageQuery);
    }
}
