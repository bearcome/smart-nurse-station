using SmartNurseStation.ViewModel.Dept;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class DepartmentController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public DepartmentController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }




    [HttpGet("tree")]
    public async Task<ResponseModel<List<DepartmentNode>>> GetAllDept()
    {
        var deptStateLessGrain = _clusterClient.GetGrain<IDepartmentStateLessGrain>(0);
        var node = await deptStateLessGrain.GetAllTree(null);

        return new ResponseModel<List<DepartmentNode>>(new List<DepartmentNode> { node });
    }


    [HttpPost]
    [Authorize(Roles = nameof(Role.SysAdmin))]
    public async Task<ResponseModel> AddDept([FromBody] DepartmentEdit departmentEdit)
    {
        var department = new Department
        {
            DepartmentId = departmentEdit.DepartmentId,
            DeptmentName = departmentEdit.DepartmentName,
            ParentId = departmentEdit.ParentId
        };

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Department>>(0);
        await batchGrain.ExecuteAddState(department);

        return ResponseModel.Ok;
    }

    [HttpGet("{departmentId}")]
    public async Task<ResponseModel<DepartmentEdit>> GetDept(Guid departmentId)
    {
        var deptGrain = _clusterClient.GetGrain<IDepartmentGrain>(departmentId);
        var dept = await deptGrain.GetState();
        return new ResponseModel<DepartmentEdit>(new DepartmentEdit { DepartmentId = dept.DepartmentId, ParentId = dept.ParentId, DepartmentName = dept.DeptmentName });
    }

    [HttpGet("children")]
    public async Task<ResponseModel<List<DepartmentView>>> GetChildrenDept()
    {
        var userStatus = this.GetUserStatus();

        var deptStateLessGrain = _clusterClient.GetGrain<IDepartmentStateLessGrain>(0);
        var deptList = await deptStateLessGrain.GetAllList(userStatus!.DeptId);

        return new ResponseModel<List<DepartmentView>>(deptList);
    }


    [HttpPut]
    public async Task<ResponseModel> UpdateDept([FromBody] DepartmentEdit department)
    {
        var dept = new Department
        {
            DepartmentId = department.DepartmentId,
            DeptmentName = department.DepartmentName,
            ParentId = department.ParentId
        };

        var deptStateLessGrain = _clusterClient.GetGrain<IDepartmentGrain>(dept.DepartmentId);
        await deptStateLessGrain.UpdateState(dept);

        return ResponseModel.Ok;
    }


    /// <summary>
    /// 部门关联的内容很多 不能随意删
    /// </summary>
    /// <param name="departmentId"></param>
    /// <returns></returns>
    [HttpDelete("{departmentId}")]
    public async Task<ResponseModel> DeleteDept(Guid departmentId)
    {

#if DEBUG
        var deptGrain = _clusterClient.GetGrain<IDepartmentGrain>(departmentId);
        await deptGrain.DeleteDeactivate();

        return ResponseModel.Ok;
#else
            await Task.CompletedTask;
            return new ResponseModel {
                StateCode = ResponseStateCode.AuthorLimited,
                Message = "科室关联数据较多，正式环境不允许删除"
            };
#endif
    }
}

