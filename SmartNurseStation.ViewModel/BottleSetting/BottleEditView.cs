using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.BottleSetting
{
    public class BottleEditView
    {
        [GuidNotEmpty]
        public Guid BottleId { get; set; }
        [Display(Name = "输液瓶名称")]
        [Required]
        public string BottleName { get; set; }
        public BottleTypeEnum BottleType { get; set; }
        [Display(Name = "瓶重")]
        public double Weight { get; set; }
    }
}
