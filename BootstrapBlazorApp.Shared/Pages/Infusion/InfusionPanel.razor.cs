using System.Collections.ObjectModel;
using BootstrapBlazorApp.Shared.Services;
using SmartNurseStation.Common;
using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.ViewModel.CallSystem;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.ViewModel.PatientCard;
using SmartNurseStation.ViewModel.Warning;

namespace BootstrapBlazorApp.Shared.Pages.Infusion;

public partial class InfusionPanel : BaseComponent, IDisposable
{
    [Inject]
    [NotNull]
    private PatientMqttClient? PatientMqttClient { get; set; }

    [Inject]
    [NotNull]
    private InfusionMqttClient? InfusionMqttClient { get; set; }

    [Inject]
    [NotNull]
    private CallMqttClient? CallMqttClient { get; set; }

    [Inject]
    [NotNull]
    private JsonHelper? JsonHelper { get; set; }



    private List<PatientCardInfo>? PatientCardInfoList;

    private ObservableCollection<WarningInfo> WarningInfoList = new();
    private bool _disposedValue;

    protected override async Task OnInitializedAsync()
    {
        var topics = await initTopics();
        await InitPatientCard();

        await InitCallMqttClientAsync(topics.CallTopic);
        await InitPatientMqttClientAsync(topics.PatientTopic);
        await base.OnInitializedAsync();

    }

    protected override void OnAfterRender(bool firstRender)
    {
        base.OnAfterRender(firstRender);
    }

    private async Task<Topics> initTopics()
    {
        var topics = await HttpService.GetFromJsonAsync<Topics>("topic");
        if (string.IsNullOrEmpty(topics?.PatientTopic) || string.IsNullOrEmpty(topics.CallTopic))
        {
            await ToastFail();
        }
        return topics!;
    }

    private async Task InitPatientCard()
    {
        var patientRes = await HttpService.GetFromJsonAsync<List<PatientCardInfo>>("patient/card/info");
        if (patientRes == null || !patientRes.Any())
            return;
        PatientCardInfoList = patientRes;

       
        var callWarnList = patientRes.Where(o => o.CallState.CallStatus == CallStateEnum.Unresolved).Select(o => new WarningInfo
        {
            BedNo = o.PatientCard.BedNO,
            PatientId = o.PatientCard.PatientId,
            WarningScheme = WarningScheme.CallScheme
        }).ToList();
        if (callWarnList.Any())
        {
            callWarnList.ForEach(item => WarningInfoList.Add(item));
        }
    }

    private async Task InitCallMqttClientAsync(string topic)
    {

        await CallMqttClient.StartAsync();
        CallMqttClient.UseApplicationMessageReceivedHandler(e =>
        {
            var str = Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            var callState = JsonHelper.Deserialize<CallState>(str);
            if (callState == null)
                return Task.CompletedTask;

            var pinfo = PatientCardInfoList?.FirstOrDefault(o => o.PatientCard.CallNO == callState.CallerNO);
            if (pinfo == null)
                return Task.CompletedTask;

            pinfo.CallState = callState;

            if (callState.CallStatus == CallStateEnum.Unresolved)
            {

                if (!WarningInfoList.Any(o => o.BedNo == pinfo.PatientCard.BedNO && o.WarningScheme.Title == WarningScheme.CallScheme.Title))
                {
                    var warning = new WarningInfo
                    {
                        BedNo = pinfo.PatientCard.BedNO,
                        PatientId = pinfo.PatientCard.PatientId,
                        WarningScheme = WarningScheme.CallScheme
                    };
                    WarningInfoList.Add(warning);
                    this.InvokeAsync(async() => await AutoAlarm($"{pinfo.PatientCard.BedNO}床呼叫"));
                   
                }
            }
            else
            {
                var warning = WarningInfoList.FirstOrDefault(o => o.BedNo == pinfo.PatientCard.BedNO && o.WarningScheme.Title == WarningScheme.CallScheme.Title);
                if (warning != null)
                {
                    WarningInfoList.Remove(warning);
                }
            }
            return Task.CompletedTask;
        });
        await CallMqttClient.SubscribeAsync(topic);

    }

    private async Task InitPatientMqttClientAsync(string topic)
    {

        await PatientMqttClient.StartAsync();
        PatientMqttClient.UseApplicationMessageReceivedHandler(e =>
        {
            var str = System.Text.Encoding.UTF8.GetString(e.ApplicationMessage.Payload);
            var patientCard = JsonHelper.Deserialize<PatientCard>(str);
            if (patientCard == null)
                return Task.CompletedTask;

            var pinfo = PatientCardInfoList?.FirstOrDefault(o => o.PatientCard.PatientId == patientCard.PatientId);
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
                InfusionMqttClient?.Dispose();
                CallMqttClient?.Dispose();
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
