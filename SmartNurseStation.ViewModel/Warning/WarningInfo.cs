namespace SmartNurseStation.ViewModel.Warning
{
    public class WarningInfo
    {
        public Guid PatientId { get; set; }
        public string BedNo { get; set; }
        public WarningScheme WarningScheme { get; set; }
    }
}
