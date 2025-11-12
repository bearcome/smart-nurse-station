namespace SmartNurseStation.DBModel;
/// <summary>
/// 输液阈值  可设置多个 每次低于阈值时 语音播报一次
/// </summary>
[Table("infusion_pump_threshold")]
public class InfusionPumpThreshold
{
    [Key]
    [Column("infusion_pump_threshold_id", TypeName = "varchar(36)")]
    public Guid InfusionThresholdId { get; set; }

    /// <summary>
    /// 
    /// </summary>
    [Column("threshold")]
    [Display(Name = "阈值(ml)")]
    public int WeightThreshold { get; set; }
}