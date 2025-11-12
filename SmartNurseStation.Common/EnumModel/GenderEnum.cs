using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    public enum GenderEnum : byte
    {
        [Display(Name = "男")]
        Male = 1,
        [Display(Name = "女")]
        Famale = 2
    }
}
