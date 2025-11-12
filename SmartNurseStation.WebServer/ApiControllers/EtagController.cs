using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.Grains.TagCard;
using SmartNurseStation.IGrains.TagCard;
using SmartNurseStation.ViewModel.ETagBind;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class EtagController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public EtagController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("list")]
    public async Task<ResponseModel<List<Etag>>> GetList()
    {
        var etagStateLessGrain = _clusterClient.GetGrain<IEtagStateLessGrain>(0);
        return new ResponseModel<List<Etag>>(await etagStateLessGrain.GetListAuthAsync());
    }

    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<Etag>>> GetPageList([FromQuery] PageQuery pageQuery)
    {
        var etagStateLessGrain = _clusterClient.GetGrain<IEtagStateLessGrain>(0);
        return new ResponseModel<PageList<Etag>>(await etagStateLessGrain.GetPageListAuthAsync(pageQuery));
    }

    [HttpGet("bind/page/list")]
    public async Task<ResponseModel<PageList<EtagBindView>>> GetBindPageList([FromQuery] PageQuery pageQuery)
    {
        var etagBindStateLessGrain = _clusterClient.GetGrain<IEtagBindRelStateLessGrain>(0);
        return new ResponseModel<PageList<EtagBindView>>(await etagBindStateLessGrain.GetPageListAuth(pageQuery));
    }


    [HttpPost]
    public async Task<ResponseModel> Add([FromBody] Etag etag)
    {
        etag.DepartmentId = this.GetUserStatus()!.DeptId;
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Etag>>(0);
        await batchGrain.ExecuteAddState(etag);
        return ResponseModel.Ok;
    }

    [HttpPost("bind")]
    public async Task<ResponseModel> Bind([FromBody] EtagBindRel etagBindRel)
    {
        var batchGrain = _clusterClient.GetGrain<IBatchGrain<EtagBindRel>>(0);
        await batchGrain.ExecuteAddState(etagBindRel);
        return ResponseModel.Ok;
    }


    [HttpGet("{etagId}")]
    public async Task<ResponseModel<Etag>> GetEtag(string etagId)
    {
        var etagGrain = _clusterClient.GetGrain<IEtagGrain>(etagId);
        var etag = await etagGrain.GetState();
        return new ResponseModel<Etag>(etag);
    }

    [HttpPut]
    public async Task<ResponseModel> UpdateEtag([FromBody] Etag etag)
    {
       
        var etagGrain = _clusterClient.GetGrain<IEtagGrain>(etag.ETagId);
        await etagGrain.UpdateState(etag);

        return ResponseModel.Ok;
    }

    [HttpDelete("{etagId}")]
    public async Task<ResponseModel> DeleteEtag(string etagId)
    {
        var etagGrain = _clusterClient.GetGrain<IEtagGrain>(etagId);
        await etagGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }

    [HttpDelete("bind/{etagBindId}/{etagType}")]
    public async Task<ResponseModel> DeleteEtag(Guid etagBindId, EtagTypeEnum etagType)
    {
        IEtagBindRelGrain? etagGrain = null;
        switch (etagType)
        {
            case EtagTypeEnum.BedSide:
                etagGrain = _clusterClient.GetGrain<IEtagBindRelGrain>(etagBindId,typeof(BedSideEtagBindRelGrain).FullName);
                break;
            case EtagTypeEnum.BedTail:
                etagGrain = _clusterClient.GetGrain<IEtagBindRelGrain>(etagBindId, typeof(BedTailEtagBindRelGrain).FullName);
                break;
            case EtagTypeEnum.Room:
                etagGrain = _clusterClient.GetGrain<IEtagBindRelGrain>(etagBindId, typeof(RoomEtagBindRelGrain).FullName);
                break;
        }
        if (etagGrain == null)
            return ResponseModel.ArgsInvalid;
      
        await etagGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }
}
