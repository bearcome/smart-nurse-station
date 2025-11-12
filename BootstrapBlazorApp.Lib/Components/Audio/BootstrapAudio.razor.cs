using Microsoft.JSInterop;

namespace BootstrapBlazorApp.Lib.Components.Audio
{
    public partial class BootstrapAudio : BootstrapComponentBase, IDisposable
    {

        [Inject]
        [NotNull]
        private AudioService? AudioService { get; set; }

        private List<AudioOption> Audios = new List<AudioOption>();

        protected override void OnInitialized()
        {
            base.OnInitialized();
            if (AudioService != null)
            {
                AudioService.Register(this, Play);
            }
        }

        private async Task Play(AudioOption option)
        {
            Audios.Add(option);
            await InvokeAsync(StateHasChanged);
        }


        /// <summary>
        /// 清除 ToastBox 方法
        /// </summary>
        [JSInvokable]
        public async Task Clear()
        {
            Audios.Clear();
            await InvokeAsync(StateHasChanged);
        }


        /// <summary>
        /// Dispose 方法
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing)
            {
                AudioService.UnRegister(this);
            }
        }

        /// <summary>
        /// Dispose 方法
        /// </summary>
        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }

    }
}
