using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.DBModel.TagModel;
/// <summary>
///  标牌
/// </summary>
[Table("estation")]
public class EStation
{
    [Key]
    [Column("etag_id", TypeName = "varchar(36)")]
    [Display(Name = "基站序列号")]
    public string EStationId { get; set; }

    [DefSort(Asc = true)]
    [Display(Name = "单位代码")]
    [Column("shopcode", TypeName = "varchar(36)")]
    public string Shopcode { get; set; }

    [Display(Name = "基站名称")]
    [Column("station_name", TypeName = "varchar(50)")]
    public string StationName { get; set; }

}