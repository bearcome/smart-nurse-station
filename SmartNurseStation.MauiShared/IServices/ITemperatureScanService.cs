using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.MauiShared.IServices;

public interface ITemperatureScanService
{
    public Func<string, Task>? ReceivedFunc { get; set; }

}