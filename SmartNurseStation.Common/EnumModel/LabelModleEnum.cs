using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    public enum LabelModleEnum : byte
    {
        [Display(Name = "4.2英寸 红黑白")]
        Inch_RBW_4_2 = 1,
        [Display(Name = "7.55英寸 红黑白")]
        Inch_RBW_7_5_5 = 2,
    }
}
