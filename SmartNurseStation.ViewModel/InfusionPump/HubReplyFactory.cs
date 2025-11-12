namespace SmartNurseStation.ViewModel.InfusionPump;

///集线器回复指令格式:
///    包头       泵网络ID       功能码     成功/失败   校验码
/// 0xfe,0xee	    1字节	      1字节	    0x11/0x00	1字节
///如：0xfe 0xee 0x02 0xea 0x11 0xe9 
///2号下位机正确执行了运行指令

public class HubReplyFactory
{
    public static bool IsMatch(byte[] data)
    {
        return data.Length == 6 && data[0] == 0xfe && data[1] == 0xee;
    }
    public static bool InitializeSuccess(byte[] data)
    {
        return data[4] == 0x11 && data[2] == 0xff && data[3]==0xe1;
    }
    public static bool PumpSuccess(byte[] data)
    {
        return data[4] == 0x11 && data[2]<0xff;
    }
    public static bool PumpFail(byte[] data)
    {
        return data[4] == 0x00 && data[2] < 0xff;
    }

    public static bool HubSuccess(byte[] data)
    {
        return data[4] == 0x11 && data[2] == 0xff ;
    }

    public static bool HubSuccessReady2Report(byte[] data)
    {
        return data[4] == 0x11 && data[2] == 0xff && data[3]==0x99;
    }
    public static bool Fail(byte[] data)
    {
        return data[4] == 0x00;
    }

    public static byte ReadFuncCode(byte[] data)
    {
        return data[3];
    }
}
