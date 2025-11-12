using System.ComponentModel.DataAnnotations;
using System.Text;
using Microsoft.Extensions.Options;
using SmartNurseStation.IGrains.Group;

namespace SmartNurseStation.Grains.Message;

/// <summary>
/// 多嘴猫 lora 服务
/// </summary>
public class CatLoraService
{
    private readonly IOptions<CAOptions> _caOptions;
    private readonly ILogger _logger;
    private bool connected = false;

    public CatLoraService(IOptions<CAOptions> caOptions)
    {
        _caOptions = caOptions;
        _logger = LogManager.GetCurrentClassLogger();
    }

    public bool Connected => connected;
    public async Task ConnectAsync()
    {
        if(!_caOptions.Value.SwitchOn)
            return;

        await Task.Delay(5*1000);
        uint dwIp = IpToInt(_caOptions.Value.CACenterIp);
        byte[] btBuf = Encoding.ASCII.GetBytes(_caOptions.Value.Token);
        connected = CADll.CODE_CONNECT(dwIp, _caOptions.Value.CACenterPort, _caOptions.Value.ClientPort, btBuf);
        if (!connected)
        {
            _logger.Warn("无法接到数据中心，请检查数据中心是否启动..");
            _ = ConnectAsync();
        }
        else
            _logger.Info("已连接到CA数据中心..");
    }



    /// <summary>
    /// 向手表发送数据
    /// </summary>
    /// <param name="watchAddr"></param>
    /// <param name="content"></param>
    public void PublishAsync(string watchAddr,[MaxLength(24)]string content)
    {
        if (!_caOptions.Value.SwitchOn)
            return;

        int nAddress = Convert.ToInt32(watchAddr);
        byte[] pInfoBuf = Encoding.GetEncoding("GB2312").GetBytes(content);

        var ca = _caOptions.Value.CAList?.FirstOrDefault(x => x.ReceiverList != null && x.ReceiverList.Contains(watchAddr));
        if (ca == null)
            return;

        bool isSuc = CADll.CODE_SENDADDRESS_BUF(ca.CANo, nAddress, pInfoBuf, pInfoBuf.Length);
        if (!isSuc)
            _logger.Error($"发送失败，检查网络是否通畅.. {nameof(watchAddr)}:{watchAddr}\t{nameof(content)}:{content} ");
        else
            _logger.Info("发送成功..");
    }


    private uint IpToInt(string ip)
    {
        char[] sep = new char[] { '.' };
        string[] items = ip.Split(sep);
        return uint.Parse(items[0]) << 24 | uint.Parse(items[1]) << 16 | uint.Parse(items[2]) << 8 | uint.Parse(items[3]);
    }

}
