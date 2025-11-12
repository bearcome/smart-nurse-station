using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.DBModel;
/// <summary>
/// 分组
/// </summary>
[Table("group")]
public class Group
{
    [Key]
    [Column("group_id", TypeName = "varchar(36)")]
    public Guid GroupId { get; set; }

    [Column("group_name")]
    [MaxLength(50)]
    [Required]
    [DefSort(Asc =true)]
    [Display(Name ="分组名称")]
    public string GroupName { get; set; }

    [Column("deptment_id", TypeName = "varchar(36)")]
    public Guid DepartmentId { get; set; }
    [Display(Name = "备注")]
    [Column("group_description")]
    public string? Description { get; set; }

}
