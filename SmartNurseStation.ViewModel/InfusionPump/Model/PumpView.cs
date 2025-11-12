namespace SmartNurseStation.ViewModel.InfusionPump.Model;

public class PumpView
{
    public Guid InfusionPumpId { get; set; }
    [Display(Name = "网络Id")]
    public byte NetId { get; set; }

    [Display(Name = "别名")]
    public string PumpName { get; set; }

    [Display(Name = "默认床位")]
    public string BedNo { get; set; }

    public Guid DepartmentId { get; set; }

    [Display(Name = "科室")]
    public string DepartmentName { get; set; }
}