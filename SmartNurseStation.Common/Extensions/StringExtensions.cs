namespace SmartNurseStation.Common.Extensions;
public static class StringExtensions
{
    /// <summary>
    /// 字符串隐私处理 如姓名
    ///  张三三三三三三 ---》  张*三
    /// </summary>
    /// <param name="strVal"></param>
    /// <returns></returns>
    public static string ToPrivacyString(this string strVal)
    {
        if (strVal.Length == 2)
        {
            return strVal[0] + "*";
        }
        if (strVal.Length > 2)
        {
            return $"{strVal[0]}*{strVal[strVal.Length - 1]}";
        }
        return strVal;
    }

}
