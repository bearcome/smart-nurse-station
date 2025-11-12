using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using OrleansExtension;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.IGrains;

namespace SmartNurseStation.WebServer.Services;

public class InfusionPumpService
{
    private readonly IClusterClient _clusterClient;
    private readonly JsonHelper _jsonHelper;
    private readonly MqttTopicOptions _mqttTopicOptions;
    private readonly IMqttServer _mqttServer;
    private readonly ILogger _logger;

    public InfusionPumpService(IClusterClient clusterClient, JsonHelper jsonHelper, MqttTopicOptions mqttTopicOptions, IMqttServer mqttServer)
    {

        _logger = LogManager.GetCurrentClassLogger();
        _clusterClient = clusterClient;
        _mqttTopicOptions = mqttTopicOptions;
        _mqttServer = mqttServer;
        _jsonHelper = jsonHelper;
    }


    /// <summary>
    /// 单项设置
    /// </summary>
    /// <param name="id"></param>
    /// <param name="deptId"></param>
    /// <param name="flag"></param>
    /// <param name="infusionPumpStatus"></param>
    /// <returns></returns>
    public async Task PushConfig(byte id, Guid deptId, byte flag, InfusionPumpStatus infusionPumpStatus)
    {
        var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(id, deptId);
        await pumpGrain.MakeConfig(flag, infusionPumpStatus);

    }

    public async Task PushCommand(Guid deptId, PumpCommand command)
    {
        var infusionPumpbGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(command.PumpId, deptId);
        await infusionPumpbGrain.MakeCommand(command.Command);

    }

    public async Task SetPumpCount()
    {
        var infusionPumpStateLessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var infusionPumpHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
        var count = await infusionPumpStateLessGrain.GetMaxPumpId();
        var config = PumpConfigFactory.MakeConfigPumpCount(count);
        await infusionPumpHubGrain.Push(config);
    }


    public async Task BindPump(Guid deptId, PumpBind pumpBind)
    {

        var oldPatientId = await GetPatientByPumpId(pumpBind.InfusionPumpId);
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(pumpBind.PatientId);
        await patientGrain.UnBindPump();


        var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(pumpBind.PumpNetId, deptId);
        var pump = await pumpGrain.GetState();
        await pumpGrain.UnBind();

        var patientInfusionPumpGrain = _clusterClient.GetGrain<IPatientInfusionPumpRelGrain>(pump.InfusionPumpId);
        await patientInfusionPumpGrain.UpdateState(new PatientInfusionPumpRel { PatientId = pumpBind.PatientId, InfusionPumpId = pump.InfusionPumpId, PumpNetId = pumpBind.PumpNetId });

        if (oldPatientId != null)
        {
            await PublishByPatientId(oldPatientId.Value);
        }
        await PublishByPatientId(pumpBind.PatientId);
    }

    /// <summary>
    /// 该泵关联的病人Id
    /// </summary>
    /// <param name="pumpId"></param>
    /// <returns></returns>
    public async Task<Guid?> GetPatientByPumpId(Guid pumpId)
    {
        var patientInfusionPumpRelGrain = _clusterClient.GetGrain<IPatientInfusionPumpRelGrain>(pumpId);
        var rel = await patientInfusionPumpRelGrain.GetState();
        if (rel != null)
            return rel.PatientId;


        var bedInfusionGrain = _clusterClient.GetGrain<IBedInfusionPumpDefGrain>(pumpId);
        var rel2 = await bedInfusionGrain.GetState();
        if (rel2 != null)
        {
            var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
            var patient = await patientStateLessGrain.GetPatientByBedId(rel2.BedId);
            if (patient != null)
                return patient.PatientId;
        }
        return null;

    }

    public async Task PublishByPatientId(Guid patientId)
    {

        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patient = await patientGrain.GetState();
        var infusionPumpStatus = await patientGrain.GetInfusionPumpStatus();

        var groupList = await patientGrain.GetRelatedGroupList();

        var msgList = new List<MqttApplicationMessage>();
        if (groupList != null && groupList.Any())
        {
            foreach (var group in groupList)
            {
                var msg = new MqttApplicationMessageBuilder()
                    .WithPayload(_jsonHelper.Serialize(infusionPumpStatus))
                    .WithAtMostOnceQoS()
                    .WithTopic(_mqttTopicOptions.GetInfusionPumpWebSubTopic(patient.DepartmentId, group, patientId))
                    .Build();

                msgList.Add(msg);
            }
            await _mqttServer.PublishAsync(msgList);

        }

    }


}
