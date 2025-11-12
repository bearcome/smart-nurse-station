namespace BootstrapBlazorApp.Shared.Shared;

public partial class PatientNumberComponent
{
    private int patientNumber;

    private const int IntervalMs = 3 * 60 * 1000;
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await loop();

    }

    private async Task fetch()
    {
        patientNumber = await HttpService.GetFromJsonAsync<int>("patient/current/count");
    }

    private async Task loop()
    {
        await fetch();
        await this.InvokeAsync(() => StateHasChanged());
        await Task.Delay(IntervalMs);
        _ = loop();
    }

}
