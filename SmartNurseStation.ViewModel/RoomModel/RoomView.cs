using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.RoomModel
{
    public class RoomView
    {
        public Guid RoomId { get; set; }
        [DefSort]
        [Display(Name = "病房号")]
        public string RoomNO { get; set; }
        public Guid DepartmentId { get; set; }
        [Display(Name = "科室")]
        public string DepartmentName { get; set; }
    }
}
