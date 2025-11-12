using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.MauiShared.Models;

public class AppSettings
{
    public string HttpScheme { get; set; }
    public string Host { get; set; }
    public int WebApiPort { get; set; }
    public int MqttPort { get; set; }
}

