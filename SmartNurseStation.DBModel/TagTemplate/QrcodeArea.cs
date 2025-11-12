namespace SmartNurseStation.DBModel.TagTemplate;

/// <summary>
///  二维码
/// </summary>
[Table("qrcode_area")]
public class QrcodeArea: TemplateArea
{
    public int PixelsPerModule { get; set; } = 5;
}