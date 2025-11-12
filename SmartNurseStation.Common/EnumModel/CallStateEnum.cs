using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    //呼叫状态
    public enum CallStateEnum : byte
    {
        [Display(Name = "已处置")]
        [Description("已处置")]
        Normal = 0,

        [Display(Name = "呼叫中")]
        [Description("呼叫中")]
        Unresolved = 1,

    }
}
