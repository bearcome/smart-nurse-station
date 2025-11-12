using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartNurseStation.MauiShared.Models;

namespace SmartNurseStation.MauiShared.Services;

public interface IAppSettingsManager
{
    public void ReadAction(AppSettings appSettings);


    public void SetAction(AppSettings appSettings);

    public string ReadKey(string key, string defVal);



    public void SetKeyValue(string key, string value);
}
