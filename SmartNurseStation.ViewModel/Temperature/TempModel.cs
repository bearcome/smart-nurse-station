namespace SmartNurseStation.ViewModel.Temperature
{
    public class TempModel
    {
        public Guid PatientId { get; set; }

        public double Temperature { get; set; }
        public Guid ScopeId { get; set; }
    }
}
