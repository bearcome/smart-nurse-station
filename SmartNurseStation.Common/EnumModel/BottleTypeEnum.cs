using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    //1:塑料袋 2:塑料瓶 3:玻璃瓶
    public enum BottleTypeEnum : byte
    {
        [Display(Name = "塑料袋")]
        PlasticBag = 1,
        [Display(Name = "塑料瓶")]
        PlasticBottle = 2,
        [Display(Name = "玻璃瓶")]
        GlassBottle = 3
    }
}
