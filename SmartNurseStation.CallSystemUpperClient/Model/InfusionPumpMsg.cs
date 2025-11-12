namespace SmartNurseStation.Client.Model;

public class InfusionPumpMsg
{
    public Guid DepartmentId { get; set; }

    public byte[] Data { get; set; }
}