namespace SmartNurseStation.ViewModel.InfusionPump;

/// <summary>
/// 验证集线器 发到 服务器的数据
/// </summary>
public class HubMsgValidator
{
    public const byte Head0 = 0xfe;
    public const byte Head1 = 0xee;
    public static bool CheckCodeValid(byte[] data)
    {

        if(data.Length<5)
            return false;

        var index = FindHeadIndex(data);
        if (index > -1)
            return false;


        byte checkCode = 0x00;
        data.Take(data.Length - 1).ToList().ForEach(x => checkCode ^= x);

        return checkCode == data[data.Length - 1];

    }

    public static int FindHeadIndex(byte[] data)
    {
        //两个包连在一起时 偶尔验证通过 曾加头字节验证
        //数组中查找另一数组 不严谨
        for (int i = 1; i <= data.Length - 2; i++)
        {
            if (data[i] == Head0 && data[i + 1] == Head1)
            {
                return i;
            }
        }
        return -1;
    }
}
