using NLog;
using Orleans;

namespace OrleansExtension.Filters;


public class OutgoingGrainCallFilter : IOutgoingGrainCallFilter
{
    private readonly NLog.ILogger _logger;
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