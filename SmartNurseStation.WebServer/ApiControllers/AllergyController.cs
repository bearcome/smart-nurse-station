namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class AllergyController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public AllergyController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    [AllowAnonymous]
    [HttpGet("items")]
    public async Task<ResponseModel<List<string>>> GetAllergyItems()
    {
        var grain = _clusterClient.GetGrain<IAllergyItemGrain>(0);
        var items = await grain.GetStateList();
        var res = items?.Select(o => o.ItemText).ToList();
        return new ResponseModel<List<string>>(res);
    }


}
