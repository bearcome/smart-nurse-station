using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartNurseStation.MauiShared.IServices;

namespace SmartNurseStation.Maui.Services;
public class VibrationService: IVibrationService
{
    public async Task Vibrate()
    {
        Vibration.Vibrate(TimeSpan.FromSeconds(1));
        await Task.Delay(1500);
        Vibration.Vibrate(TimeSpan.FromSeconds(1));
        await Task.Delay(1500);
        Vibration.Vibrate(TimeSpan.FromSeconds(1));
    }
}
