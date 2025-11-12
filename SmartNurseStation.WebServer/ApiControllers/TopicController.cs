using SmartNurseStation.ViewModel.Mqtt;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class TopicController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly MqttTopicOptions _mqttTopicOptions;
    public TopicController(MqttTopicOptions mqttTopicOptions)
    {
        _mqttTopicOptions = mqttTopicOptions;
        _logger = LogManager.GetCurrentClassLogger();
    }


    /// <summary>
    /// 获取自己需要订阅的主题
    /// </summary>
    ///// <returns></returns>
    [HttpGet]
    public Task<ResponseModel<Topics>> GetInfusionTopic()
    {
        var userStatus = this.GetUserStatus();

        var topics = new Topics
        {
            CallTopic = _mqttTopicOptions.GetPhonePubFilter(userStatus!.DeptId),
            PatientTopic = _mqttTopicOptions.GetPatientPubFilter(userStatus!.DeptId),
            InfusionPumpTopic = _mqttTopicOptions.GetInfusionPumpWebSubFilter(userStatus!.DeptId,userStatus.GroupId)
        };

        return Task.FromResult(new ResponseModel<Topics>(topics));

    }

}

