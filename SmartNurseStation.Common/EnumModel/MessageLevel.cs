using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    /// <summary>
    /// 消息级别
    /// </summary>
    public enum MessageLevel : byte
    {
        [Display(Name = "正常")]
        Normal = 0,
        [Display(Name = "预警")]
        Alarm = 1,
    }
}
