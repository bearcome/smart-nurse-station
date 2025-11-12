using System.Speech.Synthesis;

namespace SmartNurseStation.WebServer.Controllers;
#pragma warning disable CA1416 // 验证平台兼容性

[AllowAnonymous]
[Route("[controller]")]
public class AudioController : Controller
{

    private readonly NLog.ILogger _logger;
    private readonly IWebHostEnvironment _environment;

    public AudioController(IWebHostEnvironment environment)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _environment = environment;
    }

    [HttpGet("speech/{content}.wav")]
    public IActionResult GetAudio(string content)
    {

#warning  文件名中不能有特殊字符
        var path = $"{_environment.WebRootPath}/audioCaches/{content}.wav";
        var dir = Path.GetDirectoryName(path)!;
        if (!Directory.Exists(dir))
        {
            Directory.CreateDirectory(dir);
        }

        if (!System.IO.File.Exists(path))
        {
            using var ss = new SpeechSynthesizer();
            using var stream = new MemoryStream();
            ss.SetOutputToWaveFile(path);
            ss.Speak(content);
        }

        var fileStream = System.IO.File.Open(path, FileMode.Open);
        return File(fileStream, "application/octet-stream"); 
    }


}
