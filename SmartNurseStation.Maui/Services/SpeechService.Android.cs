using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using BootstrapBlazorApp.Lib.Components.Speech;
using BootstrapBlazorApp.Lib.IServices;

namespace SmartNurseStation.Maui.Services;
public class SpeechService: ISpeechService
{
    public async Task Play(SpeechOption option)
    {
        if (string.IsNullOrEmpty(option.Text))
            return;

        for (int i = option.LoopTimes; i > 0; i--)
        {
            await TextToSpeech.SpeakAsync(option.Text,null);
        }
        
    }
    public async Task Play(string content, int loopTimes = 2)
    {
        if (string.IsNullOrEmpty(content))
            return;

        for (int i = loopTimes; i > 0; i--)
        {
            await TextToSpeech.SpeakAsync(content, null);
        }
    }
}