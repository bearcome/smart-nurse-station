using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.Dept
{
    public class DepartmentNode
    {
        public Guid DeptmentId { get; set; }
        [DefSort]
        [Display(Name = "名称")]
        public string DeptmentName { get; set; }
        public Guid ParentId { get; set; }

        public IList<DepartmentNode> Children { get; set; } = new List<DepartmentNode>();
        public bool HasChildren => Children.Any();
    }
}
