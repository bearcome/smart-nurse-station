using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace BootstrapBlazorApp.Lib.IServices;

public interface ISpeechService
{
    Task Play(SpeechOption option);

    Task Play(string content, int loopTimes = 2);

}