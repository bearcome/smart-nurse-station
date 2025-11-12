namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class InfusionPumpThresholdController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public InfusionPumpThresholdController(IClusterClient clusterClient)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _clusterClient = clusterClient;
    }



    [HttpGet("list")]
    public async Task<ResponseModel<List<InfusionPumpThreshold>>> GetInfusionData()
    {
        var infusionPumpThresholdGrain = _clusterClient.GetGrain<IInfusionPumpThresholdGrain>(0);
        var list = await infusionPumpThresholdGrain.GetStateList();
        return new ResponseModel<List<InfusionPumpThreshold>>(list);
    }

    [HttpPost]
    public async Task<ResponseModel> Add([FromBody] InfusionPumpThreshold pumpThreshold)
    {
        var infusionPumpThresholdGrain = _clusterClient.GetGrain<IInfusionPumpThresholdGrain>(0);
        await infusionPumpThresholdGrain.AddState(pumpThreshold);
        return ResponseModel.Ok;
    }

    [HttpPut]
    public async Task<ResponseModel> Update([FromBody] InfusionPumpThreshold pumpThreshold)
    {
        var infusionPumpThresholdGrain = _clusterClient.GetGrain<IInfusionPumpThresholdGrain>(0);
        await infusionPumpThresholdGrain.Update(pumpThreshold);
        return ResponseModel.Ok;

    }

    [HttpDelete("{pumpThresholdId}")]
    public async Task<ResponseModel> Delete(Guid pumpThresholdId)
    {
        var infusionPumpThresholdGrain = _clusterClient.GetGrain<IInfusionPumpThresholdGrain>(0);
        await infusionPumpThresholdGrain.RemoveState(pumpThresholdId);
        return ResponseModel.Ok;

    }
}