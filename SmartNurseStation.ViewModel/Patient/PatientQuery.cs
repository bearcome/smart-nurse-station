using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.Patient
{
    public class PatientQuery : ISearchModel
    {
        public string? PatientName { get; set; }
        public string? BedNO { get; set; }

        public string ToQueryString(string prefix)
        {
            return $"{prefix}{nameof(PatientName)}={PatientName}&{prefix}{nameof(BedNO)}={BedNO}";
        }
    }
}
