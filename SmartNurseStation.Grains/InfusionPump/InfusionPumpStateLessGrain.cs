using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.Grains.InfusionPump;

public class InfusionPumpStateLessGrain : BaseStateLessGrain<DBModel.InfusionPump>, IInfusionPumpStateLessGrain
{

    public async Task<List<DBModel.InfusionPump>> GetFreePumpList(Guid deptId)
    {
        var pumpList = await EFHelper.GetListAsync<DBModel.InfusionPump>(o => o.DepartmentId == deptId);
        var usingList = await EFHelper.GetListAsync<PatientInfusionPumpRel>(null);

        return pumpList.Where(o => !usingList.Select(u => u.PumpNetId).Contains(o.NetId)).OrderBy(x=>x.NetId).ToList();

    }

    public async Task<byte> GetMaxPumpId() => await DBContext.InfusionPump.MaxAsync(o => o.NetId);

    public async Task<bool> ExistPumpId(byte netId) => await DBContext.InfusionPump.AnyAsync(o => o.NetId == netId);

    public async Task<List<PumpView>> GetListWithDefBed()
    {
        var query = from p in DBContext.InfusionPump
                    join pb in DBContext.BedInfusionPumpDef on p.NetId equals pb.PumpNetId
                    into aaa
                    from a in aaa.DefaultIfEmpty()
                    join bed in DBContext.Bed on a.BedId equals bed.BedId
                    into bbb
                    from b in bbb.DefaultIfEmpty()
                    select new PumpView
                    {
                        NetId = p.NetId,
                        BedNo = b==null?"":b.BedNO,
                        PumpName = p==null?"":p.PumpName,
                        DepartmentId = p.DepartmentId,
                        InfusionPumpId = p.InfusionPumpId
                    };
        return await query.OrderBy(x=>x.NetId).ToListAsync();
    }
}
