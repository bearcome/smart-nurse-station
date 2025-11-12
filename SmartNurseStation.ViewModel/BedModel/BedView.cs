using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.BedModel
{
    public class BedView
    {
        public Guid BedId { get; set; }
        [DefSort(Asc =true)]
        [Display(Name = "床位号")]
        public string BedNO { get; set; }
        [Display(Name = "病房")]
        public string RoomNO { get; set; }
        public Guid DepartmentId { get; set; }
    }
}
