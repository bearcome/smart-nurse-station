using SmartNurseStation.ViewModel.CallSystem;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class CallSystemController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly CallingService _callingService;

    public CallSystemController(CallingService callingService)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _callingService = callingService;
    }


    /// <summary>
    /// 呼叫系统上位机收到呼叫信息  用此接口通知服务端 然后mqtt发布   
    /// </summary>
    /// <param name="callerInfo"></param>
    /// <returns></returns>
    [HttpPost("calling")]
    [AllowAnonymous]
    public async Task<ResponseModel> GetACall([FromBody] CallerInfo callerInfo)
    {
        var callState = new CallState
        {
            CallerNO = callerInfo.CallerNumber,
            CallStatus = Common.EnumModel.CallStateEnum.Unresolved,
            UpdateTime = DateTime.Now
        };

        await _callingService.UpdateCallState(callState, callerInfo.DepartmentId, callerInfo.CallerNumber);
        return ResponseModel.Ok;
    }


    /// <summary>
    /// 呼叫系统接听分机来电   
    /// </summary>
    /// <param name="callerInfo"></param>
    /// <returns></returns>
    [HttpPost("answer")]
    [AllowAnonymous]
    public async Task<ResponseModel> AnswerACall([FromBody] CallerInfo callerInfo)
    {

        var callState = new CallState
        {
            CallerNO = callerInfo.CallerNumber,
            CallStatus = Common.EnumModel.CallStateEnum.Normal,
            UpdateTime = DateTime.Now
        };

        await _callingService.UpdateCallState(callState, callerInfo.DepartmentId, callerInfo.CallerNumber);
        return ResponseModel.Ok;
    }


}

