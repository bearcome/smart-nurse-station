using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.PatientCard
{
    public class PatientCard
    {
        public Guid PatientId { get; set; }
        public string PatientName { get; set; }
        public GenderEnum Gender { get; set; }
        public CareLevelEnum CareLevel { get; set; }
        public int PatientAge { get; set; }
        public MedicalInsuranceEnum MedicalInsurance { get; set; }
        public string BedNO { get; set; }
        public int CallNO { get; set; }
        public string Encounter { get; set; }
        public string? MedicalAdvice { get; set; }
        public Guid DepartmentId { get; set; }

        public DateTime InHospitalDate { get; set; }

        public double? Temperature { get; set; }
    }
}
