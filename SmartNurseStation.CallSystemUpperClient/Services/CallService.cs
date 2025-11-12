using System.Net.Http.Json;
using System.Text.Json;
using HidLibrary;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Options;
using NLog;
using SmartNurseStation.Client.Model;
using SmartNurseStation.ViewModel.CallSystem;

namespace SmartNurseStation.Client.Services;

public class CallService : IDisposable
{

    private readonly IOptions<ClientOptions> _clientInfoOption;
    private readonly IServiceProvider _serviceProvider;
    private readonly JsonSerializerOptions _jsonSerializerOptions;

    private HidDevice? _myDevice;
    private bool _disposedValue;
    private readonly ILogger _logger;

    public CallService(IOptions<ClientOptions> clientInfoOption, IServiceProvider serviceProvider, JsonSerializerOptions jsonSerializerOptions)
    {
        _clientInfoOption = clientInfoOption;
        _serviceProvider = serviceProvider;
        _jsonSerializerOptions = jsonSerializerOptions;

        _logger = LogManager.GetCurrentClassLogger();
    }


    public async Task StartAsync()
    {
        _logger.Info(nameof(StartAsync));
        _ = StartListen();
        await Task.CompletedTask;
    }


    public async Task StartListen()
    {
        await Task.Delay(5000);
        _myDevice = HidDevices.Enumerate(0x0483, 0x5753).FirstOrDefault();
        try
        {
            if (_myDevice != null)
            {
                _logger.Info("Device Listener Started!");
                _myDevice.OpenDevice();

                _myDevice.Inserted += () =>
                {
                    _logger.Info("Device Inserted");
                };
                _myDevice.Removed += () =>
                {
                    _logger.Warn("Device Removed");
                };

                //_myDevice.MonitorDeviceEvents = true;
                // this is where we start listening for data

                //设备拔掉会陷入死循环
                while (true)
                {
                    var report = _myDevice.Read();
                    if (report == null)
                    {
                        return;
                    }
                    var isOk = await ResolveMsg(report);
                    if (!isOk)
                        return;
                    _logger.Info(string.Join(" ", report.Data.Select(o => o.ToString("X"))));
                    _logger.Info($"_myDevice.IsConnected\t{_myDevice.IsConnected}");
                    _logger.Info($"_myDevice.IsOpen\t{_myDevice.IsOpen}");
                }

            }
        }
        finally
        {

            _myDevice?.Dispose();
            _myDevice = null;
            _ = StartListen();
            _logger.Warn("重新开始监听设备");
        }

    }


    /// <summary>
    /// 解析接收的数据  只处理来自病房的呼叫（分机呼叫）
    /// 返回true 继续监听
    /// 返回false 退出然后重新搜索设备
    /// </summary>
    /// <param name="report"></param>
    /// <returns></returns>
    private async Task<bool> ResolveMsg(HidDeviceData report)
    {
        // 实际收到的数据 前面多出一字节 0x00
        //0 FF AA 1 7 2 0 B3 0 64 0 0 20 7A 1 0 0 E0 1 0 0 0 0 0 0 4D 0 0 0 39 12 1 8 1 0 0 0 0 0 0 0 0 0 0 0 0 0 0 0 64 0 0 20 7A 1 0 0 0 0 0 0 0 0 0 0
        //有效部分FF AA 1 7 2 0 B3
        //包头2字节   功能码1字节    包长度1字节  号码1字节  未知意义1字节  Sum校验1字节

        if (report.Data.Length > 7 && report.Data[1] == 0x00 && report.Data[2] == 0x00 && report.Data[3] == 0x00)
        {
            return false;
        }

        //分机呼叫
        if (report.Data.Length > 7 && report.Data[1] == 0xff && report.Data[2] == 0xaa && report.Data[3] == 0x01)
        {

            CallerInfo callInfo = new CallerInfo
            {
                CallerNumber = report.Data[5],
                DepartmentId = _clientInfoOption.Value.DepartmentId
            };
            HttpClient httpClient = _serviceProvider.GetService<HttpClient>()!;
            await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/calling", callInfo, _jsonSerializerOptions);
            return true;
        }
        //分机取消呼叫04    //接听03
        if ((report.Data.Length > 7 && report.Data[1] == 0xff && report.Data[2] == 0xaa) && (report.Data[3] == 0x04 || report.Data[3] == 0x03))
        {
            CallerInfo callInfo = new CallerInfo
            {
                CallerNumber = report.Data[5],
                DepartmentId = _clientInfoOption.Value.DepartmentId
            };
            HttpClient httpClient = _serviceProvider.GetService<HttpClient>()!;
            await httpClient.PostAsJsonAsync<CallerInfo>("api/callsystem/answer", callInfo, _jsonSerializerOptions);
            return true;
        }
        return true;

    }

    protected virtual void Dispose(bool disposing)
    {
        if (!_disposedValue)
        {
            if (disposing)
            {
                _myDevice?.Dispose();
            }

            // TODO: 释放未托管的资源(未托管的对象)并重写终结器
            // TODO: 将大型字段设置为 null
            _disposedValue = true;
        }
    }

    // // TODO: 仅当“Dispose(bool disposing)”拥有用于释放未托管资源的代码时才替代终结器
    // ~CallMonitorService()
    // {
    //     // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
    //     Dispose(disposing: false);
    // }

    public void Dispose()
    {
        // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
        Dispose(disposing: true);
        GC.SuppressFinalize(this);
    }
}
