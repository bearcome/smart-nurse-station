using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.InfusionPump;
public class PumpBind
{
    [GuidNotEmpty]
    public Guid PatientId { get; set; }
    [GuidNotEmpty]
    public Guid InfusionPumpId { get; set; }
    [Range(1,255)]
    public byte PumpNetId { get; set; }
}