using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Android.Content;
using SmartNurseStation.MauiShared.IServices;

namespace SmartNurseStation.Maui.Services;
public class ScanBroadcastReciver : BroadcastReceiver, IQrcodeScanService
{

    public Func<string, Task>? ReceivedFunc { get; set; }
    public override void OnReceive(Context? context, Intent? intent)
    {
        var value = intent?.GetStringExtra("BARCODE");
        if (string.IsNullOrEmpty(value))
            return;

        ReceivedFunc?.Invoke(value);
    }


}