using BootstrapBlazorApp.Lib.IServices;

namespace BootstrapBlazorApp.Lib.Components.Speech;

public class SpeechService:BootstrapServiceBase<SpeechOption>,ISpeechService
{

    /// <summary>
    /// 注册弹窗事件
    /// </summary>
    /// <param name="key"></param>
    /// <param name="callback"></param>
    internal void Register(ComponentBase key, Func<SpeechOption, Task> callback)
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


    public async Task Play(SpeechOption option)
    {
        if (string.IsNullOrEmpty(option.Text))
            return;

        await Invoke(option, null);
    }

    public async Task Play(string content, int loopTimes=2)
    {
        await Play(new SpeechOption {
            Text = content,
            LoopTimes = 2
        });
    }

}