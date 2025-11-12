namespace SmartNurseStation.Grains
{
    public class DogGrain : Grain, IDogGrain
    {
        private readonly ILogger _logger;
        public DogGrain()
        {
            _logger = LogManager.GetCurrentClassLogger();
        }

        public override void Participate(IGrainLifecycle lifecycle)
        {
            base.Participate(lifecycle);
            _ = lifecycle.Subscribe(GetType().FullName, GrainLifecycleStage.SetupState, async ct => await Init(GrainLifecycleStage.SetupState), async ct => await Stop(GrainLifecycleStage.SetupState));
            _ = lifecycle.Subscribe(GetType().FullName, 3000, async ct => await Init(3000), async ct => await Stop(3000));

            //
            //Init(1000)
            //Init(3000)
            //...
            //Destroy
            //Stop(3000)
            //Stop(1000)
        }

        private Task Init(int val)
        {
            _logger.Info($"----------------- SetupState Init {val}--------------------");
            return Task.CompletedTask;

        }

        private Task Stop(int val)
        {
            _logger.Info($"-----------------SetupState Stop {val}--------------------");
            return Task.CompletedTask;

        }
        public Task Wang()
        {
            _logger.Info("InfoInfoInfoInfoInfoInfoInfoInfoInfoInfoInfo");
            _logger.Error("ErrorErrorErrorErrorErrorErrorErrorErrorError");
            return Task.CompletedTask;
        }
    }
}
