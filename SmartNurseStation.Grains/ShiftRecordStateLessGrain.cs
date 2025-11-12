using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.ShiftRecord;

namespace SmartNurseStation.Grains;

public class ShiftRecordStateLessGrain : BaseStateLessGrain<NursingShiftRecord>, IShiftRecordStateLessGrain
{
    public Task<List<NursingShiftRecord>> GetLatestList(int count)
    {
        
        return DBContext.NursingShiftRecord.Where(o => o.DepartmentId == this.UserStatus!.DeptId).OrderByDescending(o => o.UpdateTime).Take(count).ToListAsync();
    }

    public async Task<PageList<NursingShiftRecord>> GetPageList(PageQuery<ShirtRecordQuery> pageQuery)
    {
        var query = from record in DBContext.NursingShiftRecord
                    where record.DepartmentId == this.UserStatus!.DeptId
                    select record;

        if (pageQuery.SearchModel.StartTime.HasValue)
        {
            query = query.Where(x => x.UpdateTime >= pageQuery.SearchModel.StartTime.Value);
        }

        if (pageQuery.SearchModel.EndTime.HasValue)
        {
            query = query.Where(x => x.UpdateTime <= pageQuery.SearchModel.EndTime.Value);
        }

        return await query.ToPageListSearchAsync(pageQuery);
    }
}