using System.ComponentModel;
using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    //班次
    public enum DutyTypeEnum : byte
    {
        [Display(Name = "早班")]
        [Description("早班")]
        MorningShift = 0,

        [Display(Name = "晚班")]
        [Description("晚班")]
        EveningShift = 1,

    }
}
