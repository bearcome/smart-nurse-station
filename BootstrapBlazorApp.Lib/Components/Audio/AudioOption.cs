namespace BootstrapBlazorApp.Lib.Components.Audio
{
    public class AudioOption
    {
        public string AudioSrc { get; set; }
        public int LoopCount { get; set; } = 2;
        public AudioBox? AudioBox { get; set; }
    }
}
