using Microsoft.Extensions.DependencyInjection;
using NLog;
using Orleans;
using Orleans.Runtime;
using SmartNurseStation.DBUtility;
using SmartNurseStation.Grains.Message;
using SmartNurseStation.IGrains;

namespace SmartNurseStation.SiloHost
{
    public class SiloStartupTask : IStartupTask
    {
        private readonly IGrainFactory _grainFactory;
        private readonly SmartNStationContext _dbContext;
        private readonly ILogger _logger;
        private readonly IServiceProvider _serviceProvider;
        public SiloStartupTask(SmartNStationContext dbContext, IGrainFactory grainFactory, IServiceProvider serviceProvider)
        {
            _dbContext = dbContext;
            _grainFactory = grainFactory;
            _serviceProvider = serviceProvider;
            _logger = LogManager.GetCurrentClassLogger();
        }
        public async Task Execute(CancellationToken cancellationToken)
        {
            await _serviceProvider.GetService<CatLoraService>()!.ConnectAsync();
            
            _dbContext.Database.EnsureCreated();
            await Test();
        }

        public async Task Test()
        {

            var dog = _grainFactory.GetGrain<IDogGrain>(Guid.NewGuid());
            await dog.Wang();


            //var infusionPumpStateLessGrain = _grainFactory.GetGrain<IInfusionPumpStateLessGrain>(0);
            //var count = await infusionPumpStateLessGrain.GetCountAsync(o => o.NetId > 0);
            //_logger.Info(count);

            //await Task.Delay(10000);
            //var dataTransferGrain = _grainFactory.GetGrain<IDataTransferGrain>(0);
            //var res = await dataTransferGrain.QueryPatient(new ViewModel.Common.PageQuery { PageIndex=1, PageSize = 13, IsAsc = false });
            //_logger.Info(res.Items.Count);

            //var grain = _grainFactory.GetGrain<IPatientInfusionPumpRelGrain>(10);
            //await grain.GetState();
        }
    }
}
