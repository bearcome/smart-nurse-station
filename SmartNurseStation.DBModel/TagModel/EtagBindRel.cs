using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel.TagModel;
/// <summary>
///  标牌绑定关系（床头、床尾、门口）
/// </summary>
[Table("etag_bind_rel")]
public class EtagBindRel
{
    [Key]
    [Column("etag_bind_id", TypeName = "varchar(36)")]
    public Guid EtagBindRelId { get; set; }

    [DefSort(Asc = true)]
    [Column("etag_id", TypeName = "varchar(50)")]
    [Display(Name = "墨水屏Id")]
    [Required]
    public string ETagId { get; set; }

    [Column("estation_id", TypeName = "varchar(36)")]
    [Display(Name = "基站Id")]
    [Required]
    public string EStationId { get; set; }

    /// <summary>
    /// 绑定关系Id  床位（床头、床尾） 门口
    /// </summary>
    [Column("bind_target_id", TypeName = "varchar(36)")]
    [GuidNotEmpty]
    [Required]
    public Guid BindTargetId { get; set; }

    [Column("template_id", TypeName = "varchar(36)")]
    [Required]
    public Guid TemplateId { get; set; }



    [Display(Name = "类型")]
    [Column("etag_type")]
    [EnumDataType(typeof(EtagTypeEnum))]
    public EtagTypeEnum EtagTypeEnum { get; set; }



}