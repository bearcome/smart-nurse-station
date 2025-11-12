using SmartNurseStation.IGrains.TagCard;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.WebServer.Services.CatEtag;
using SmartNurseStation.WebServer.Utils;

namespace SmartNurseStation.WebServer.Services;

public class PatientService
{
    private readonly IMqttServer _mqttServer;
    private readonly IClusterClient _clusterClient;
    private readonly JsonHelper _jsonHelper;
    private readonly ImageHelper _imageHelper;
    private readonly ETagService _etagService;
    private readonly MqttTopicOptions _mqttTopicOption;

    public PatientService(IMqttServer mqttServer, IClusterClient clusterClient, JsonHelper jsonHelper,
        ImageHelper imageHelper,ETagService eTagService, MqttTopicOptions mqttTopicOptions)
    {
        _imageHelper = imageHelper;
        _etagService = eTagService;
        _mqttServer = mqttServer;
        _clusterClient = clusterClient;
        _jsonHelper = jsonHelper;
        _mqttTopicOption = mqttTopicOptions;
    }
    public async Task PublishPatientCard(Guid patientId)
    {
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patientCard = await patientGrain.GetPatientCard();

        var topic = await patientGrain.GetPatientCardTopic();

        var msg = new MqttApplicationMessageBuilder()
            .WithAtMostOnceQoS()
            .WithPayload(_jsonHelper.Serialize(patientCard))
            .WithTopic(topic)
            .Build();

        await _mqttServer.PublishAsync(msg);

    }


    //public async Task<string> RefreshBedCard(HttpContext httpContext,Guid patientId, bool publish)
    //{
    //    var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
    //    var template = await patientGrain.GetTagTemplate();
    //    var templateArea = await patientGrain.GetTagTemplateAreas();
    //    var label = await patientGrain.GetLabel();
    //    var tagValues = await patientGrain.GetTagValue();

    //    var path = _imageHelper.DrawImage(template, templateArea, tagValues);

    //    if (publish)
    //    {
    //        string uri = $"{httpContext.Request.Scheme}://{httpContext.Request.Host.Value}{path}";
    //        LabelRefreshMsg refreshMsg = new LabelRefreshMsg
    //        {
    //            DeviceCode = label.LabelId,
    //            DeviceMac = label.LabelMac,
    //            DeviceType = 1,
    //            RefreshAction = 3,
    //            RefreshArea = 1,
    //            DeviceVersion = label.DeviceVersion,
    //            Success = false,
    //            Content = uri,
    //        };

    //        var batchGrain = _clusterClient.GetGrain<IBatchGrain<LabelRefreshMsg>>(0);
    //        var res = await batchGrain.ExecuteAddRetState(refreshMsg);
    //        LabelRefreshOrder order = new LabelRefreshOrder(res);

    //        var msg = new MqttApplicationMessageBuilder()
    //         .WithAtMostOnceQoS()
    //         .WithPayload(_jsonHelper.Serialize(order))
    //         .WithTopic(_mqttTopicOption.LabelSubTopic)
    //         .WithAtLeastOnceQoS()
    //         .Build();
    //        await _mqttServer.PublishAsync(msg);

            
    //    }

    //    return path;
    //}

    public async Task RefreshBedCardEtag(Guid patientId,string grainPrefix)
    {
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patient = await patientGrain.GetState();
        var bed = await patientGrain.GetBed();
        var bedSideTagRelGrain = _clusterClient.GetGrain<IEtagBindRelGrain>(bed.BedId, grainPrefix);
        if (await bedSideTagRelGrain.IsExist())
        {
            var bindRel = await bedSideTagRelGrain.GetState();
            var tempplateGrain = _clusterClient.GetGrain<ITemplateGrain>(bindRel.TemplateId);
            var template = await tempplateGrain.GetTagTemplate();
            var templateArea = await tempplateGrain.GetTagTemplateAreas();
            var tagValues = await bedSideTagRelGrain.GetTagValue(patient);

            var img = _imageHelper.DrawImage(template, templateArea, tagValues);

            var etagEntity = _etagService.BuildEtagEntity(img, bindRel.ETagId, bindRel.EStationId);
            await _etagService.PushAsync(etagEntity);
        }

    }

    public async Task RefreshRoomCard(Guid patientId)
    {
        await Task.CompletedTask;
    }
   


}