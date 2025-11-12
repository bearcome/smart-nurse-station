using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.RoomModel;

namespace SmartNurseStation.IGrains
{
    public interface IRoomStateLessGrain : IStateLessGrain<Room>, IGrainWithIntegerKey
    {


        Task<List<SelectItem<Guid>>> GetRoomSelectItems();

        Task<PageList<RoomView>> GetRoomPageList(PageQuery<RoomQuery> pageQuery);
    }
}
