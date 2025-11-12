using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.Label
{
    public class LabelQuery : ISearchModel
    {
        public string? LabelId { get; set; }
        public LabelModleEnum? LabelModle { get; set; }
        public Guid DepartmentId { get; set; }

        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(LabelId)}={LabelId}&{prefix}{nameof(LabelModle)}={LabelModle}";
        }
    }
}
