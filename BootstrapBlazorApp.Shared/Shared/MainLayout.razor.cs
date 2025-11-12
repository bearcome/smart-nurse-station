using Blazored.LocalStorage;

namespace BootstrapBlazorApp.Shared.Shared;
/// <summary>
/// 
/// </summary>
public sealed partial class MainLayout
{

    private bool UseTabSet { get; set; } = false;

    private string Theme { get; set; } = "theme1";

    private bool IsOpen { get; set; }

    private bool IsFixedHeader { get; set; } = true;

    private bool IsFixedFooter { get; set; } = false;

    private bool IsFullSide { get; set; } = false;

    private bool ShowFooter { get; set; } = false;



    [Inject, NotNull]
    private ILocalStorageService? LocalStorage { get; set; }


    protected override async Task OnAfterRenderAsync(bool firstRender)
    {
        await base.OnAfterRenderAsync(firstRender);
        if (firstRender)
        {
            await ReadLocalTheme();
            StateHasChanged();
        }
    }

    private async Task ReadLocalTheme()
    {
        var theme = await LocalStorage.GetItemAsStringAsync(nameof(Theme));
        if (theme == "theme1" || theme == "theme2" || theme == "theme3")
        {
            Theme = theme;
        }
    }

    private async Task WriteLocalTheme()
    {
        if (Theme == "theme1" || Theme == "theme2" || Theme == "theme3")
        {
            await LocalStorage.SetItemAsStringAsync(nameof(Theme), Theme);
        }
    }
}