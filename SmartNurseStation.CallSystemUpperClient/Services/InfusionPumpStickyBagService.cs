using System.Threading.Channels;
using NLog;
using SmartNurseStation.ViewModel.InfusionPump;

namespace SmartNurseStation.Client.Services;
/// <summary>
/// 处理输液泵的粘包 拆包
/// </summary>
public class InfusionPumpStickyBagService
{
    private readonly object _lock = new object();
    private readonly List<byte> _tempQueue = new List<byte>();
    private Channel<byte[]> _channel = Channel.CreateUnbounded<byte[]>(
        new UnboundedChannelOptions
        {
            SingleReader = true,
            SingleWriter = true,
            AllowSynchronousContinuations = false
        });
    private readonly ILogger _logger;



    public InfusionPumpStickyBagService()
    {
        _logger = LogManager.GetCurrentClassLogger();
    }

    public ChannelReader<byte[]> Reader => _channel.Reader;



#warning Lock 可能太频繁 有可能影响性能
    public void Push(byte[] data)
    {


        lock (_lock)
        {
            _tempQueue.AddRange(data);

            if ((_tempQueue.Count >= 1 && _tempQueue[0] != HubMsgValidator.Head0)
                || (_tempQueue.Count >= 2 && _tempQueue[1] != HubMsgValidator.Head1))
            {
                var index0 = HubMsgValidator.FindHeadIndex(_tempQueue.ToArray());

                if (index0 > 0)
                {
                    _logger.Error($"移除无效数据 {string.Join(" ", _tempQueue.Take(index0).Select(o => o.ToString("X")))}");
                    _tempQueue.RemoveRange(0, index0);

                }
                else
                {
                    _logger.Error($"移除无效数据\t{string.Join(" ", _tempQueue.Select(o => o.ToString("X")))}");
                    _tempQueue.Clear();
                }

            }


            bool loop = true;

            while (loop)
            {
                if (_tempQueue.Count < 3)
                {
                    return;
                }
                //跳过前两位 查找 0xff 0xee 协议头
                var index0 = HubMsgValidator.FindHeadIndex(_tempQueue.ToArray());
                if (index0 > 0)
                {
                    loop = true;
                    var b = _channel.Writer.TryWrite(_tempQueue.Take(index0).ToArray());
                    _tempQueue.RemoveRange(0, index0);
                }
                else
                {
                    if (HubMsgValidator.CheckCodeValid(_tempQueue.ToArray()))
                    {
                        var b = _channel.Writer.TryWrite(_tempQueue.ToArray());
                        _tempQueue.Clear();
                    }
                    loop = false;
                }

            }


        }

    }
}