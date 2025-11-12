using Microsoft.Extensions.Configuration;

namespace BootstrapBlazorApp.Lib.Components
{
    public partial class RedirectToLogin
    {

        [Inject]
        [NotNull]
        private NavigationManager? NavigationManager { get; set; }

        [Parameter]
        public string RedirectUrl { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            NavigationManager.NavigateTo(RedirectUrl, true);
          
        }
    }
}
