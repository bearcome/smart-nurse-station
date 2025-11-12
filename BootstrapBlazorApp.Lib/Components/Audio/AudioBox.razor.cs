namespace BootstrapBlazorApp.Lib.Components.Audio
{
    public partial class AudioBox : BootstrapComponentBase, IDisposable
    {
        private ElementReference AudioElement { get; set; }

        [Parameter, NotNull]
        public AudioOption? Option { get; set; }
        /// <summary>
        /// 获得/设置 Toast 实例
        /// </summary>
        /// <value></value>
        [CascadingParameter]
        public BootstrapAudio? BootstrapAudio { get; set; }

        private JSInterop<BootstrapAudio>? Interop { get; set; }

        protected override void OnInitialized()
        {
            base.OnInitialized();
            Option.AudioBox = this;
        }
        protected override async Task OnAfterRenderAsync(bool firstRender)
        {
            await base.OnAfterRenderAsync(firstRender);
            if (firstRender)
            {
                if (BootstrapAudio != null)
                {
                    Interop = new JSInterop<BootstrapAudio>(JSRuntime);
                    await Interop.InvokeVoidAsync(BootstrapAudio, AudioElement, "bb_audio", nameof(BootstrapAudio.Clear), Option.LoopCount);
                }

            }
        }


        /// <summary>
        /// Dispose 方法
        /// </summary>
        /// <param name="disposing"></param>
        protected virtual void Dispose(bool disposing)
        {
            if (disposing && Interop != null)
            {
                Interop.Dispose();
                Interop = null;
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
