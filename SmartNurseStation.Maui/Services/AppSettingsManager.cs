using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Microsoft.Maui.Storage;
using SmartNurseStation.MauiShared.Models;
using SmartNurseStation.MauiShared.Services;

namespace SmartNurseStation.Maui.Services;

partial class AppSettingsManager: IAppSettingsManager
{
    public void ReadAction(AppSettings appSettings)
    {
        appSettings.Host = Preferences.Get(nameof(AppSettings.Host),"192.168.1.31");
        appSettings.HttpScheme = Preferences.Get(nameof(AppSettings.HttpScheme), "http");
        appSettings.MqttPort = Preferences.Get(nameof(AppSettings.MqttPort), 1883);
        appSettings.WebApiPort = Preferences.Get(nameof(AppSettings.WebApiPort), 5006);

    }

    public void SetAction(AppSettings appSettings)
    {
        Preferences.Set(nameof(AppSettings.Host), appSettings.Host );
        Preferences.Set(nameof(AppSettings.HttpScheme), appSettings.HttpScheme);
        Preferences.Set(nameof(AppSettings.MqttPort), appSettings.MqttPort);
        Preferences.Set(nameof(AppSettings.WebApiPort), appSettings.WebApiPort);
    }

    public string ReadKey(string key,string defVal)
    {
        return Preferences.Get(key, defVal);
    }

    public void SetKeyValue(string key,string value)
    {
        Preferences.Set(key, value);
    }
}
