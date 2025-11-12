using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.DBModel.TagTemplate;

/// <summary>
///  标牌
/// </summary>
[Table("enumable_text_area")]
public class EnumableTextArea : TemplateArea
{
    [Column("margin")]
    public int Margin { get; set; }
    [Column("fontsize")]
    public int FontSize { get; set; }
    [Column("is_font_bold")]
    public bool IsFontBold { get; set; }
    [Column("enumable_value_index")]
    public int EnumabelValueIndex { get; set; }
}