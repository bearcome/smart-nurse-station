using Microsoft.Extensions.Caching.Memory;
using Microsoft.Extensions.Options;
using MQTTnet;
using MQTTnet.Client;
using MQTTnet.Server;
using NLog;
using Orleans;
using OrleansExtension;
using SmartNurseStation.Client.Model;
using SmartNurseStation.Common;
using SmartNurseStation.Common.Extensions;
using SmartNurseStation.Constant;
using SmartNurseStation.DBModel;
using SmartNurseStation.IGrains;
using SmartNurseStation.IGrains.Base;
using SmartNurseStation.IGrains.InfusionPump;
using SmartNurseStation.IGrains.Message;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using SmartNurseStation.ViewModel.Mqtt;

namespace SmartNurseStation.Client.Services;

public class InfusionPumpService
{
    private readonly IOptions<ClientOptions> _clientOptions;
    private readonly IClusterClient _clusterClient;
    private readonly InfusionPumpSerialPort _serialPort;
    private readonly IOptions<PumpHubOptions> _pumpHubOptions;
    private readonly IMqttClient _mqttClient;
    private readonly IMemoryCache _memoryCache;
    private readonly JsonHelper _jsonHelper;
    private readonly MqttTopicOptions _mqttTopicOptions;
    private readonly InfusionPumpStickyBagService _infusionPumpStickyBagService;
    private readonly ILogger _logger;
    private bool _initializeSuccess = false;

    public InfusionPumpService(IClusterClient clusterClient, InfusionPumpSerialPort infusionPumpSerialPort,
        IMqttClient mqttClient, JsonHelper jsonHelper, MqttTopicOptions mqttTopicOptions,
        InfusionPumpStickyBagService infusionPumpStickyBagService, IOptions<ClientOptions> clientOptions,
        IOptions<PumpHubOptions> pumpHubOptions, IMemoryCache memoryCache)
    {

        _logger = LogManager.GetCurrentClassLogger();
        _infusionPumpStickyBagService = infusionPumpStickyBagService;
        _clusterClient = clusterClient;
        _jsonHelper = jsonHelper;
        _serialPort = infusionPumpSerialPort;
        _pumpHubOptions = pumpHubOptions;
        _mqttClient = mqttClient;
        _mqttTopicOptions = mqttTopicOptions;
        _clientOptions = clientOptions;
        _memoryCache = memoryCache;
    }

    public async Task StartAsync()
    {
        if (!_pumpHubOptions.Value.SwitchOn)
            return;

        await Task.CompletedTask;

        _serialPort.Connect();
        _serialPort.RegistDataReceived(DataReceived);
        _serialPort.Send(PumpCommandFactory.AskForAll());
        _logger.Trace("上位机启动，下发初始化指令");
        _ = StartStackyBagTask();
        ////粘包+ 拆包
        //var data1 = new byte[] { 0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0x9, 0xF0, 0xFF, 0x7C, 0x0, 0x13, 0x14, 0x0, 0x54, 0x0, 0x1C, 0x1, 0xF4, 0x1, 0x1C, 0x1, 0x0, 0x25, 0x0, 0x0, 0x55, 0x24, 0x32, 0x2F };
        //var data2 = new byte[] { 0x70, 0xF5 };
        ////粘包+ 拆包
        //var data3 = new byte[] { 0xFE };
        //var data4 = new byte[] { 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xAF, 0x50 };
        ////粘包
        //var data5 = new byte[] { 0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xAF, 0x50 };
        ////粘包+错包
        //var data6 = new byte[] { 0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x01, 0xAF, 0x50 };
        ////正常
        //var data7 = new byte[] { 0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5 };
        //var data8 = new byte[] { 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xAF, 0x50 };
        //await DataReceived(data1);
        //await DataReceived(data2);
        //await DataReceived(data3);
        //await DataReceived(data7);
        //await DataReceived(data4);
        //await DataReceived(data5);
        //await DataReceived(data6);
        //await DataReceived(data8);

        ////前一个包 头部几个字节丢失
        //await DataReceived(new byte[] { 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xAF, 0x50 });


        //var data1=new byte[]{0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE, 0xB, 0xF0, 0x0, 0x8, 0x0, 0x1, 0x24, 0xC6};
        //var data2=new byte[]{ 0xFE, 0xEE, 0x8, 0xCC, 0x11, 0xC5, 0xFE, 0xEE,0xC ,0xF0 };
        //var data3=new byte[]{0x10, 0x0, 0x0, 0x2, 0x0, 0xDD, 0x23 };
        //var data4=new byte[]{ 0xEE, 0x8, 0xCC};
        //var data5=new byte[]{ 0x11, 0xC5, 0xFE, 0xEE, 0x8, 0xF0, 0x0, 0x8, 0x0, 0x1, 0x23, 0xC2 };
        ////var data6=new byte[]{0xFE, 0xEE,0x7 ,0xF0 ,0x0  ,0x8 ,0x0 ,0x1 ,0x24,0xCA};
        ////var data7=new byte[]{0xFE, 0xEE,0x8 ,0xF0 ,0x0  ,0x8 ,0x0 ,0x1 ,0x24,0xC5};
        ////var data8=new byte[]{0xFE, 0xEE,0xA ,0xF0 ,0x10 ,0x0 ,0x0 ,0x2 ,0x0 ,0xD5, 0x2D };
        ////var data9=new byte[]{0xFE, 0xEE,0xB ,0xF0 ,0x0  ,0x8 ,0x0 ,0x1 ,0x23,0xC1};
        //await DataReceived(data1);
        //await DataReceived(data2);
        //await DataReceived(data3);
        //await DataReceived(data4);
        //await DataReceived(data5);
        ////await DataReceived(data6);
        ////await DataReceived(data8);
        ////await DataReceived(data9);
        //var data = new byte[] { 0xFE, 0xEE, 0x7, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xC, 0xF9, 0xFE, 0xEE, 0x8, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0xD, 0x23, 0xDD, 0xFE, 0xEE, 0x9, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xE, 0xF5, 0xFE, 0xEE, 0xA, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xE, 0xF6, 0xFE, 0xEE, 0xB, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xF, 0xF6, 0xFE, 0xEE, 0xC, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x10, 0xEE, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xF, 0xF0, 0xFE, 0xEE, 0xE, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0xE, 0x23, 0xD8, 0xFE, 0xEE, 0xF, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x12, 0xEF, 0xFE, 0xEE, 0xFF, 0xE1, 0x11, 0x1F };
        //await DataReceived(data);
        //var data = new byte[] { 0xFE ,0xEE, 0x6, 0xF0, 0x4, 0x44, 0x0, 0x4, 0x0, 0x24, 0x55, 0x70, 0xA3 };
        //await DataReceived(data);
        //var data = new byte[] { 0xFE, 0xEE, 0x4, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x9A, 0x6C, 0xFE, 0xEE, 0x6, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x95, 0x61, 0xFE, 0xEE, 0x8, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0xA7, 0x24, 0x70, 0xFE, 0xEE, 0xC, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xB8, 0x46, 0xFE, 0xEE, 0xD, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0xBD, 0x42, 0xFE, 0xEE, 0xE, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0xC6, 0x23, 0x10, 0xFE, 0xEE, 0xFF, 0xE1, 0x11, 0x1F};
        //await DataReceived(data);
        //await Task.Delay(10000);
        ////6号 报警
        //data = new byte[] { 0xFE,0xEE, 0x6, 0xF0, 0x0, 0x44, 0x0, 0x2, 0x55, 0x72, 0x87 };
        //await DataReceived(data);
        // *** +  初始化成功
        //var data = new byte[] { 0xFE, 0xEE, 0xE, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0x2E, 0x23, 0xF8, 0xFE, 0xEE, 0x2, 0xF0, 0x0, 0x8, 0x0, 0x1, 0x21, 0xCA, 0xFE, 0xEE, 0x4, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x2C, 0xDA, 0xFE, 0xEE, 0x5, 0xF0, 0x10, 0x0, 0x0, 0x2, 0x0, 0x27, 0xD0, 0xFE, 0xEE, 0x7, 0xF0, 0x10, 0x8, 0x0, 0x3, 0x0, 0x2C, 0x23, 0xF3, 0xFE, 0xEE, 0x8, 0xF0, 0x0, 0x8, 0x0, 0x1, 0x24, 0xC5, 0xFE, 0xEE, 0xFF, 0xE1, 0x11, 0x1F };
        //await DataReceived(data);
        //await DataReceived(data);
    }



    private async Task StartStackyBagTask()
    {
        while (await _infusionPumpStickyBagService.Reader.WaitToReadAsync())
        {
            try
            {
                var data = await _infusionPumpStickyBagService.Reader.ReadAsync();
                await HandleData(data);
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }

        }
    }


    /// <summary>
    /// 单项设置
    /// </summary>
    /// <param name="id"></param>
    /// <param name="flag"></param>
    /// <param name="infusionPumpStatus"></param>
    /// <returns></returns>
    public async Task PushConfig(byte id, byte flag, InfusionPumpStatus infusionPumpStatus)
    {
        var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(id, _clientOptions.Value.DepartmentId);
        await pumpGrain.MakeConfig(flag, infusionPumpStatus);

    }

    public async Task PushCommand(PumpCommand command)
    {
        var infusionPumpbGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(command.PumpId, _clientOptions.Value.DepartmentId);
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




    private void DataReceived(byte[] data)
    {
        try
        {
            _infusionPumpStickyBagService.Push(data);
        }
        catch (Exception e)
        {
            _logger.Error(e);
        }


    }


    private async Task HandleData(byte[] data)
    {
        if (HubHeartBeatFactory.IsMatch(data) && _initializeSuccess)
        {
            await HandleHeartBeat();
        }
        else if (HubReplyFactory.IsMatch(data))
        {
            await HandleReply(data);
        }
        else if (HubReport.IsMatch(data) && _initializeSuccess)
        {
            await HandleReport(data);
        }
        else
        {
            _logger.Warn($"未处理分支 {string.Join(" ", data.Select(o => o.ToString("X")))}");
        }
    }

    /// <summary>
    /// 响应心跳 
    /// </summary>
    /// <returns></returns>
    private async Task HandleHeartBeat()
    {
        _logger.Trace("收到心跳包");
        var infusionPumHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
        var hasData = await infusionPumHubGrain.HasData();
        if (hasData)
        {
            var data = ServerReply.ReplyHeartBeatReadyToPublish();
            _serialPort.Send(data);

            _logger.Trace("回复心跳包，将要发送指令");
        }

    }

    /// <summary>
    /// 响应回复
    /// </summary>
    private async Task HandleReply(byte[] data)
    {
        if (HubReplyFactory.Fail(data))
        {
            _logger.Error($"集线器失败反馈 {string.Join(" ", data.Select(o => o.ToString("X")))}");
        }
        else if (HubReplyFactory.InitializeSuccess(data))
        {
            _initializeSuccess = true;
            _logger.Trace("集线器反馈初始化成功");
        }
        else if (HubReplyFactory.PumpSuccess(data) && _initializeSuccess)
        {
            _logger.Trace("输液泵反馈 执行成功");
            var infusionPumpHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
            var infusionPumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(this.ReadId(data), _clientOptions.Value.DepartmentId);
            var success = await infusionPumpGrain.Confirm();

            var command = await infusionPumpHubGrain.Dequeue();
            // 通知集线器命令已发完 
            if (command == null)
            {
                _serialPort.Send(ServerReply.FinishReadyToReceive());
            }
            // 继续发送命令
            else
            {
                _serialPort.Send(command);
            }
            if (success)
                await StatusPublish(ReadId(data));
        }
        else if (HubReplyFactory.PumpFail(data) && _initializeSuccess)
        {
            _logger.Error("输液泵反馈 执行失败");
            var infusionPumpHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
            var infusionPumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(this.ReadId(data), _clientOptions.Value.DepartmentId);

            await infusionPumpGrain.ConfirmFail();
            var command = await infusionPumpHubGrain.Dequeue();
            // 通知集线器命令已发完 
            if (command == null)
            {
                _serialPort.Send(ServerReply.FinishReadyToReceive());
            }
            // 继续发送命令
            else
            {
                _serialPort.Send(command);
            }
            await StatusPublish(ReadId(data));
        }
        //上位机通知集线器 命令已发完  可以上报 集线器回复
        //上位机不要 回复该消息
        else if (HubReplyFactory.HubSuccessReady2Report(data))
        {
            _logger.Trace("集线器反馈 执行成功 准备上报");
        }
        else if (HubReplyFactory.HubSuccess(data) && _initializeSuccess)
        {
            _logger.Trace("集线器反馈 执行成功");

            var infusionPumHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
            var command = await infusionPumHubGrain.Dequeue();
            // 通知集线器命令已发完 
            if (command == null)
            {
                _serialPort.Send(ServerReply.FinishReadyToReceive());
            }
            // 继续发送命令
            else
            {
                _serialPort.Send(command);
            }
        }
        else
        {
            _logger.Trace("集线器反馈 未处理分支");
        }


    }

    /// <summary>
    /// 响应上报
    /// </summary>
    private async Task HandleReport(byte[] data)
    {

        _logger.Trace("收到集线器上报报告");
        HubReport _hubReport = new HubReport(data);

        var pumpId = ReadId(data);
        var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(pumpId, _clientOptions.Value.DepartmentId);
        var changed = await pumpGrain.Accept(_hubReport);


        //反馈
        var infusionPumHubGrain = _clusterClient.GetGrain<IInfusionPumpHubGrain>(0);
        var hasData = await infusionPumHubGrain.HasData();
        if (hasData)
        {
            _logger.Trace("回复集线器 成功接受报告,准备下发指令");
            var response = ServerReply.SuccessAndReadyToPublish(pumpId);
            _serialPort.Send(response);
        }
        else
        {

            _logger.Trace("回复集线器 成功接受报告，继续上报");
            var response = ServerReply.SuccessAndContinueReport(pumpId);
            _serialPort.Send(response);
        }
        if (changed)
            await StatusPublish(pumpId);
    }

    private async Task StatusPublish(byte pumpId)
    {
        var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(pumpId, _clientOptions.Value.DepartmentId);
        var currentStatus = await pumpGrain.GetStatus();
        var pump = await pumpGrain.GetState();

        var patientInfusionPumpRelGrain = _clusterClient.GetGrain<IPatientInfusionPumpRelGrain>(pump.InfusionPumpId);
        var patientPumpRel = await patientInfusionPumpRelGrain.GetState();

        var patientId = patientPumpRel?.PatientId;
        if (patientPumpRel == null)
        {
            var bedInfusionPumpDefGrain = _clusterClient.GetGrain<IBedInfusionPumpDefGrain>(pump.InfusionPumpId);
            var bedInfusionPump = await bedInfusionPumpDefGrain.GetState();
            if (bedInfusionPump == null)
                return;

            var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
            var patient = await patientStateLessGrain.GetPatientByBedId(bedInfusionPump.BedId);
            patientId = patient?.PatientId;

        }
        if (patientId == null)
            return;


        currentStatus.PatientId = patientId.Value;

        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(currentStatus.PatientId);
        var groupList = await patientGrain.GetRelatedGroupList();

        var msgList = new List<MqttApplicationMessage>();
        if (groupList != null && groupList.Any())
        {
            foreach (var group in groupList)
            {
                var msg = new MqttApplicationMessageBuilder()
                    .WithPayload(_jsonHelper.Serialize(currentStatus))
                    .WithAtMostOnceQoS()
                    .WithTopic(_mqttTopicOptions.GetInfusionPumpWebSubTopic(pump.DepartmentId, group, currentStatus.PatientId))
                    .Build();

                msgList.Add(msg);
            }
            await _mqttClient.PublishAsync(msgList);

        }

        await MessageNotify(currentStatus);


    }


    private async Task MessageNotify(InfusionPumpStatus infusionPumpStatus)
    {
        var messageGrain = _clusterClient.GetGrain<IMessageGrain>(0);

        switch (infusionPumpStatus.AlarmStatus)
        {
            case AlarmStatusEnum.None:
            case AlarmStatusEnum.Empty:
                return;

            //输液结束时 输液泵会持续发报警信息
            case AlarmStatusEnum.InfusionOver:
                {
                    var patientGrain = _clusterClient.GetGrain<IPatientGrain>(infusionPumpStatus.PatientId);
                    var patient = await patientGrain.GetState();
                    var bed = await patientGrain.GetBed();
                    string msgKey = $"{patient.BedId}{infusionPumpStatus.AlarmStatus}";

                    if (_memoryCache.TryGetValue<DateTime>(msgKey, out DateTime startTime))
                    {
                        if (DateTime.Now > startTime)
                        {
                            await messageGrain.PublishAsync(patient.BedId, $"{bed.BedNO} 床 {infusionPumpStatus.AlarmStatus.GetEnumDisplayName()}，请及时处置");

                            _memoryCache.Set<DateTime>(msgKey, DateTime.Now.Add(TimeSpan.FromMinutes(Constants.InfusionWarnIntervalMinutes)), TimeSpan.FromMinutes(Constants.InfusionWarnIntervalMinutes));
                        }
                    }
                    else
                    {
                        _memoryCache.Set<DateTime>(msgKey, DateTime.Now.Add(TimeSpan.FromMinutes(Constants.InfusionWarnIntervalMinutes)), TimeSpan.FromMinutes(Constants.InfusionWarnIntervalMinutes));
                        await messageGrain.PublishAsync(patient.BedId, $"{bed.BedNO} 床 {infusionPumpStatus.AlarmStatus.GetEnumDisplayName()}，请及时处置");
                    }
                }
                break;
            default:
                {
                    var patientGrain = _clusterClient.GetGrain<IPatientGrain>(infusionPumpStatus.PatientId);
                    var patient = await patientGrain.GetState();
                    var bed = await patientGrain.GetBed();
                    await messageGrain.PublishAsync(patient.BedId, $"{bed.BedNO} 床 {infusionPumpStatus.AlarmStatus.GetEnumDisplayName()}，请及时处置");

                }
                break;
        }

    }




    private byte ReadId(byte[] data)
    {
        return data[2];
    }
}