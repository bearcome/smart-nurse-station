namespace SmartNurseStation.IGrains.InfusionPump
{
    public interface IInfusionPumpHubGrain : IGrainWithIntegerKey
    {
        Task<bool> HasData();

        Task Push(byte[] data);

        Task<byte[]?> Dequeue();
    }
}
