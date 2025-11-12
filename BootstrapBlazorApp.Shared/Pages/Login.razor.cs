using Microsoft.AspNetCore.Authorization;

namespace BootstrapBlazorApp.Shared.Pages
{
    [AllowAnonymous]
    public partial class Login
    {
        private async Task HandleLogin(EditContext editContext)
        {
            await base.HandleLogin("/");
        }
    }
}
