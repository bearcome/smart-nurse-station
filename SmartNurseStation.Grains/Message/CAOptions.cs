
namespace SmartNurseStation.Grains.Message;
public class CAOptions
{
    public bool SwitchOn { get; set; }
    /// <summary>
    /// CA中心控制台IP
    /// </summary>
    public string CACenterIp { get; set; }

    /// <summary>
    /// CA中心控制台端口
    /// </summary>
    public int CACenterPort { get; set; }

    /// <summary>
    /// ca主机编号
    /// </summary>
    public List<CA>? CAList { get; set; }

    /// <summary>
    /// 本应用占用端口
    /// </summary>
    public ushort ClientPort { get; set; }

    /// <summary>
    /// 认证码
    /// </summary>
    public string Token { get; set; }
}

public class CA
{
    /// <summary>
    /// ca主机编号
    /// </summary>
    public int CANo { get; set; }
    /// <summary>
    /// 呼叫器列表
    /// </summary>
    public List<string>? CallerList { get; set; }
    /// <summary>
    /// 接收器列表
    /// </summary>
    public List<string>? ReceiverList { get; set; }
}
