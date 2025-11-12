using BootstrapBlazorApp.Lib.IServices;
using Microsoft.JSInterop;

namespace BootstrapBlazorApp.Lib.Components.Speech;

public class SpeechPlayer : BootstrapComponentBase
{
    [Parameter, NotNull]
    public SpeechOption? Option { get; set; }

    [Inject,NotNull]
    private ISpeechService? SpeechService { get; set; }


    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        (SpeechService as SpeechService)?.Register(this, SpeechPlay);
    }



    private async Task SpeechPlay(SpeechOption option)
    {
        await JSRuntime.InvokeVoidAsync("$.bb_speech", option);
    }

}