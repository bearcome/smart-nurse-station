namespace SmartNurseStation.ViewModel.Dept
{
    public class DepartmentEdit
    {
        public Guid DepartmentId { get; set; }
        [Required]
        public string DepartmentName { get; set; }
        public Guid ParentId { get; set; }
    }
}
