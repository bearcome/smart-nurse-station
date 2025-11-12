namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class WatchController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public WatchController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    


    [HttpGet("list")]
    public async Task<ResponseModel<List<CatWatch>>> GetWatchList()
    {
        var watchFullGrain = _clusterClient.GetGrain<IWatchFullGrain>(0);
        var list = await watchFullGrain.GetListWithAuthority();

        return new ResponseModel<List<CatWatch>>(list);
    }


    [HttpPost]
    public async Task<ResponseModel> AddWatch([FromBody] CatWatch watch)
    {

        var watchFullGrain = _clusterClient.GetGrain<IWatchFullGrain>(0);
        await watchFullGrain.AddState(watch);

        return ResponseModel.Ok;
    }
    [HttpPut]
    public async Task<ResponseModel> UpdateWatch([FromBody] CatWatch watch)
    {

        var batchGrain = _clusterClient.GetGrain<IWatchFullGrain>(0);
        await batchGrain.Update(watch);

        return ResponseModel.Ok;
    }



    [HttpDelete("{watchId}")]
    public async Task<ResponseModel> DeleteWatch(string watchId)
    {
        var watchGrain = _clusterClient.GetGrain<IWatchFullGrain>(0);
        await watchGrain.RemoveState(new CatWatch { CatWatchId = watchId });
        return ResponseModel.Ok;
    }

    
}

