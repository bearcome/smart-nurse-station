using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{

    /// <summary>
    /// 护理级别   级别越高护理越细致
    /// </summary>
    public enum CareLevelEnum : byte
    {
        [Display(Name = "一级护理")]
        Level1 = 1,
        [Display(Name = "二级护理")]
        Level2 = 2,
        [Display(Name = "三级护理")]
        Level3 = 3,
        [Display(Name = "四级护理")]
        Level4 = 4
    }
}
