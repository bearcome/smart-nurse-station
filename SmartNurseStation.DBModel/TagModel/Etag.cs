using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel.TagModel;
/// <summary>
///  标牌
/// </summary>
[Table("etag")]
public class Etag
{
    [Key]
    [Column("etag_id", TypeName = "varchar(36)")]
    [Display(Name ="序列号")]
    public string ETagId { get; set; }

    [DefSort(Asc = true)]
    [Column("etag_name", TypeName = "varchar(50)")]
    [Display(Name = "名称")]
    public string ETagName { get; set; }




    [Display(Name = "型号")]
    [Column("etag_modle")]
    public LabelModleEnum ETagModle { get; set; }


    [Column("department_id", TypeName = "varchar(36)")]
    public Guid DepartmentId { get; set; }

}