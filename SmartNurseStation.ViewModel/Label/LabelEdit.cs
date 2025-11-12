using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.Label
{
    public class LabelEdit
    {
        [Required]
        public string LabelId { get; set; }
        [GuidNotEmpty]
        public Guid TemplateId { get; set; }
        public Guid DepartmentId { get; set; }
        [Required]
        public string LabelMac { get; set; }
        public LabelModleEnum LabelModle { get; set; }
        /// <summary>
        /// 4.07
        /// </summary>
        [Required]
        public string DeviceVersion { get; set; }
    }
}
