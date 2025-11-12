namespace SmartNurseStation.DBModel;

/// <summary>
/// 护士负责的床位
/// </summary>
[Table("nurse_duty")]
public class NurseDuty
{
    [Key]
    [Column("nurse_duty_id", TypeName = "varchar(36)")]
    public Guid NurseDutyId { get; set; }

    [Column("nurse_id", TypeName = "varchar(36)")]
    public Guid NurseId { get; set; }

    [Column("bed_id", TypeName = "varchar(36)")]
    public Guid BedId { get; set; }

}