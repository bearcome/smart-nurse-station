using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.Patient
{
    public class PatientEdit
    {
        public Guid PatientId { get; set; }

        [Display(Name = "姓名")]
        public string PatientName { get; set; }

        [Display(Name = "住院号")]
        public string? HisPatientNO { get; set; }
        [Display(Name = "诊断")]
        [Required]
        public string Encounter { get; set; }

        [Display(Name = "医保")]
        [EnumDataType(typeof(MedicalInsuranceEnum))]
        public MedicalInsuranceEnum MedicalInsurance { get; set; }

        [EnumDataType(typeof(CareLevelEnum))]
        [Display(Name = "护理级别")]
        public CareLevelEnum CareLevel { get; set; }

        [EnumDataType(typeof(GenderEnum))]
        [Display(Name = "性别")]
        public GenderEnum Gender { get; set; }

        [Display(Name = "出生日期")]
        public DateTime? Birthday { get; set; }
        [Display(Name = "住院日期")]
        public DateTime InHospitalDate { get; set; }
        [Display(Name = "年龄")]
        public int Age { get; set; }

        [GuidNotEmpty]
        public Guid BedId { get; set; }
        public Guid DepartmentId { get; set; }
        [EnumDataType(typeof(PatientStateEnum))]
        public PatientStateEnum PatientState { get; set; }
        /// <summary>
        /// 过敏史
        /// </summary>
        [Display(Name = "过敏史")]
        public string? Allergy { get; set; }

        /// <summary>
        /// 主管医师
        /// </summary>
        [Display(Name = "主治医师")]
        public string? MainDoctor { get; set; }
        /// <summary>
        /// 责任护士
        /// </summary>
        [Display(Name = "责任护士")]
        public string? MainNurse { get; set; }
        /// <summary>
        /// 护理注意事项  "," 分割
        /// </summary>
        [Display(Name = "护理注意事项")]
        public string? NursingTags { get; set; }
        /// <summary>
        /// 饮食注意事项  "、" 分割
        /// </summary>
        [Display(Name = "饮食注意事项")]
        public string? DietTags { get; set; }

    }
}
