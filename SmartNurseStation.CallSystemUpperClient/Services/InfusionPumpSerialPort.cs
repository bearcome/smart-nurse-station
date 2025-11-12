using System.IO.Ports;
using Microsoft.Extensions.Options;
using NLog;
using SmartNurseStation.Client.Model;

namespace  SmartNurseStation.Client.Services;

public class InfusionPumpSerialPort : IDisposable
{

    private SerialPort _serialPort;
    private readonly IOptions<PumpHubOptions> _pumpHubOptions;
    private readonly ILogger _logger;
    private bool _disposedValue;

    public InfusionPumpSerialPort(IOptions<PumpHubOptions> pumpHubOptions)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _pumpHubOptions = pumpHubOptions;

    }

    public void Connect()
    {
        _serialPort = new SerialPort(_pumpHubOptions.Value.PortName, _pumpHubOptions.Value.BaudRate);
        _serialPort.Open();
    }
    public void RegistDataReceived(Action<byte[]> dataReciviedFunc)
    {
        _serialPort.DataReceived += (sender, e) =>
        {
            if (_serialPort.BytesToRead > 0)
            {
                var data = new byte[_serialPort.BytesToRead];
                _serialPort.Read(data, 0, data.Length);
                _logger.Trace($"DataReceived\t{string.Join(" ", data.Select(o => o.ToString("X")))}");
                dataReciviedFunc(data);
            }
            else
            {
                _logger.Error("_serialPort.BytesToRead <= 0");
            }
        };

        
    }


    public void Send(byte[] order)
    {
        _serialPort.Write(order, 0, order.Length);
        _logger.Info($"Send\t{string.Join(" ", order.Select(o => o.ToString("X")))}");
    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                _serialPort.Dispose();
            }

            _disposedValue = true;
        }
    }



    public void Dispose()
    {
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}

