using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 患者 住院者
    /// </summary>
    [Table("patient")]
    public class Patient
    {
        [Key]
        [Column("patient_id", TypeName = "varchar(36)")]
        [Display(Name = "患者id")]
        public Guid PatientId { get; set; }

        [Column("patient_name", TypeName = "varchar(50)")]
        [Display(Name = "姓名")]
        public string PatientName { get; set; }

        [Column("his_patient_no", TypeName = "varchar(50)")]
        [Display(Name = "住院号")]
        public string? HisPatientNO { get; set; }

        [Column("encounter", TypeName = "varchar(200)")]
        [Display(Name = "诊断")]
        public string Encounter { get; set; }

        [Column("medical_insurance")]
        [Display(Name = "医保")]
        public MedicalInsuranceEnum MedicalInsurance { get; set; }

        [Column("care_level")]
        [EnumDataType(typeof(CareLevelEnum))]
        [Display(Name = "护理级别")]
        public CareLevelEnum CareLevel { get; set; }
        [Column("gender")]
        [EnumDataType(typeof(GenderEnum))]
        [Display(Name = "性别")]
        public GenderEnum Gender { get; set; }
        [Column("birthday", TypeName = "date")]
        public DateTime? Birthday { get; set; }
        [Column("in_hospital_date", TypeName = "date")]
        [Display(Name = "住院日期")]
        public DateTime InHospitalDate { get; set; }

#warning 年龄单位？？？
        [Column("age")]
        [Display(Name = "年龄")]
        public int Age { get; set; }

        [Column("bed_id", TypeName = "varchar(36)")]
        [GuidNotEmpty]
        public Guid BedId { get; set; }
        [Column("department_id", TypeName = "varchar(36)")]
        public Guid DepartmentId { get; set; }
        [Column("patient_state")]
        [EnumDataType(typeof(PatientStateEnum))]
        public PatientStateEnum PatientState { get; set; }
        /// <summary>
        /// 过敏史
        /// </summary>
        [Column("allergy", TypeName = "varchar(100)")]
        [Display(Name = "过敏史")]
        public string? Allergy { get; set; }

        /// <summary>
        /// 主管医师
        /// </summary>
        [Column("main_doctor", TypeName = "varchar(36)")]
        [Display(Name = "主治医师")]
        public string? MainDoctor { get; set; }
        /// <summary>
        /// 责任护士
        /// </summary>
        [Column("main_nurse", TypeName = "varchar(36)")]
        [Display(Name = "责任护士")]
        public string? MainNurse { get; set; }
        /// <summary>
        /// 护理注意事项  "," 分割
        /// </summary>
        [Column("nursing_tags", TypeName = "varchar(200)")]
        [Display(Name = "护理注意事项")]
        public string? NursingTags { get; set; }
        /// <summary>
        /// 饮食注意事项  "、" 分割
        /// </summary>
        [Column("diet_tags", TypeName = "varchar(200)")]
        [Display(Name = "饮食注意事项")]
        public string? DietTags { get; set; }

        //用于 生成img时 布局站位用
        [NotMapped]
        public string? PlaceHolder { get; set; }
    }
}
