using SmartNurseStation.ViewModel.BarCode;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class PDAController : ControllerBase
{
    private readonly NLog.ILogger _logger;
    private readonly IClusterClient _clusterClient;
    public PDAController(IClusterClient clusterClient)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _clusterClient = clusterClient;
    }



   

}

