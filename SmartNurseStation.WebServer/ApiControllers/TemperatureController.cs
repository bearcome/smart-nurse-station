using SmartNurseStation.ViewModel.Temperature;

namespace SmartNurseStation.WebServer.ApiControllers;

[AllowAnonymous]
[ApiController]
[Route("api/[controller]")]
public class TemperatureController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;
    private readonly PatientService _patientService;

    public TemperatureController(IClusterClient clusterClient, PatientService patientService)
    {
        _clusterClient = clusterClient;
        _patientService = patientService;
        _logger = LogManager.GetCurrentClassLogger();
    }


    [HttpPost]
    public async Task<ResponseModel> SubmitTemperature([FromBody] TempModel tempModel)
    {
        var patientTemperatureGrain = _clusterClient.GetGrain<IPatientTemperatureGrain>(tempModel.PatientId);
        var model = new PatientTemperature
        {
            PatientTemperatureId = Guid.NewGuid(),
            Temperature = tempModel.Temperature,
            MeasureTime = DateTime.Now,
            PatientId = tempModel.PatientId
        };
        await patientTemperatureGrain.SetState(model);
        await _patientService.PublishPatientCard(tempModel.PatientId);
        return ResponseModel.Ok;
    }
}
