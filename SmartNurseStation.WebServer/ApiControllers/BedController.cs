namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class BedController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public BedController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    /// <summary>
    /// 空闲bed列表
    /// </summary>
    /// <returns></returns>
    [HttpGet("select/items/for/patient")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetBedItemsForPatient()
    {
        var userStatus = this.GetUserStatus();
        var bedStateLessGrain = _clusterClient.GetGrain<IBedStateLessGrain>(0);
        var items = await bedStateLessGrain.GetBedSelectItemsForPatient(userStatus!.DeptId);
        return new ResponseModel<List<SelectItem<Guid>>>(items);
    }



    [HttpGet("current/select/items")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetBedItemsWithAuthoryty()
    {
        var bedStateLessGrain = _clusterClient.GetGrain<IBedStateLessGrain>(0);
        var items = await bedStateLessGrain.GetBedSelectItemsCurrentDept();
        return new ResponseModel<List<SelectItem<Guid>>>(items);
    }


    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<BedView>>> GetBedPageList([FromQuery] PageQuery<BedQuery> pageQuery)
    {
        var userStatus = this.GetUserStatus();
        pageQuery.SearchModel.DepartmentId = userStatus!.DeptId;

        var bedStateLessGrain = _clusterClient.GetGrain<IBedStateLessGrain>(0);
        return new ResponseModel<PageList<BedView>>(await bedStateLessGrain.GetBedPageList(pageQuery));
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    [HttpGet("list")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetBedList()
    {
        var bedStateLessGrain = _clusterClient.GetGrain<IBedStateLessGrain>(0);
        return new ResponseModel<List<SelectItem<Guid>>>(await bedStateLessGrain.GetBedSelectItemsWithAuthority());
    }


    [HttpPost]
    public async Task<ResponseModel> AddBed([FromBody] BedEdit bedEdit)
    {
        var bed = new Bed
        {
            BedId = bedEdit.BedId,
            BedNO = bedEdit.BedNO,
            RoomId = bedEdit.RoomId
        };

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Bed>>(0);
        await batchGrain.ExecuteAddState(bed);

        return ResponseModel.Ok;
    }

    [HttpGet("{bedId}")]
    public async Task<ResponseModel<BedEdit>> GetBed(Guid bedId)
    {
        var bedGrain = _clusterClient.GetGrain<IBedGrain>(bedId);
        var bed = await bedGrain.GetState();
        return new ResponseModel<BedEdit>(new BedEdit { BedId = bed.BedId, RoomId = bed.RoomId, BedNO = bed.BedNO });
    }
    [HttpPut]
    public async Task<ResponseModel> UpdateBed([FromBody] BedEdit bedEdit)
    {
        var bed = new Bed
        {
            BedId = bedEdit.BedId,
            BedNO = bedEdit.BedNO,
            RoomId = bedEdit.RoomId
        };

        var bedStateLessGrain = _clusterClient.GetGrain<IBedGrain>(bed.BedId);
        await bedStateLessGrain.UpdateState(bed);

        return ResponseModel.Ok;
    }

    [HttpDelete("{bedId}")]
    public async Task<ResponseModel> DeleteBed(Guid bedId)
    {
        var bedGrain = _clusterClient.GetGrain<IBedGrain>(bedId);
        await bedGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }
}
