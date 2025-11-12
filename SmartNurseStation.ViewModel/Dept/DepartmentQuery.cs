using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.Dept
{
    public class DepartmentQuery : ISearchModel
    {
        public string? DeptName { get; set; }

        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(DeptName)}={DeptName}";
        }
    }
}
