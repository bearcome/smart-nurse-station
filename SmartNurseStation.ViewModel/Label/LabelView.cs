using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.Label
{
    public class LabelView
    {
        [DefSort]
        [Display(Name = "编号")]
        public string LabelId { get; set; }

        public Guid TemplateId { get; set; }
        [Display(Name = "模板")]
        public string TemplateName { get; set; }
        [Display(Name = "床位")]

        public string BedNo { get; set; }
        [Display(Name = "Mac地址")]

        public string LabelMac { get; set; }

        [Display(Name = "型号")]
        public LabelModleEnum LabelModle { get; set; }
    }
}
