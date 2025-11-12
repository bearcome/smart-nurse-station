using SmartNurseStation.ViewModel.ShiftRecord;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class ShiftRecordController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public ShiftRecordController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<NursingShiftRecord>>> GetPageList([FromQuery]PageQuery<ShirtRecordQuery> pageQuery)
    {
        if (pageQuery.SearchModel.EndTime.HasValue)
        {
            pageQuery.SearchModel.EndTime = pageQuery.SearchModel.EndTime.Value.AddDays(1);
        }
        var shiftRecordStateLessGrain = _clusterClient.GetGrain<IShiftRecordStateLessGrain>(0);
        return new ResponseModel<PageList<NursingShiftRecord>>(await shiftRecordStateLessGrain.GetPageList(pageQuery));
    }

    [HttpGet("latest/{count}/list")]
    public async Task<ResponseModel<List<NursingShiftRecord>>> GetPageList(int count)
    {

        var shiftRecordStateLessGrain = _clusterClient.GetGrain<IShiftRecordStateLessGrain>(0);
        return new ResponseModel<List<NursingShiftRecord>>(await shiftRecordStateLessGrain.GetLatestList(count));
    }


    [HttpPost]
    public async Task<ResponseModel> AddShiftRecord([FromBody] NursingShiftRecord shiftRecord)
    {
        var userStatus = this.GetUserStatus();
        shiftRecord.DepartmentId = userStatus!.DeptId;
        shiftRecord.UserId = userStatus.UserId;

        
         var batchGrain = _clusterClient.GetGrain<IBatchGrain<NursingShiftRecord>>(0);
        await batchGrain.ExecuteAddState(shiftRecord);

        return ResponseModel.Ok;
    }

    [HttpGet("{shiftRecordId}")]
    public async Task<ResponseModel<NursingShiftRecord>> GetBed(Guid shiftRecordId)
    {
        var shiftRecordStateLessGrain = _clusterClient.GetGrain<IShiftRecordStateLessGrain>(0);
        var shiftRecord = await shiftRecordStateLessGrain.FindAsync(shiftRecordId);
        return new ResponseModel<NursingShiftRecord>(shiftRecord);
    }

    [HttpPut]
    public async Task<ResponseModel> UpdateShiftRecord([FromBody] NursingShiftRecord shiftRecord)
    {
        var userStatus = this.GetUserStatus();

        shiftRecord.DepartmentId = userStatus!.DeptId;
        shiftRecord.UserId = userStatus.UserId;

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<NursingShiftRecord>>(0);
        await batchGrain.ExecuteUpdateState(shiftRecord);

        return ResponseModel.Ok;
    }

    [HttpDelete("{shiftRecordId}")]
    public async Task<ResponseModel> DeleteShiftRecord(Guid shiftRecordId)
    {
        var shiftRecordStateLessGrain = _clusterClient.GetGrain<IShiftRecordStateLessGrain>(0);
        var record = await shiftRecordStateLessGrain.FindAsync(shiftRecordId);

        if (record != null)
        {
            var batchGrain = _clusterClient.GetGrain<IBatchGrain<NursingShiftRecord>>(0);
            await batchGrain.ExecuteDeleteState(record);
        }

        return ResponseModel.Ok;
    }
}
