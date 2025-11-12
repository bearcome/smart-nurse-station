using SmartNurseStation.IGrains.Notices;
using SmartNurseStation.ViewModel.Notices;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class NoticeController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public NoticeController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<NoticeView>>> GetPageList([FromQuery] PageQuery<NoticeQuery> pageQuery)
    {
        var noticeStateLessGrain = _clusterClient.GetGrain<INoticeStateLessGrain>(0);
        return new ResponseModel<PageList<NoticeView>>(await noticeStateLessGrain.GetPageList(pageQuery));
    }


    [HttpPost]
    public async Task<ResponseModel> AddNotice([FromBody] Notice notice)
    {

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Notice>>(0);
        await batchGrain.ExecuteAddState(notice);

        return ResponseModel.Ok;
    }


    [HttpGet("{noticeId}")]
    public async Task<ResponseModel<Notice>> GetLabel(Guid noticeId)
    {
        var noticeGrain = _clusterClient.GetGrain<INoticeGrain>(noticeId);
        var notice = await noticeGrain.GetState();
        return new ResponseModel<Notice>(notice);
    }


    [HttpPut]
    public async Task<ResponseModel> UpdateNotice([FromBody] Notice notice)
    {
        var noticeGrain = _clusterClient.GetGrain<INoticeGrain>(notice.NoticeId);
        await noticeGrain.UpdateState(notice);

        return ResponseModel.Ok;
    }



    [HttpDelete("{noticeId}")]
    public async Task<ResponseModel> DeleteNotice(Guid noticeId)
    {

        var noticeGrain = _clusterClient.GetGrain<INoticeGrain>(noticeId);
        await noticeGrain.DeleteDeactivate();

        return ResponseModel.Ok;
    }

}

