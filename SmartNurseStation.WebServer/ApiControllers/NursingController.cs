namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class NursingController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public NursingController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("items")]
    [AllowAnonymous]
    public async Task<ResponseModel<List<string>>> GetNursingItems()
    {
        var grain = _clusterClient.GetGrain<INursingItemGrain>(0);
        var items = await grain.GetStateList();
        var res = items?.Select(o => o.ItemText).ToList();
        return new ResponseModel<List<string>>(res);
    }
}
