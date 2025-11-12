using OrleansExtension;
using SmartNurseStation.ViewModel.InfusionPump;
using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class InfusionPumpController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;
    private readonly InfusionPumpService _infusionPumpService;

    public InfusionPumpController( IClusterClient clusterClient, InfusionPumpService infusionPumpService)
    {
        _clusterClient = clusterClient;
        _infusionPumpService = infusionPumpService;
        _logger = LogManager.GetCurrentClassLogger();
    }

    [HttpPost]
    public async Task<ResponseModel> Post([FromBody]InfusionPump pump)
    {
        var infusionPumpStatelessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var exist = await infusionPumpStatelessGrain.ExistPumpId(pump.NetId);
        if (exist)
            return ResponseModel.ResourceAlreadyExist;

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<InfusionPump>>(0);
        await batchGrain.ExecuteAddState(pump);
        return ResponseModel.Ok;
    }

    [HttpGet("{pumpId}")]
    public async Task<ResponseModel<InfusionPump?>> GetInfusionPump(Guid pumpId)
    {
        var infusionPumpStateLessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var infusionPump = await infusionPumpStateLessGrain.FindAsync(pumpId);
        return new ResponseModel<InfusionPump?>(infusionPump);
    }

    [HttpPost("config/{pumpId}/{flag}")]
    public async Task<ResponseModel> Config(byte pumpId,byte flag, [FromBody] InfusionPumpStatus infusionPumpStatus)
    {

        await _infusionPumpService.PushConfig(pumpId,this.GetUserStatus()!.DeptId, flag, infusionPumpStatus);
        return ResponseModel.Ok;
    }

    [HttpPost("command")]
    public async Task<ResponseModel> Command([FromBody] PumpCommand command)
    {

        await _infusionPumpService.PushCommand(this.GetUserStatus()!.DeptId,command);
        return ResponseModel.Ok;
    }


    [HttpGet("list")]
    public async Task<ResponseModel<List<PumpView>>> GetPumpList()
    {
        var userStatus = this.GetUserStatus();

        var deptStateLessGrain = _clusterClient.GetGrain<IDepartmentStateLessGrain>(0);
        var deptList = await deptStateLessGrain.GetCurrentTree(userStatus!.DeptId);

        var pumpStateLessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var list = await pumpStateLessGrain.GetListWithDefBed();

        var query = from pump in list
                    join dept in deptList on pump.DepartmentId equals dept.DepartmentId
                    select new PumpView
                    {
                        DepartmentId = dept.DepartmentId,
                        DepartmentName = dept.DeptmentName,
                        InfusionPumpId = pump.InfusionPumpId,
                        NetId = pump.NetId,
                        PumpName = pump.PumpName,
                        BedNo = pump.BedNo
                    };
        
        return new ResponseModel<List<PumpView>>(query.OrderBy(o=>o.NetId).ToList());
    }


    [HttpDelete("{pumpId}")]
    public async Task<ResponseModel> DeletePump(Guid pumpId)
    {
        var infusionPumpStateLessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var pump = await infusionPumpStateLessGrain.FindAsync(pumpId);
        if (pump != null)
        {

            var pumpGrain = _clusterClient.GetGrain<IInfusionPumpGrain>(pump.NetId, this.GetUserStatus()!.DeptId);
            await pumpGrain.DeleteDeactivate();

            var pumpBedGrain = _clusterClient.GetGrain<IBedInfusionPumpDefGrain>(pump.InfusionPumpId);
            await pumpBedGrain.DeleteDeactivate();
        }

        return ResponseModel.Ok;
    }

    [HttpGet("select/list")]
    public async Task<ResponseModel<List<InfusionPump>>> GetSelectItems()
    {
        var userStatus = this.GetUserStatus();
        

        var pumpStateLessGrain = _clusterClient.GetGrain<IInfusionPumpStateLessGrain>(0);
        var list = await pumpStateLessGrain.GetFreePumpList(userStatus!.DeptId);
        return new ResponseModel<List<InfusionPump>>(list);
    }


    [HttpPost("bind")]
    public async Task<ResponseModel> BindPump([FromBody] PumpBind pumpBind)
    {
        await _infusionPumpService.BindPump(this.GetUserStatus()!.DeptId,pumpBind);
        return ResponseModel.Ok;
    }

    [HttpPost("bind/bed")]
    public async Task<ResponseModel> BindBed([FromBody] BedInfusionPumpDef pumpBed)
    {
       
        //解除旧关系
        var pumpBedStatelessGrain = _clusterClient.GetGrain<IBedInfusionPumpDefStateLessGrain>(0);
        var bedPump = await pumpBedStatelessGrain.GetBedPumpByBedId(pumpBed.BedId);
        if (bedPump !=null)
        {
            var oldGrain = _clusterClient.GetGrain<IBedInfusionPumpDefGrain>(bedPump.InfusionPumpId);
            await oldGrain.DeleteDeactivate();
        }
        //创建新关系
        var pumpBedGrain = _clusterClient.GetGrain<IBedInfusionPumpDefGrain>(pumpBed.InfusionPumpId);
        await pumpBedGrain.UpdateState(pumpBed);

        return ResponseModel.Ok;

    }

    [HttpPost("unbind")]
    public async Task<ResponseModel> UnBindPump([FromBody] PumpBind pumpBind)
    {
        var patientInfusionPumpGrain = _clusterClient.GetGrain<IPatientInfusionPumpRelGrain>(pumpBind.InfusionPumpId);
        var rel = await patientInfusionPumpGrain.GetState();
        await patientInfusionPumpGrain.DeleteDeactivate();
        await _infusionPumpService.PublishByPatientId(rel.PatientId);
        var patientId = await _infusionPumpService.GetPatientByPumpId(rel.InfusionPumpId);
        if (patientId.HasValue)
        {
            await _infusionPumpService.PublishByPatientId(patientId.Value);
        }
        return ResponseModel.Ok;
    }
}
