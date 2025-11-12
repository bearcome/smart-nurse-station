using System.Globalization;
using System.Text.Json;
using Blazored.LocalStorage;
using BootstrapBlazor.Components;
using BootstrapBlazorApp.Shared;
using BootstrapBlazorApp.Lib.Components.Audio;
using BootstrapBlazorApp.Lib.Components.Speech;
using BootstrapBlazorApp.Shared.Data;
using BootstrapBlazorApp.Lib.Options;
using BootstrapBlazorApp.Shared.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Components.Web;
using Microsoft.AspNetCore.Components.WebAssembly.Hosting;
using MQTTnet;
using MQTTnet.Client.Options;
using SmartNurseStation.Common;
using BootstrapBlazorApp.Lib.Services;
using BootstrapBlazorApp.Lib.IServices;

namespace BootstrapBlazorApp.WebAssembly;

/// <summary>
/// 
/// </summary>
public class Program
{
    /// <summary>
    /// 
    /// </summary>
    /// <param name="args"></param>
    /// <returns></returns>
    public static async Task Main(string[] args)
    {

        // 设置默认文化为 zh-CN
        CultureInfo.CurrentCulture = new CultureInfo("zh-CN");
        CultureInfo.CurrentUICulture = new CultureInfo("zh-CN");

        var builder = WebAssemblyHostBuilder.CreateDefault(args);

        builder.RootComponents.Add<App>("app");
        builder.RootComponents.Add<HeadOutlet>("head::after");
        builder.Services.AddSingleton(sp => new HttpClient { BaseAddress = new Uri($"{builder.HostEnvironment.BaseAddress}api/") });


        // 增加 BootstrapBlazor 组件
        builder.Services.AddBootstrapBlazor();
        builder.Services.Configure<BootstrapBlazorOptions>(op =>
        {
            op.ToastDelay = 4000;
            op.SupportedCultures = new List<string> { "zh-CN", "en-US" };
        });

        builder.Logging.AddDebug().SetMinimumLevel(LogLevel.Trace);

        builder.Services.AddBlazoredLocalStorage();
        builder.Services.AddAuthorizationCore();
        builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
        builder.Services.AddScoped<IAuthService, AuthService>();

        //selected 服务
        builder.Services.AddScoped<LabelTemplateSelectedItemService>();
        builder.Services.AddScoped<BedSelectedItemFroPatientService>();
        builder.Services.AddScoped<NursingTagSelectedItemService>();
        builder.Services.AddScoped<DietSelectedItemService>();
        builder.Services.AddScoped<AllergySelectedItemsService>();
        builder.Services.AddScoped<PatientSelectedItemsService>();
        builder.Services.AddScoped<RoomSelectedItemsService>();
        builder.Services.AddScoped<DeptSelectedItemService>();
        builder.Services.AddScoped<RoleSelectedItemService>();

        builder.Services.AddScoped<HttpService>();

        ///web端MqttClient
        builder.Services.AddSingleton<IMqttFactory>(new MqttFactory());
        builder.Services.AddTransient<InfusionMqttClient>();
        builder.Services.AddTransient<PatientMqttClient>();
        builder.Services.AddTransient<CallMqttClient>();
        builder.Services.AddTransient<ScanMqttClient>();
        builder.Services.AddTransient<TempMqttClient>();
        builder.Services.AddTransient<InfusionPumpMqttClient>();
        

        //组件服务
        builder.Services.AddScoped<FullScreenStatus>();
        builder.Services.AddScoped<ISpeechService,SpeechService>();
        //builder.Services.AddScoped<AudioService>();
       

        builder.Services.AddTransient<IMqttClientOptions>(provider =>
        {
            var uri = new Uri(builder.HostEnvironment.BaseAddress);
            var websocketurl = $"{uri.Host}:{uri.Port}/mqtt";
            var optBuilder = new MqttClientOptionsBuilder()
                .WithWebSocketServer(websocketurl)
                .WithClientId(Guid.NewGuid().ToString())
                .WithCredentials(SmartNurseStation.Constant.Constants.MqttUser, SmartNurseStation.Constant.Constants.MqttPwd);

            return optBuilder.Build();
        });
        builder.Services.AddSingleton<JsonSerializerOptions>(provider => { var option = new JsonSerializerOptions(); JsonHelper.JsonOptionAction(option); return option; });
        builder.Services.AddSingleton<JsonHelper>();

        var pageOptions = new PageOptions();
        builder.Configuration.Bind(nameof(PageOptions), pageOptions);
        builder.Services.AddSingleton(pageOptions);
       
        var host = builder.Build();
        
        await host.RunAsync();
    }
}
