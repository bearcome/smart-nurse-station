namespace SmartNurseStation.Grains.InfusionPump;
/// <summary>
/// 缓存要下发给集线器的指令
/// </summary>
public class InfusionPumpHubGrain : BaseGrain, IInfusionPumpHubGrain
{
    public const int DefaultDurationMs = InfusionPumpGrain.DefaultDurationMs;

    List<byte[]> OrderList = new List<byte[]>();

    public Task Push(byte[] data)
    {

        OrderList.Add(data);
        Task.Factory.StartNew(async () => await Expire(data)).Unwrap();

        return Task.CompletedTask;
    }
    public Task<bool> HasData()
    {
        return Task.FromResult(OrderList.Any());
    }
    public Task<byte[]?> Dequeue()
    {
        var order = OrderList.FirstOrDefault();
        if (order != null)
        {
            OrderList.Remove(order);
        }
        return Task.FromResult(order);
    }

    private async Task Expire(byte[] order)
    {
        await Task.Delay(DefaultDurationMs);
        OrderList.Remove(order);
    }

}