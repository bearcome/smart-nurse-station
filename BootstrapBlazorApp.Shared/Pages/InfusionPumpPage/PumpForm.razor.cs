namespace BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;

public partial class PumpForm : BaseComponent
{
    [Parameter]
    public Action? OnClose { get; set; }
    [Parameter]
    public InfusionPump PumpModel { get; set; }
    [Inject]
    private DeptSelectedItemService DeptSelectItemsService { get; set; }

    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await DeptSelectItemsService.InitAsync();
    }

    private async Task AddPump(EditContext context)
    {
        await base.PostAsJsonAsync<InfusionPump>($"infusionpump", PumpModel);
        OnClose?.Invoke();
    }
}