namespace SmartNurseStation.ViewModel.InfusionPump.Model
{
    public class PumpCommand
    {
        public byte PumpId { get; set; }

        public PumpCommandEnum Command { get; set; }
    }
}
