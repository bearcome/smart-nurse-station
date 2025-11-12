using Android.Content;
using Microsoft.AspNetCore.Components;
using SmartNurseStation.MauiShared.IServices;

namespace SmartNurseStation.Maui.Services;
public class TempBroadcastReceiver : BroadcastReceiver, ITemperatureScanService
{
    public Func<string, Task>? ReceivedFunc { get; set; }

    public override void OnReceive(Context context, Intent intent)
    {
        var value = intent.GetStringExtra("DATA");
        if (string.IsNullOrEmpty(value))
            return;
        ReceivedFunc?.Invoke(value);

    }

}