using SmartNurseStation.Constant;
using SmartNurseStation.IGrains.Group;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.Base;

public abstract class BaseGrain : Grain
{
    protected readonly ILogger _logger;
    public BaseGrain()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }
    protected EFHelper EFHelper => ServiceProvider.GetService<EFHelper>()!;
    protected SmartNStationContext DBContext => ServiceProvider.GetService<SmartNStationContext>()!;

    protected UserStatus? UserStatus => RequestContext.Get(Constants.OrleansUserContextKey) as UserStatus;

//#warning 放在此处合理？
//    protected async Task<List<Department>> GetAuthorityDeptList()
//    {
//        if (RequestContext.Get(Constants.OrleansUserContextKey) is UserStatus userStatus && userStatus != null)
//        {
//            var deptStateLessGrain = GrainFactory.GetGrain<IDepartmentStateLessGrain>(0);
//            var list = await deptStateLessGrain.GetCurrentTree(userStatus.DeptId);
//            return list;
//        }
//        return new List<Department>();
//    }



}

