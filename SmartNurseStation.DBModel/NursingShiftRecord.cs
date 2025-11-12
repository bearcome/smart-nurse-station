
using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.DBModel;

/// <summary>
/// 交班记录（手写板）
/// </summary>
[Table("shift_record")]
public class NursingShiftRecord
{
    [Key]
    [Column("shift_record_id", TypeName = "varchar(36)")]
    public Guid ShiftRecordId { get; set; }


    [Column("department_id", TypeName = "varchar(36)")]
    public Guid DepartmentId { get; set; }

    [Column("user_id", TypeName = "varchar(36)")]
    public Guid UserId { get; set; }
    /// <summary>
    ///  base64编码
    /// </summary>
    [Column("content_base64", TypeName = "longblob")]
    [Display(Name ="交班内容")]
    public string? Base64Content { get; set; }

    [Column("content_text")]
    [Display(Name = "交班内容")]
    public string? TextContent { get; set; }

    [Column("update_time")]
    [Display(Name = "更新时间")]
    [DefSort(Asc =false)]
    public DateTime UpdateTime { get; set; }


}