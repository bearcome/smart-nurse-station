using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.BedModel
{
    public class BedQuery : ISearchModel
    {
        public string? BedNO { get; set; }

        //根据权限自动加的条件 不需要前端传参
        public Guid DepartmentId { get; set; }

        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(BedNO)}={BedNO}";
        }
    }
}
