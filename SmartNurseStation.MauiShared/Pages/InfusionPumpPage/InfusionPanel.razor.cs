
using Microsoft.Extensions.Caching.Memory;
using SmartNurseStation.Constant;
using SmartNurseStation.MauiShared.IServices;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.MauiShared.Pages.InfusionPumpPage;

public partial class InfusionPanel : BaseComponent, IDisposable
{

    [Inject]
    [NotNull]
    private IMemoryCache? MemoryCache { get; set; }
   
    [Inject]
    [NotNull]
    private PatientMqttClient? PatientMqttClient { get; set; }
    [Inject]
    [NotNull]
    private InfusionPumpMqttClient? InfusionPumpMqttClient { get; set; }

    [Inject]
    [NotNull]
    private JsonHelper? JsonHelper { get; set; }
    [Inject]
    [NotNull]
    public IVibrationService? VibrationService { get; set; }

    private List<InfusionPumpCardInfo>? InfusionCardList;
    private bool _disposedValue;

    protected override async Task OnInitializedAsync()
    {
        var topics = await initTopics();
        await InitPatientCard();

        await InitInfusionMqttClientAsync(topics.InfusionPumpTopic);
        await InitPatientMqttClientAsync(topics.PatientTopic);
        await base.OnInitializedAsync();

    }


    private async Task<Topics> initTopics()
    {
        var topics = await HttpService.GetFromJsonAsync<Topics>("topic");
        if (string.IsNullOrEmpty(topics?.InfusionPumpTopic) || string.IsNullOrEmpty(topics.PatientTopic))
        {
            await ToastFail();
        }
        return topics!;
    }

    private async Task InitPatientCard()
    {
        var patientRes = await HttpService.GetFromJsonAsync<List<InfusionPumpCardInfo>>("patient/pump/card");
        if (patientRes == null || !patientRes.Any())
            return;
        InfusionCardList = patientRes;

    }
    private async Task InitInfusionMqttClientAsync(string topic)
    {
        await InfusionPumpMqttClient.StartAsync();
        InfusionPumpMqttClient.UseApplicationMessageReceivedHandler(async e =>
        {
            var str = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            var model = JsonHelper.Deserialize<InfusionPumpStatus>(str);
            if (model == null)
                return;

            var pinfo = InfusionCardList?.FirstOrDefault(o => o.PatientCard.PatientId == model.PatientId);
            if (pinfo == null)
            {
                await InitPatientCard();
                await this.InvokeAsync(() => this.StateHasChanged());
                return;
            }
            pinfo.InfusionPumpStatus = model;

            //语音播报 异常情况  相同内容不重复播报 间隔5分钟 
            if (model.AlarmStatus.IsAlarm())
            {
                var content =  $"{pinfo.PatientCard.BedNO}床{model.AlarmStatus.ToDisplayName()},请及时处理";

                if (MemoryCache.TryGetValue<DateTime>(content, out DateTime startTime))
                {
                    if (DateTime.Now > startTime)
                    {
                        await this.InvokeAsync(async () => {
                            await VibrationService.Vibrate();
                            await AutoAlarm(content);
                        }) ;
                        MemoryCache.Set(content, DateTime.Now.AddMinutes(Constants.InfusionWarnIntervalMinutes));
                    }
                }
                else
                {
                    await this.InvokeAsync(async () => {
                        await VibrationService.Vibrate();
                        await AutoAlarm(content);
                    });
                    MemoryCache.Set(content, DateTime.Now.AddMinutes(Constants.InfusionWarnIntervalMinutes));
                }
            }
            
        });

        await InfusionPumpMqttClient.SubscribeAsync(topic);
    }
    private async Task InitPatientMqttClientAsync(string topic)
    {

        await PatientMqttClient.StartAsync();
        PatientMqttClient.UseApplicationMessageReceivedHandler(e =>
        {
            var str = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            var patientCard = JsonHelper.Deserialize<PatientCard>(str);
            if (patientCard == null)
                return Task.CompletedTask;

            var pinfo = InfusionCardList?.FirstOrDefault(o => o.PatientCard.PatientId == patientCard.PatientId);
            if (pinfo == null)
                return Task.CompletedTask;

            pinfo.PatientCard = patientCard;
            return Task.CompletedTask;
        });
        await PatientMqttClient.SubscribeAsync(topic);

    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                PatientMqttClient?.Dispose();
                InfusionPumpMqttClient?.Dispose();
            }

            _disposedValue = true;
        }
    }

    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
