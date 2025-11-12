using BootstrapBlazorApp.Shared.Pages.Duty;
using BootstrapBlazorApp.Shared.Pages.ShiftReord;
using SmartNurseStation.ViewModel.Duty;

namespace BootstrapBlazorApp.Shared.Pages.Overview;

public partial class OverviewPanel 
{
    [Inject,NotNull]
    private NavigationManager? NavigationManager { get; set; }

    private const int Count = 5;

    private List<NursingShiftRecord>? ShiftRecordList { get; set; }

    private List<DutyView>? DutyViewList { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();

        await InitDutyData();

        ShiftRecordList = await HttpService.GetFromJsonAsync<List<NursingShiftRecord>>($"shiftrecord/latest/{Count}/list");
    }

    private async Task InitDutyData()
    {
        string url = $"duty/list";
        DutyViewList = await base.GetFromJsonAsync<List<DutyView>>(url);
    }

    private  Task AddShiftRecord()
    {
        NavigationManager.NavigateTo("/shiftrecord/form");
        return Task.CompletedTask;
       
    }

    private async Task ShowRecord(NursingShiftRecord record)
    {
        var op = new DialogOption()
        {
            Title = "交班记录",
            ShowFooter = false,
            Size = Size.ExtraLarge,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<ShiftRecordPreview>(new Dictionary<string, object?>
        {
            { nameof(ShiftRecordPreview.NursingShiftRecord),record},
                
        }).Render();

        await DialogService.Show(op);
    }

    private async Task EditNurseDuty()
    {
        var op = new DialogOption()
        {
            Title = "护士负责区域",
            ShowFooter = false,
            Size = Size.Large,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<DutySetting>(new Dictionary<string, object?> {
            {nameof(DutySetting.OnClose),new Action(async()=>await RefreshDuty()) }
        }).Render();

        await DialogService.Show(op);
    }

    private async Task RefreshDuty()
    {
        await InitDutyData();
        StateHasChanged();
    }
}
