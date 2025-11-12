using BootstrapBlazorApp.Lib.IServices;
using BootstrapBlazorApp.Shared.Services;

namespace BootstrapBlazorApp.Shared.Pages
{
    public partial class Logout
    {

        [Inject]
        private IAuthService AuthService { get; set; }
        [Inject]
        NavigationManager NavigationManager { get; set; }

        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            await AuthService.Logout();
            NavigationManager.NavigateTo("/login");
        }
    }
}
