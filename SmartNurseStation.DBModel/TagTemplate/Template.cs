using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel.TagTemplate;
[Table("template")]
public class Template
{
    [Key]
    [Column("template_id", TypeName = "varchar(36)")]
    public Guid TemplateId { get; set; }
    [Column("template_name", TypeName = "varchar(50)")]
    public string TemplateName { get; set; }
    [Column("template_width")]
    public int Width { get; set; }
    [Column("template_height")]
    public int Height { get; set; }
    [Column("template_direction")]
    [EnumDataType(typeof(TagDirectionEnum))]
    public TagDirectionEnum Direction { get; set; }

    [Column("background_url", TypeName = "varchar(200)")]
    public string? BackgroundImgUrl { get; set; }
    [Column("demo_url", TypeName = "varchar(200)")]
    public string? DemoUrl { get; set; }
}