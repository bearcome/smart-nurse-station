using Microsoft.EntityFrameworkCore.Metadata.Internal;

namespace SmartNurseStation.DBModel;

/// <summary>
/// 输液泵
/// </summary>
[Table("infusion_pump")]
[Index(nameof(NetId), IsUnique = true)]
public class InfusionPump
{
    [Key]
    [Column("infusion_pump_id", TypeName = "varchar(36)")]
    public Guid InfusionPumpId { get; set; }

    /// <summary>
    /// 别名
    /// </summary>
    [Column("pump_netid")]
    [Range(1, 254)]
    public byte NetId { get; set; }

    /// <summary>
    /// 别名
    /// </summary>
    [Column("pump_name")]
    [Required]
    public string PumpName { get; set; }

    [Required]
    [Column("department_id", TypeName = "varchar(36)")]
    public Guid DepartmentId { get; set; }

    [Column("pump_model")]
    [EnumDataType(typeof(PumpModelEnum))]
    public PumpModelEnum PumpModel { get; set; }
}


public enum PumpModelEnum
{
#warning 待补充

    Pump900 = 0x90,
    Pump901 = 0x91,
    Pump902 = 0x92,
}