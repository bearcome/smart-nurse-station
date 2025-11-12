using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.RoomModel
{
    public class RoomEdit
    {
        [GuidNotEmpty]
        public Guid RoomId { get; set; }
        [Required]
        public string RoomNO { get; set; }
        [GuidNotEmpty]
        public Guid DepartmentId { get; set; }
    }
}
