using SmartNurseStation.IGrains.Duty;
using SmartNurseStation.ViewModel.Duty;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class DutyController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public DutyController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    [HttpGet("list")]
    public async Task<ResponseModel<List<DutyView>>> GetDutyList()
    {
        var userStatus = this.GetUserStatus();

        var nurseDutyStateLessGrain = _clusterClient.GetGrain<INurseDutyStateLessGrain>(0);
        var list = await nurseDutyStateLessGrain.GetDutyListAuth();

        return new ResponseModel<List<DutyView>>(list);
    }

    [HttpPost("{nurseId}")]
    public async Task<ResponseModel> PostNurseDuty(Guid nurseId,[FromBody] List<NurseDuty>? list)
    {
        var nurseDutyGrain = _clusterClient.GetGrain<INurseDutyGrain>(nurseId);
        await nurseDutyGrain.UpdateList(list);
        return ResponseModel.Ok;
    }

}

