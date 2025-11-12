using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel.TagTemplate;
public abstract class TemplateArea
{
    [Key]
    [Column("template_area_id")]
    public Guid TemplateAreaId { get; set; }
   
    [Column("template_id", TypeName = "varchar(36)")]
    public Guid TemplateId { get; set; }
    [Required]
    [Column("item_key")]
    public string ItemKey { get; set; }
    [Column("position_x")]
    public int PositionX { get; set; }
    [Column("position_y")]
    public int PositionY { get; set; }
    [Column("width")]
    public int Width { get; set; }
    [Column("height")]
    public int Height { get; set; }
    [Column("background_color")]
    [EnumDataType(typeof(TagColorEnum))]
    public TagColorEnum BackgroundColor { get; set; }
    [Column("foreground_color")]
    [EnumDataType(typeof(TagColorEnum))]
    public TagColorEnum ForegroundColor { get; set; }
    /// <summary>
    /// 上 左 下 右 0b1111
    /// </summary>
    [Column("border")]
    public byte Border { get; set; }
    [Column("border_color")]
    [EnumDataType(typeof(TagColorEnum))]
    public TagColorEnum BorderColor { get; set; }
    [Column("sort")]
    public int Sort { get; set; }
}