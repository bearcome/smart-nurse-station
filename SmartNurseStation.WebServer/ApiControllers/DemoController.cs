using System.Drawing;
using eTag.SDK.Core.Entity;
using SmartNurseStation.Grains.TagCard;
using SmartNurseStation.IGrains.Message;
using SmartNurseStation.WebServer.Services.CatEtag;
using SmartNurseStation.WebServer.Utils;

namespace SmartNurseStation.WebServer.ApiControllers;

#if DEBUG
[ApiController]
[Route("api/[controller]")]
[AllowAnonymous]
public class DemoController : ControllerBase
{
    private readonly IMqttServer _mqttServer;
    private readonly ILogger _logger;
    private readonly JsonHelper _jsonHelper;
    private readonly IClusterClient _clusterClient;
    private readonly ETagService _etagService;
    private readonly ImageHelper _imageHelper;
    private readonly PatientService _patientService;

    public DemoController(IMqttServer mqttServer, JsonHelper jsonHelper, IClusterClient clusterClient, ETagService etagService, ImageHelper imageHelper, PatientService patientService)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _mqttServer = mqttServer;
        _jsonHelper = jsonHelper;
        _clusterClient = clusterClient;
        _etagService = etagService;
        _imageHelper = imageHelper;
        _patientService = patientService;
    }

    

    [HttpGet("send/img/to/tag")]
    public async Task TagTest()
    {

        var obj = new TagOrder
        {
            queueId = new Random().Next(999999),
            deviceType = 1,
            deviceCode = "CH10039R",
            deviceMac = "00124B0021D5F820",
            deviceVersion = "4.0.7",
            refreshAction = 3,
            refreshArea = 1,
            content = new TagOrder.contentModel[] { new TagOrder.contentModel { dataRef = "http://192.168.2.215:5005/tagimg/full.png" } }
        };
        var msg = new MqttApplicationMessageBuilder()
           .WithAtMostOnceQoS()
           .WithPayload(_jsonHelper.Serialize(obj))
           .WithTopic("test/refresh/queue")
           .WithAtLeastOnceQoS()
           .Build();
        await _mqttServer.PublishAsync(msg);
    }



    /// <summary>
    /// 多嘴猫测试
    /// </summary>
    /// <param name="watchTest"></param>
    /// <returns></returns>
    [HttpPost("send/img/to/watch")]
    public async Task WatchTest([FromBody]WatchTest watchTest)
    {
        var messageGrain = _clusterClient.GetGrain<IMessageGrain>(0);
        await messageGrain.PublishAsync(watchTest.BedId, watchTest.Content);
    }



    [HttpGet("send/img/to/newtag")]
    public async Task NewTagTest()
    {
        var etag =  new TagEntity
        {
            TagID = "291020A4",                       
            //TagType = ESLType.ESL750RM2,
            Token = new Random().Next(60000),         
            G = true,                                 
            Before = false,                           
            Times = 3,                                
            DataList = new List<DataEntity>           
                {
                    new ImageEntity                   
                    {
                        ID = 0,
                        Top = 1,                      
                        Left = 1,                     
                        Data = new Bitmap("D:\\FileContent\\tagimg\\aa.png"),        
                    }

                }
        };
        await _etagService.PushAsync(new ETagEntity(etag,"01"));
    }

    [HttpGet("build/img/{patientId}")]
    public async Task BuildImg(Guid patientId)
    {
       await  _patientService.RefreshBedCardEtag(patientId,typeof(BedSideEtagBindRelGrain).FullName!);
    }
}
public class WatchTest {
    public Guid BedId { get; set; }
    public string Content { get; set; }
}
public class TagOrder
{
    public int queueId { get; set; }
    public int deviceType { get; set; }
    public string deviceCode { get; set; }
    public string deviceMac { get; set; }
    public string deviceVersion { get; set; }
    public int refreshAction { get; set; }
    public int refreshArea { get; set; }
    public contentModel[] content { get; set; }
    public class contentModel
    {
        public string dataRef { get; set; }
    }
}
#endif