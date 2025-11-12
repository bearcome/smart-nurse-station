using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel;
  /// <summary>
  /// 病人、设备 绑定关系
  /// </summary>
[Table("patient_influsion_pump_rel")]
public class PatientInfusionPumpRel
{
    /// <summary>
    /// Grain 使用该字段 作为主键
    /// </summary>
    [Key]
    [Column("infusion_pump_id", TypeName = "varchar(36)")]
    public Guid InfusionPumpId { get; set; }

    [Column("pump_net_id")]
    public byte PumpNetId { get; set; }

    [Column("patient_id", TypeName = "varchar(36)")]
    public Guid PatientId { get; set; }

}