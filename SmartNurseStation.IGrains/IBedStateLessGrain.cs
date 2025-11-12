using SmartNurseStation.ViewModel.BedModel;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains
{
    public interface IBedStateLessGrain : IStateLessGrain<Bed>
    {
        Task<List<SelectItem<Guid>>> GetBedSelectItemsForPatient(Guid deptId);
        Task<List<SelectItem<Guid>>> GetBedSelectItemsWithAuthority();
        Task<List<SelectItem<Guid>>> GetBedSelectItemsCurrentDept();
        Task<bool> ExistRoomBed(Guid roomId);
        Task<PageList<BedView>> GetBedPageList(PageQuery<BedQuery> pageQuery);

        Task<Bed?> GetBedByCallNo(int callNo);
    }
}
