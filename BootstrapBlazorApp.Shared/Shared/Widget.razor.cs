using BootstrapBlazorApp.Shared.Services;

namespace BootstrapBlazorApp.Shared.Shared
{
    public partial class Widget
    {
        private int CurrentPatientCount { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await RefreshPatientCount();
            await base.OnInitializedAsync();
            _ = Loop();
        }

        private async Task Loop()
        {
            await Task.Delay(60 * 1000);
            var changed = await RefreshPatientCount();
            if (changed)
                this.StateHasChanged();
            _ = Loop();
        }
        private async Task<bool> RefreshPatientCount()
        {
            var count = await HttpService.GetFromJsonAsync<int>("patient/current/count");
            if (count == CurrentPatientCount)
                return false;
            CurrentPatientCount = count;
            return true;
        }

    }
}
