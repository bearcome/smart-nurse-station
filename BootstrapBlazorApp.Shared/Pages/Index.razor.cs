
using BootstrapBlazorApp.Shared.Pages.Demo;

namespace BootstrapBlazorApp.Shared.Pages;

public partial class Index
{

    private string? SignatureText { get; set; }

    [Inject]
    [NotNull]
    private WebClientService? ClientService { get; set; }

    private ClientInfo? ClientInfo { get; set; }

    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);

        if (firstRender)
        {
            ClientInfo = await ClientService.GetClientInfo();
        }

    }







}