using NLog;
using Orleans;

namespace SmartNurseStation.SiloHost
{
    public class OutgoingGrainCallFilter : IOutgoingGrainCallFilter
    {
        private readonly ILogger _logger;
        public OutgoingGrainCallFilter()
        {
            _logger = LogManager.GetCurrentClassLogger();
        }

        public async Task Invoke(IOutgoingGrainCallContext context)
        {
            try
            {
                await context.Invoke();
            }
            catch (Exception e)
            {
                _logger.Error(e);
            }
        }
    }
}
