using SmartNurseStation.IGrains.Duty;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Duty;

namespace SmartNurseStation.Grains.Duty;

public class NurseDutyStateLessGrain : BaseStateLessGrain<NurseDuty>, INurseDutyStateLessGrain
{

    public async Task<List<DutyView>> GetDutyListAuth()
    {

        var deptId = this.UserStatus!.DeptId;
        //Grain缓存
        //var list = await DBContext.Nurse.Where(x=>x.DepartmentId == deptId)
        //            .Select(x=>new DutyView
        //            {
        //                NurseId = x.NurseId,
        //                NurseName = x.NurseName,
        //            }).ToListAsync() ;
        //foreach (var nurse in list)
        //{
        //    var nurseDutyGrin = GrainFactory.GetGrain<INurseDutyGrain>(nurse.NurseId);
        //    nurse.BedList = await nurseDutyGrin.GetDutyBedList();
        //}
        //return list;

        //子查询
        var query = from nurse in DBContext.Nurse
                    where nurse.DepartmentId == deptId
                    select new DutyView
                    {
                        NurseId = nurse.NurseId,
                        NurseName = nurse.NurseName,
                        BedList = (from bed in DBContext.Bed
                                   join nd in DBContext.NurseDuty on bed.BedId equals nd.BedId
                                   where nd.NurseId == nurse.NurseId
                                   select new SelectItem<Guid>
                                   {
                                       Name = bed.BedNO,
                                       Value = bed.BedId
                                   }).ToList()

                    };
        return await query.ToListAsync();
    }
}