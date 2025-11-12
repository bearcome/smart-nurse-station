using SmartNurseStation.ViewModel.InfusionPump;

namespace BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;

public partial class BindPumpDialog : BaseComponent
{
    [Parameter]
    public Guid PatientId { get; set; }

    [Parameter]
    public Action? OnClose { get; set; }




    private async Task<QueryData<InfusionPump>> OnQueryAsync(QueryPageOptions options)
    {
        return await base.OnQueryListAsync<InfusionPump>("infusionpump/select/list", options);
    }

    private async Task OnBindPump(InfusionPump infusionPump)
    {
        string url = $"infusionpump/bind";
        await base.PostAsJsonAsync<PumpBind>(url, new PumpBind { PumpNetId = infusionPump.NetId, InfusionPumpId= infusionPump.InfusionPumpId, PatientId = PatientId,  });
        OnClose?.Invoke();
    }
}