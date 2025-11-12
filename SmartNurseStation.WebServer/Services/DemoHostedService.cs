namespace SmartNurseStation.WebServer.Services
{
    /// <summary>
    /// 演示版启动该服务
    /// 限制服务运行时间
    /// </summary>
    public class DemoHostedService:IHostedService
    {
        private readonly IHost _host;

        public DemoHostedService(IHost host)
        {
            _host = host;
        }
        

        public Task StartAsync(CancellationToken cancellationToken)
        {
            _ = StartCountDownAsync();
            return Task.CompletedTask;
        }
        public Task StopAsync(CancellationToken cancellationToken)
        {
            return Task.CompletedTask;
        }

        private async Task StartCountDownAsync()
        {
            int days = 10;
            await Task.Delay(days * 24 * 60 * 60 * 1000);
            await _host.StopAsync();
        }
    }
}
