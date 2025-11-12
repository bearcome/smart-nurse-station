using System.Text.Json;
using Blazored.LocalStorage;
using BootstrapBlazorApp.Lib.IServices;
using BootstrapBlazorApp.Lib.Options;
using BootstrapBlazorApp.Lib.Services;
using Microsoft.AspNetCore.Components.Authorization;
using MQTTnet;
using MQTTnet.Client.Options;
using SmartNurseStation.Common;
using SmartNurseStation.Maui.Services;
using SmartNurseStation.MauiShared.IServices;
using SmartNurseStation.MauiShared.Models;
using SmartNurseStation.MauiShared.Services;

namespace SmartNurseStation.Maui;

public static class MauiProgram
{
	public static MauiApp CreateMauiApp()
	{
		var builder = MauiApp.CreateBuilder();
		builder
			.UseMauiApp<App>()
			.ConfigureFonts(fonts =>
			{
				fonts.AddFont("OpenSans-Regular.ttf", "OpenSansRegular");
			});

		builder.Services.AddMauiBlazorWebView();
#if DEBUG
		builder.Services.AddBlazorWebViewDeveloperTools();
#endif

        builder.Services.AddSingleton<IQrcodeScanService,ScanBroadcastReciver>();
        builder.Services.AddSingleton<ITemperatureScanService, TempBroadcastReceiver>();

        builder.Services.AddBootstrapBlazor();

        builder.Services.AddSingleton<IAppSettingsManager, AppSettingsManager>();

        builder.Services.AddSingleton<AppSettings>(sp => {
            var appSettings = new AppSettings();
            sp.GetService<IAppSettingsManager>()!.ReadAction(appSettings);
            return appSettings;
        });
  

        builder.Services.AddScoped(sp => {
            var settings = sp.GetService<AppSettings>()!;

            return new HttpClient { BaseAddress = new Uri($"{settings.HttpScheme}://{settings.Host}:{settings.WebApiPort}/api/") };
        });

       
        builder.Services.AddBlazoredLocalStorage();
        builder.Services.AddAuthorizationCore();
        builder.Services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
        builder.Services.AddScoped<IAuthService, AuthService>();
        builder.Services.AddScoped<HttpService>();

        ///web端MqttClient
        builder.Services.AddSingleton<IMqttFactory>(new MqttFactory());
        builder.Services.AddTransient<PatientMqttClient>();
        builder.Services.AddTransient<InfusionPumpMqttClient>();


        //组件服务
        builder.Services.AddScoped<FullScreenStatus>();
        builder.Services.AddScoped<ISpeechService,SpeechService>();
        builder.Services.AddScoped<IVibrationService, VibrationService>();

        builder.Services.AddTransient<IMqttClientOptions>(provider =>
        {
            var settings = provider.GetService<AppSettings>()!;
            var optBuilder = new MqttClientOptionsBuilder()
                .WithTcpServer(settings.Host, settings.MqttPort)
                .WithClientId(Guid.NewGuid().ToString())
                .WithCredentials(Constant.Constants.MqttUser, Constant.Constants.MqttPwd);

            return optBuilder.Build();
        });
        builder.Services.AddSingleton<JsonSerializerOptions>(provider => { var option = new JsonSerializerOptions(); JsonHelper.JsonOptionAction(option); return option; });
        builder.Services.AddSingleton<JsonHelper>();

        var pageOptions = new PageOptions();
        builder.Services.AddSingleton(pageOptions);
        
        return builder.Build();
	}
}
