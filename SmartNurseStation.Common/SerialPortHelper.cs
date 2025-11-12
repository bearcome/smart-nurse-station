using System.IO.Ports;
using NLog;

namespace SmartNurseStation.Common
{
    //public class SerialPortHelper
    //{
    //    private readonly ILogger _logger;
    //    private readonly SerialPort _serialPort;
    //    public SerialPortHelper(SerialPortOption serialPortOption)
    //    {
    //        _serialPort = new SerialPort(serialPortOption.PortName, serialPortOption.BaudRate, Parity.None);
    //        _serialPort.Open();
    //    }

    //    protected void DataReceived(Action<object, SerialDataReceivedEventArgs> action)
    //    {
    //        _serialPort.DataReceived += (sender, e) =>
    //        {
    //            int nRead = _serialPort.BytesToRead;
    //            if (nRead > 0)
    //            {
    //                byte[] data = new byte[nRead];
    //                _serialPort.Read(data, 0, nRead);
    //                action(sender, e);
    //            }
    //        };
    //    }

    //}

    //public class SerialPortOption
    //{
    //    public string PortName { get; set; }
    //    public int BaudRate { get; set; }
    //}
}
