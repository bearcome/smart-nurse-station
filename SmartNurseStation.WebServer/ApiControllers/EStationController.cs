using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.IGrains.TagCard;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class EStationController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public EStationController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }



    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<EStation>>> GetPageList([FromQuery] PageQuery pageQuery)
    {
        var estationStateLessGrain = _clusterClient.GetGrain<IEStationStateLessGrain>(0);
        return new ResponseModel<PageList<EStation>>(await estationStateLessGrain.GetPageListAsync(pageQuery));
    }

    [HttpGet("list")]
    public async Task<ResponseModel<List<EStation>>> GetList()
    {
        var estationStateLessGrain = _clusterClient.GetGrain<IEStationStateLessGrain>(0);
        return new ResponseModel<List<EStation>>(await estationStateLessGrain.GetListAsync());
    }


    [HttpPost]
    public async Task<ResponseModel> AddStation([FromBody] EStation station)
    {
        
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<EStation>>(0);
        await batchGrain.ExecuteAddState(station);

        return ResponseModel.Ok;
    }

    [HttpGet("{stationId}")]
    public async Task<ResponseModel<BedEdit>> Get(Guid bedId)
    {
        var bedGrain = _clusterClient.GetGrain<IBedGrain>(bedId);
        var bed = await bedGrain.GetState();
        return new ResponseModel<BedEdit>(new BedEdit { BedId = bed.BedId, RoomId = bed.RoomId, BedNO = bed.BedNO });
    }

    [HttpPut]
    public async Task<ResponseModel> UpdateBed([FromBody] EStation station)
    {
       
        var stationGrain = _clusterClient.GetGrain<IEStationGrain>(station.EStationId);
        await stationGrain.UpdateState(station);

        return ResponseModel.Ok;
    }

    [HttpDelete("{stationId}")]
    public async Task<ResponseModel> DeleteStation(string stationId)
    {
        var bedGrain = _clusterClient.GetGrain<IEStationGrain>(stationId);
        await bedGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }
}
