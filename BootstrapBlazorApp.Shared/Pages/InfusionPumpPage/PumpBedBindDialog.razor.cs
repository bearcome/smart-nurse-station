using SmartNurseStation.ViewModel.BedModel;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;

public partial class PumpBedBindDialog : BaseComponent
{
    [Parameter]
    public Action? OnClose { get; set; }
    [Parameter]
    public PumpView PumpView { get; set; }


    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
    }

    private async Task<QueryData<BedView>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<BedView,BedQuery>("bed/page/list", new BedQuery(), options);
    }

    private async Task OnBindBed(BedView bed)
    {
        string url = $"infusionpump/bind/bed";
        await HttpService.PostAsJsonAsync<BedInfusionPumpDef>(url, new BedInfusionPumpDef { PumpNetId = PumpView.NetId, BedId = bed.BedId, InfusionPumpId= PumpView.InfusionPumpId });
        OnClose?.Invoke();
    }
}