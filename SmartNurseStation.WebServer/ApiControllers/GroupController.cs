using SmartNurseStation.IGrains.Group;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class GroupController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public GroupController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("list")]
    public async Task<ResponseModel<List<Group>>> GetList()
    {
        var groupStateLessGrain = _clusterClient.GetGrain<IGroupStateLessGrain>(0);
        var list = await groupStateLessGrain.GetListAuth();
        return new ResponseModel<List<Group>>(list);
    }

    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<Group>>> GetPageList([FromQuery] PageQuery pageQuery)
    {
        var groupStateLessGrain = _clusterClient.GetGrain<IGroupStateLessGrain>(0);
        var pageList =  await groupStateLessGrain.GetPageListAuth(pageQuery);
        return new ResponseModel<PageList<Group>>(pageList);
    }

    [HttpGet("{groupId}/bedlist")]
    public async Task<ResponseModel<List<GroupBed>>> GetGroupBedByGroup(Guid groupId)
    {
        var groupBedStateLessGrain = _clusterClient.GetGrain<IGroupBedStateLessGrain>(0);
        var list = await groupBedStateLessGrain.GetGroupBedByGroup(groupId);
        return new ResponseModel<List<GroupBed>>(list);
    }

    [HttpPost("{groupId}/bedlist")]
    public async Task<ResponseModel> SaveGroupBedList(Guid groupId,[FromBody] List<Guid> bedList)
    {
        var groupGrain = _clusterClient.GetGrain<IGroupGrain>(groupId);
        await groupGrain.ClearGroupBed();


        if (bedList == null || !bedList.Any())
            return ResponseModel.Ok;

        var list = new List<GroupBed>();
        foreach (var item in bedList)
        {
            list.Add(new GroupBed { GroupBedId = Guid.NewGuid(), BedId = item, GroupId = groupId });
        }
        var groupBedGrain = _clusterClient.GetGrain<IGroupBedGrain>(0);
        await groupBedGrain.AddStateList(list);
        return ResponseModel.Ok;
    }



    [HttpPost]
    public async Task<ResponseModel> Add([FromBody] Group group)
    {
        var userStatus = this.GetUserStatus();
        group.DepartmentId = userStatus!.DeptId;

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Group>>(0);
        await batchGrain.ExecuteAddState(group);

        return ResponseModel.Ok;
    }

   
    [HttpPut]
    public async Task<ResponseModel> Update([FromBody] Group Group)
    {
       
        var bedStateLessGrain = _clusterClient.GetGrain<IGroupGrain>(Group.GroupId);
        await bedStateLessGrain.UpdateState(Group);

        return ResponseModel.Ok;
    }

    [HttpDelete("{groupId}")]
    public async Task<ResponseModel> DeleteBed(Guid groupId)
    {
        var bedGrain = _clusterClient.GetGrain<IGroupGrain>(groupId);
        await bedGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }
}
