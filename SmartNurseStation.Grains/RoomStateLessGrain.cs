using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.RoomModel;

namespace SmartNurseStation.Grains
{
    public class RoomStateLessGrain : BaseStateLessGrain<Room>, IRoomStateLessGrain
    {


        public async Task<List<SelectItem<Guid>>> GetRoomSelectItems()
        {
            var roomList = await DBContext.Room.OrderBy(o => o.RoomNO).ToListAsync();
            var items = roomList.Select(o => new SelectItem<Guid> { Name = o.RoomNO, Value = o.RoomId }).ToList();
            return items;
        }

        public async Task<PageList<RoomView>> GetRoomPageList(PageQuery<RoomQuery> pageQuery)
        {
            var query = from room in DBContext.Room
                        join dept in DBContext.Department on room.DepartmentId equals dept.DepartmentId
                        select new RoomView
                        {
                            DepartmentId = room.DepartmentId,
                            DepartmentName = dept.DeptmentName,
                            RoomId = room.RoomId,
                            RoomNO = room.RoomNO
                        };

            if (!string.IsNullOrEmpty(pageQuery.SearchModel.RoomNO))
            {
                query = query.Where(o => o.RoomNO.Contains(pageQuery.SearchModel.RoomNO));
            }
            query = query.Where(o => o.DepartmentId == pageQuery.SearchModel.DepartmentId);

            return await query.ToPageListSearchAsync( pageQuery);
        }
    }
}
