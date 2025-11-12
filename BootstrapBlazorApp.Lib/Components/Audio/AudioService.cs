namespace BootstrapBlazorApp.Lib.Components.Audio
{
    public class AudioService : BootstrapServiceBase<AudioOption>
    {
        /// <summary>
        /// 注册弹窗事件
        /// </summary>
        /// <param name="key"></param>
        /// <param name="callback"></param>
        internal void Register(ComponentBase key, Func<AudioOption, Task> callback)
        {
            Cache.Add((key, callback));
        }

        /// <summary>
        /// 注销弹窗事件
        /// </summary>
        internal void UnRegister(ComponentBase key)
        {
            var item = Cache.FirstOrDefault(i => i.Key == key);
            if (item.Key != null) Cache.Remove(item);
        }

        /// <summary>
        /// Show 方法
        /// </summary>
        /// <param name="option"></param>
        /// <param name="toast">指定弹窗组件 默认为 null 使用 <see cref="BootstrapBlazorRoot"/> 组件内置弹窗组件</param>
        public async Task Play(AudioOption option, BootstrapAudio? audio = null)
        {
            await Invoke(option, audio);
        }

        public async Task Play(string content)
        {
            var option = new AudioOption
            {
                AudioSrc = $"audio/speech/{content}.wav",
            };
            await Play(option);
        }
    }
}
