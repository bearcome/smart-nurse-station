using NLog;
using Orleans;

namespace SmartNurseStation.SiloHost
{

    public class ExceptionConversionFilter : IIncomingGrainCallFilter
    {
        private readonly ILogger _logger;
        public ExceptionConversionFilter()
        {
            _logger = LogManager.GetCurrentClassLogger();
        }

        public async Task Invoke(IIncomingGrainCallContext context)
        {

            try
            {
                await context.Invoke();
            }
            catch (Exception exc)
            {
                _logger.Error(exc);
                var type = exc.GetType();
                //context.Result = new JsonResult(exc.Message);
                throw new Exception(type.FullName);
            }
        }
    }
}
