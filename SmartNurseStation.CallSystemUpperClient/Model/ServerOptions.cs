using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.Client.Model;

public class ServerOptions
{
    public string Scheme { get; set; }
    public string ServerHost { get; set; }
    public int WebPort { get; set; }
    public int MqttPort { get; set; }
}