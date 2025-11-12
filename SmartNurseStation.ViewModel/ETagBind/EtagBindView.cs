using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.ETagBind;
public class EtagBindView
{
    [Display(Name = "屏Id")]
    public string ETagId { get; set; }


    [Display(Name = "名称")]
    public string ETagName { get; set; }

    [Display(Name = "基站名称")]
    public string EStationId { get; set; }


    [Display(Name = "型号")]
    public LabelModleEnum ETagModle { get; set; }

    [DefSort(Asc = true)]
    public Guid EtagBindRelId { get; set; }


    /// <summary>
    /// 绑定关系Id  床位（床头、床尾） 门口
    /// </summary>
    [Display(Name = "绑定目标")]

    public Guid BindTargetId { get; set; }

    [Display(Name = "模板")]
    public Guid TemplateId { get; set; }


    [Display(Name = "类型")]
    public EtagTypeEnum EtagType { get; set; }
}