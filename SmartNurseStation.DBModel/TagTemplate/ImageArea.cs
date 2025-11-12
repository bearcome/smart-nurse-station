namespace SmartNurseStation.DBModel.TagTemplate;

/// <summary>
///  图片
/// </summary>
[Table("image_area")]
public class ImageArea: TemplateArea
{
    [Required]
    public string Path { get; set; }
}