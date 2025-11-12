using Android.App;
using Android.Content;
using Android.Runtime;
using SmartNurseStation.Constant;
using SmartNurseStation.Maui.Services;
using SmartNurseStation.MauiShared.IServices;

namespace SmartNurseStation.Maui;

[Application]
public class MainApplication : MauiApplication
{
	public MainApplication(IntPtr handle, JniHandleOwnership ownership)
		: base(handle, ownership)
	{
        
	}

    protected override MauiApp CreateMauiApp() {

        
        var mauiApp = MauiProgram.CreateMauiApp();

        var scanBroadcastReceiver = mauiApp.Services.GetService<IQrcodeScanService>() as ScanBroadcastReciver;
        RegisterReceiver(scanBroadcastReceiver, new IntentFilter(Constants.ScanBroadcast));

        var tempBroadcastReceiver = mauiApp.Services.GetService<ITemperatureScanService>() as TempBroadcastReceiver; 
        RegisterReceiver(tempBroadcastReceiver, new IntentFilter(Constants.TemperatureBroadcast));
        return mauiApp;
    }
}
