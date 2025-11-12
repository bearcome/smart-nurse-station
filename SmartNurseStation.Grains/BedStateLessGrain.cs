using SmartNurseStation.ViewModel.BedModel;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains
{
    public class BedStateLessGrain : BaseStateLessGrain<Bed>, IBedStateLessGrain
    {
#warning 权限封装

        public async Task<List<SelectItem<Guid>>> GetBedSelectItemsForPatient(Guid deptId)
        {

            var usingBedList = await DBContext.Patient.Where(o => o.PatientState == Common.EnumModel.PatientStateEnum.InHospital && o.DepartmentId == deptId).Select(o => o.BedId).ToListAsync();
            var allBed = await DBContext.Bed.OrderBy(x=>x.BedNO).ToListAsync();

            var items = allBed.Select(o => new SelectItem<Guid> { Name = o.BedNO, Value = o.BedId, Disabled = usingBedList.Contains(o.BedId) }).ToList();
            return items;
        }



        public async Task<List<SelectItem<Guid>>> GetBedSelectItemsWithAuthority()
        {
            var deptStateLessGrain = GrainFactory.GetGrain<IDepartmentStateLessGrain>(0);
            var deptList = await deptStateLessGrain.GetAuthorityDeptList();
            var query = from bed in DBContext.Bed
                        join room in DBContext.Room on bed.RoomId equals room.RoomId
                        where deptList.Select(x=>x.DepartmentId).Contains(room.DepartmentId)
                        select new SelectItem<Guid>
                        {
                            Name = bed.BedNO,
                            Value = bed.BedId,
                        }
                        ;
            return await query.OrderBy(x=>x.Name).ToListAsync();
        }
        public async Task<List<SelectItem<Guid>>> GetBedSelectItemsCurrentDept()
        {
            var currentDeptId = UserStatus!.DeptId;
            var query = from bed in DBContext.Bed
                        join room in DBContext.Room on bed.RoomId equals room.RoomId
                        where room.DepartmentId == currentDeptId
                        select new SelectItem<Guid>
                        {
                            Name = bed.BedNO,
                            Value = bed.BedId,
                        };
            return await query.OrderBy(x=>x.Name).ToListAsync();
        }

        public async Task<bool> ExistRoomBed(Guid roomId)
        {
            return await DBContext.Bed.AnyAsync(o => o.RoomId == roomId);
        }

        public async Task<PageList<BedView>> GetBedPageList(PageQuery<BedQuery> pageQuery)
        {
            var query = from bed in DBContext.Bed
                        join room in DBContext.Room on bed.RoomId equals room.RoomId
                        select new BedView
                        {
                            BedId = bed.BedId,
                            BedNO = bed.BedNO,
                            DepartmentId = room.DepartmentId,
                            RoomNO = room.RoomNO
                        };

            if (!string.IsNullOrEmpty(pageQuery.SearchModel.BedNO))
            {
                query = query.Where(o => o.BedNO.Contains(pageQuery.SearchModel.BedNO));
            }
            query = query.Where(o => o.DepartmentId == pageQuery.SearchModel.DepartmentId);

            return await query.ToPageListSearchAsync( pageQuery);
        }

        public async Task<Bed?> GetBedByCallNo(int callNo)
        {
            var bed = await EFHelper.GetAsync<Bed>(o => o.CallNO == callNo);
            return bed;
        }


    }
}
