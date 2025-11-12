using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    public enum InfusionStateEnum : byte
    {
        [Display(Name = "输液中")]
        Infusion = 0,
        [Display(Name = "输液结束")]
        InfusionOver = 1
    }
}
