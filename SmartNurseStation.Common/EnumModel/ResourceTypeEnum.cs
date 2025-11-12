using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    public enum ResourceTypeEnum : byte
    {
        [Display(Name = "API资源")]
        API = 0,
        [Display(Name = "菜单资源")]
        Menu = 1,
        [Display(Name = "Mqtt主题资源")]
        Topic = 2
    }
}
