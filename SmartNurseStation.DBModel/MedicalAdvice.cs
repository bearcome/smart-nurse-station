using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 医嘱
    /// </summary>
    [Table("medical_advice")]
    public class MedicalAdvice
    {
        [Key]
        [Column("medical_advice_id", TypeName = "varchar(36)")]
        public Guid MedicalAdviceId { get; set; }

        [Column("patient_id", TypeName = "varchar(36)")]
        public Guid PatientId { get; set; }
        [Column("create_time")]
        public DateTime CreateTime { get; set; }
        [Column("advice_content")]
        public string AdviceContent { get; set; }
    }
}
