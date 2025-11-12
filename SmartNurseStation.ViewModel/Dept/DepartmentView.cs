using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.Dept
{
    public class DepartmentView
    {
        public Guid DeptmentId { get; set; }
        [DefSort]
        [Display(Name = "名称")]
        public string DeptmentName { get; set; }
        public Guid ParentId { get; set; }

    }
}
