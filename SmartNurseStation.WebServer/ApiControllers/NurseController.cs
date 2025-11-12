namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class NurseController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public NurseController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }



    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<Nurse>>> GetPageList([FromQuery] PageQuery pageQuery)
    {
        var nurseStateLessGrain = _clusterClient.GetGrain<INurseStateLessGrain>(0);
        return new ResponseModel<PageList<Nurse>>(await nurseStateLessGrain.GetPageListAuth(pageQuery));
    }

    [HttpGet("list")]
    public async Task<ResponseModel<List<Nurse>>> GetList()
    {
        var nurseStateLessGrain = _clusterClient.GetGrain<INurseStateLessGrain>(0);
        return new ResponseModel<List<Nurse>>(await nurseStateLessGrain.GetListAuth());
    }


    [HttpPost]
    public async Task<ResponseModel> Add([FromBody] Nurse nurse)
    {
        nurse.DepartmentId = this.GetUserStatus()!.DeptId;
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Nurse>>(0);
        await batchGrain.ExecuteAddState(nurse);

        return ResponseModel.Ok;
    }



    [HttpPut]
    public async Task<ResponseModel> UpdateBed([FromBody] Nurse nurse)
    {
       
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Nurse>>(0);
        await batchGrain.ExecuteUpdateState(nurse);

        return ResponseModel.Ok;
    }

    [HttpDelete("{nurseId}")]
    public async Task<ResponseModel> DeleteStation(Guid nurseId)
    {
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Nurse>>(0);
        await batchGrain.ExecuteDeleteState(new Nurse { NurseId=nurseId });
        return ResponseModel.Ok;
    }
}
