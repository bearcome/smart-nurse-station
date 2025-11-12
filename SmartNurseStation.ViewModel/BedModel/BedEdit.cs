namespace SmartNurseStation.ViewModel.BedModel
{
    public class BedEdit
    {
        [Required]
        public Guid BedId { get; set; }
        [Required]
        public string BedNO { get; set; }
        [Required]
        public Guid RoomId { get; set; }
    }
}
