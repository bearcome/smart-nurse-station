namespace SmartNurseStation.DBModel;

/// <summary>
/// 输液泵默认绑定床位
/// </summary>
[Table("bed_influsion_pump_def")]
public class BedInfusionPumpDef
{
    /// <summary>
    /// Grain 使用该字段 作为主键
    /// </summary>
    [Key]
    [Column("infusion_pump_id")]
    public Guid InfusionPumpId { get; set; }

    [Column("pump_net_id")]
    public byte PumpNetId { get; set; }
    [Column("bed_id", TypeName = "varchar(36)")]
    public Guid BedId { get; set; }

}