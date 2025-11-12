namespace SmartNurseStation.DBModel;
/// <summary>
/// 用户组 - 床位关系
/// </summary>
[Table("group_bed")]
public class GroupBed
{
    [Key]
    [Column("group_bed_id", TypeName = "varchar(36)")]
    public Guid GroupBedId { get; set; }

    [Column("group_id", TypeName = "varchar(36)")]
    public Guid GroupId { get; set; }

    [Column("bed_id", TypeName = "varchar(36)")]
    public Guid BedId { get; set; }

}
