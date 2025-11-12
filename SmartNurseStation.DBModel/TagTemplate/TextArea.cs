namespace SmartNurseStation.DBModel.TagTemplate;

/// <summary>
///  标牌
/// </summary>
[Table("text_area")]
public class TextArea: TemplateArea
{
    [Column("margin")]
    public int Margin { get; set; }
    [Column("fontsize")]
    public int FontSize { get; set; }
    [Column("is_font_bold")]
    public bool IsFontBold { get; set; }
    [Column("is_show_label")]
    public bool IsShowLabel { get; set; }
    [Column("def_text_val")]
    public string? DefValue { get; set; }

}