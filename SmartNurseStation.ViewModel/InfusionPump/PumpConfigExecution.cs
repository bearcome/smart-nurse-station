using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.ViewModel.InfusionPump;

public class PumpConfigExecution
{
    public Action<InfusionPumpStatus, InfusionPumpStatus> UpdateAction { get; set; }
    public InfusionPumpStatus InfusionPumpStatusArg { get; set; }
    public CommandStatusEnum CommandStatus { get; set; }
}

public enum CommandStatusEnum : byte
{
    [Display(Name = "已生成")]
    Generated = 0x00,
    [Display(Name = "已下发")]
    Sended = 0x01,
    [Display(Name = "已反馈确认")]
    Confirmed = 0x02
}