using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel;
public enum EtagTypeEnum : byte
{
    [Display(Name ="床头卡")]
    BedSide=0,
    [Display(Name = "床尾卡")]
    BedTail=1,
    [Display(Name = "门口卡")]
    Room=2
}