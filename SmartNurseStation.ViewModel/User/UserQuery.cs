using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.User
{
    public class UserQuery : ISearchModel
    {
        public string? RealName { get; set; }
        public Guid DepartmentId { get; set; }
        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(RealName)}={RealName}";
        }
    }
}
