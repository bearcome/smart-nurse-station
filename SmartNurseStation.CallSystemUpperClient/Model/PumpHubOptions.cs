namespace SmartNurseStation.Client.Model;
public class PumpHubOptions
{
    public bool SwitchOn { get; set; }
    public string PortName { get; set; }
    public int BaudRate { get; set; }
    public int MsgIntervalMinutes { get; set; }
}