using SmartNurseStation.ViewModel.RoomModel;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class RoomController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;

    public RoomController(IClusterClient clusterClient)
    {
        _clusterClient = clusterClient;
        _logger = LogManager.GetCurrentClassLogger();
    }

    /// <summary>
    /// 
    /// </summary>
    /// <returns></returns>
    [HttpGet("select/items")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetRoomItems()
    {
        var user = this.GetUserStatus();

        var roomStateLessGrain = _clusterClient.GetGrain<IRoomStateLessGrain>(0);
        var items = await roomStateLessGrain.GetRoomSelectItems();
        return new ResponseModel<List<SelectItem<Guid>>>(items);
    }


    [HttpGet("page/list")]
    public async Task<ResponseModel<PageList<RoomView>>> GetRoomPageList([FromQuery] PageQuery<RoomQuery> pageQuery)
    {
        var userStatus = this.GetUserStatus();
        pageQuery.SearchModel.DepartmentId = userStatus!.DeptId;

        var RoomStateLessGrain = _clusterClient.GetGrain<IRoomStateLessGrain>(0);
        return new ResponseModel<PageList<RoomView>>(await RoomStateLessGrain.GetRoomPageList(pageQuery));
    }

    [HttpGet("{roomId}")]
    public async Task<ResponseModel<RoomEdit>> GetBed(Guid roomId)
    {
        var roomGrain = _clusterClient.GetGrain<IRoomGrain>(roomId);
        var room = await roomGrain.GetState();
        return new ResponseModel<RoomEdit>(new RoomEdit { RoomId = room.RoomId, DepartmentId = room.DepartmentId, RoomNO = room.RoomNO });
    }

    [HttpPost]
    public async Task<ResponseModel> AddRoom([FromBody] RoomEdit RoomEdit)
    {
        var Room = new Room
        {
            RoomId = RoomEdit.RoomId,
            RoomNO = RoomEdit.RoomNO,
            DepartmentId = RoomEdit.DepartmentId
        };

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Room>>(0);
        await batchGrain.ExecuteAddState(Room);

        return ResponseModel.Ok;
    }

    [HttpPut]
    public async Task<ResponseModel> UpdateRoom([FromBody] RoomEdit RoomEdit)
    {
        var Room = new Room
        {
            RoomId = RoomEdit.RoomId,
            RoomNO = RoomEdit.RoomNO,
            DepartmentId = RoomEdit.DepartmentId
        };

        var RoomStateLessGrain = _clusterClient.GetGrain<IRoomGrain>(Room.RoomId);
        await RoomStateLessGrain.UpdateState(Room);

        return ResponseModel.Ok;
    }

    [HttpDelete("{roomId}")]
    public async Task<ResponseModel> DeleteRoom(Guid roomId)
    {
        var bedStateLessGrain = _clusterClient.GetGrain<IBedStateLessGrain>(0);
        var existBed = await bedStateLessGrain.ExistRoomBed(roomId);
        if (existBed)
            return new ResponseModel
            {
                StateCode = ResponseStateCode.ResourceAlreadyExist,
                Message = "该病房下设有床位，不能直接删除，请先删除相关床位!"
            };

        var roomGrain = _clusterClient.GetGrain<IRoomGrain>(roomId);
        await roomGrain.DeleteDeactivate();
        return ResponseModel.Ok;
    }
}

