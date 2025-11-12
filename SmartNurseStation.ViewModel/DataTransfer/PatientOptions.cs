namespace SmartNurseStation.ViewModel.DataTransfer
{
    /// <summary>
    /// 配置his接口返回属性的名称
    /// </summary>
    public class PatientOptions
    {
        public string PatientName { get; set; }
        public string PatientNO { get; set; }
        public string Encounter { get; set; }
        public string MedicalInsurance { get; set; }
        public string CareLevel { get; set; }
        public string Gender { get; set; }
        public string Birthday { get; set; }
        public string InHospitalDate { get; set; }
        public string Age { get; set; }
        public string Allergy { get; set; }
        public string MainDoctor { get; set; }
        public string MainNurse { get; set; }
        public string NursingTags { get; set; }
        public string DietTags { get; set; }
    }
}
