using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 
    /// </summary>
    [Table("patient_temperature")]
    public class PatientTemperature
    {
        [Key]
        [Column("patient_temperature_id", TypeName = "varchar(36)")]
        public Guid PatientTemperatureId { get; set; }

        /// <summary>
        ///  床位 同时也是 呼叫编号
        /// </summary>
        [Column("patient_id", TypeName = "varchar(36)")]
        [Display(Name = "病人Id")]
        public Guid PatientId { get; set; }

        [Column("temperature_val")]
        [Display(Name = "温度值")]
        public double Temperature { get; set; }


        [Column("measure_time")]
        [Display(Name = "测量时间")]
        public DateTime MeasureTime { get; set; }

    }
}
