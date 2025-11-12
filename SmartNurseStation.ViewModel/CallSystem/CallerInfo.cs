using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.CallSystem
{
    public class CallerInfo
    {
        [GuidNotEmpty]
        public Guid DepartmentId { get; set; }
        [Range(1, 255)]
        public byte CallerNumber { get; set; }
    }
}
