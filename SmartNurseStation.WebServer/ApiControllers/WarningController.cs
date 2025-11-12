using SmartNurseStation.ViewModel.CallSystem;
using SmartNurseStation.ViewModel.Warning;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class WarningController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;
    private readonly CallingService _callingService;
    public WarningController(IClusterClient clusterClient, CallingService callingService)
    {
        _clusterClient = clusterClient;
        _callingService = callingService;
        _logger = LogManager.GetCurrentClassLogger();
    }







    [HttpPost("calling/stop")]
    public async Task<ResponseModel> StopCallingWarning([FromBody] WarningInfo warning)
    {
        var userStatus = this.GetUserStatus();
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(warning.PatientId);
        var bed = await patientGrain.GetBed();

        var callState = new CallState
        {
            CallerNO = bed.CallNO,
            CallStatus = Common.EnumModel.CallStateEnum.Normal,
            UpdateTime = DateTime.Now
        };
        await _callingService.UpdateCallState(callState, userStatus!.DeptId, callState.CallerNO);
        return ResponseModel.Ok;
    }
}
