using BootstrapBlazorApp.Shared.Components.Audio;

namespace BootstrapBlazorApp.Shared.Components
{
    public partial class AudioSwitch
    {
        [CascadingParameter, NotNull]
        internal VoiceOption? VoiceOption { get; set; }
    }
}
