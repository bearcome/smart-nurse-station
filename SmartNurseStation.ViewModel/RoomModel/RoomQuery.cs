using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.RoomModel
{
    public class RoomQuery : ISearchModel
    {
        public string? RoomNO { get; set; }
        public Guid DepartmentId { get; set; }

        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(RoomNO)}={RoomNO}";
        }
    }
}
