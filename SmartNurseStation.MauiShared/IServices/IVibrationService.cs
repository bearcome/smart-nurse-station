using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.MauiShared.IServices;
public interface IVibrationService
{
    Task Vibrate();
}