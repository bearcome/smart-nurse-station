namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class DietController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public DietController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    [HttpGet("items")]
    [AllowAnonymous]
    public async Task<ResponseModel<List<string>>> GetDietItems()
    {
        var grain = _clusterClient.GetGrain<IDietItemGrain>(0);
        var items = await grain.GetStateList();
        var res = items?.Select(o => o.ItemText).ToList();
        return new ResponseModel<List<string>>(res);
    }
}

