using System.Runtime.InteropServices;

namespace SmartNurseStation.Grains.Message;

public class CADll
{
    /// <summary>发送连接数据中心请求</summary>
    /// <param name="dwIp">数据中心ip地址</param>
    /// <param name="nPort">数据中心端口</param>
    /// <param name="wSrcID">客户端编号</param>
    /// <param name="btBuf">BYTE数组，客户端网络标识码，固定16，具体数据可以在< CA服务程序V1.0 >中获取</param>
    [DllImport("CADll.dll", EntryPoint = "CODE_CONNECT", SetLastError = false,
         CharSet = CharSet.Auto, ExactSpelling = false,
         CallingConvention = CallingConvention.StdCall)]
    public static extern bool CODE_CONNECT(UInt32 dwIp, int nPort, UInt16 wSrcID, byte[] btBuf);

    /// <summary>信息发送</summary>
    /// <param name="nDeviceNo">CA基站的编号</param>
    /// <param name="nNo">要接收信息的信息机编号</param>
    /// <param name="pInfoBuf">BYTE数组，信息机接收的信息内容</param>
    /// <param name="nLen"></param>
    /// <returns>信息内容长度</returns>
    [DllImport("CADll.dll", EntryPoint = "CODE_SENDINFO", SetLastError = false,
        CharSet = CharSet.Ansi, ExactSpelling = false,
        CallingConvention = CallingConvention.StdCall)]
    public static extern bool CODE_SENDINFO(int nDeviceNo, int nNo, byte[] btBuf, int nLen);


    /// <summary>信息发送</summary>
    /// <param name="nDeviceNo">CA基站的编号</param>
    /// <param name="nAddress">要接收信息的信息机地址</param>
    /// <param name="strContent">信息机接收的信息内容</param>
    /// <param name="nDeviceType"></param>
    /// <returns>信息内容长度</returns>
    [DllImport("CADll.dll", EntryPoint = "CODE_SENDADDRESS_BUF", SetLastError = false,
        CharSet = CharSet.Ansi, ExactSpelling = false,
        CallingConvention = CallingConvention.StdCall)]
    public static extern bool CODE_SENDADDRESS_BUF(int nDeviceNo, int nAddress, byte[] btBuf, int nLen);

    /// <summary>获取返回结果</summary>
    /// <returns>
    /// -4 = "未知错误";
    /// -3 = "CA协议不符";
    /// -2 = 返回命令字不符;
    /// -1 = 协议长度不足;
    /// 0  = 无返回数据;
    /// 1  = 发送成功;
    /// 2  = 发送失败;
    /// 3  = CA数据缓冲区已满，稍后重新发送
    /// </returns>
    [DllImport("CADll.dll", EntryPoint = "CODE_RETURN", SetLastError = false,
        CharSet = CharSet.Ansi, ExactSpelling = false,
        CallingConvention = CallingConvention.StdCall)]
    public static extern int CODE_RETURN();

    /// <summary>获取呼叫器呼叫信息</summary>
    /// <returns>呼叫器呼叫信息机的内容
    /// 内容说明：“信息长度+呼叫器名称+键值内容”的一个字符串，
    /// 其中呼叫器名称比较特殊，如果呼叫器名称不够四个字
    /// 节，CA主机会用空格对其进行补齐到四个字节，空格在其后面补充。
    /// 例如：收到字符串 151号包房呼叫服务（长度：15；呼叫器名称：1号包房；按键内容：呼叫
    /// 服务）注：每个汉字两个字节长度。
    /// </returns>
    [DllImport("CADll.dll", EntryPoint = "CODE_RECEIVE", SetLastError = false,
        CharSet = CharSet.Ansi, ExactSpelling = false,
        CallingConvention = CallingConvention.StdCall)]
    public static extern IntPtr CODE_RECEIVE();

    /// <summary>发送模拟呼叫器按键事件给主机</summary>
    /// <param name="nDeviceNo">CA基站的编号</param>
    /// <param name="nCallNo">模拟呼叫器的编号</param>
    /// <param name="nBtnNo">模拟呼叫器的按键</param>
    /// <returns></returns>
    [DllImport("CADll.dll", EntryPoint = "CODE_SENDCMD", SetLastError = false,
             CharSet = CharSet.Ansi, ExactSpelling = false,
             CallingConvention = CallingConvention.StdCall)]
    public static extern bool CODE_SENDCMD(int nDeviceNo, int nCallNo, int nBtnNo);

}