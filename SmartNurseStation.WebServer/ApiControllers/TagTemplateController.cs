using SmartNurseStation.IGrains.TagCard;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class TagTemplateController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public TagTemplateController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("select/items")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetList()
    {
        var templateStateLessGrain = _clusterClient.GetGrain<ITemplateStateLessGrain>(0);
        var list = await templateStateLessGrain.GetListAsync();

        var res = list.Select(x => new SelectItem<Guid> { Name = x.TemplateName, Value = x.TemplateId }).ToList();

        return new ResponseModel<List<SelectItem<Guid>>>(res);
    }
}
