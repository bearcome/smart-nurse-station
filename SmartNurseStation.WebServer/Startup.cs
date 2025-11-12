using System.Reflection;
using System.Text.Json;
using Blazored.LocalStorage;
using BootstrapBlazor.Components;
using BootstrapBlazorApp.Shared;
using BootstrapBlazorApp.Lib.Components.Speech;
using BootstrapBlazorApp.Shared.Data;
using BootstrapBlazorApp.Lib.Options;
using BootstrapBlazorApp.Shared.Services;
using Microsoft.AspNetCore.Components.Authorization;
using Microsoft.AspNetCore.Http.Features;
using Microsoft.AspNetCore.ResponseCompression;
using Microsoft.AspNetCore.StaticFiles;
using Microsoft.Extensions.Options;
using Microsoft.OpenApi.Models;
using MQTTnet.AspNetCore;
using MQTTnet.AspNetCore.Extensions;
using MQTTnet.Client.Options;
using NLog.Extensions.Logging;
using OrleansExtension;
using SmartNurseStation.Constant;
using SmartNurseStation.ViewModel.Mqtt;
using SmartNurseStation.WebServer.Filters;
using SmartNurseStation.WebServer.Jwt;
using SmartNurseStation.WebServer.Mqtt;
using SmartNurseStation.WebServer.Services.CatEtag;
using SmartNurseStation.WebServer.Utils;
using BootstrapBlazorApp.Lib.Services;
using BootstrapBlazorApp.Lib.IServices;

#pragma warning disable ASP0001 // Authorization middleware is incorrectly configured

namespace SmartNurseStation.WebServer;

public class Startup
{
    public Startup(IConfiguration configuration)
    {
        Configuration = configuration;
    }

    public IConfiguration Configuration { get; }

    public void ConfigureServices(IServiceCollection services)
    {
        services.AddRazorPages();
        services.AddServerSideBlazor()
            .AddHubOptions(o => o.MaximumReceiveMessageSize = null);    //复杂签名会导致传输数据量大ssr会出现断流显示reload错误,配置更改单个传入集线器消息的最大大小(默认32KB)解决这个问题.
                                                                        // 增加本地化服务配置信息
        services.AddRequestLocalization<IOptions<BootstrapBlazorOptions>>((localizerOption, blazorOption) =>
        {
            var supportedCultures = blazorOption.Value.GetSupportedCultures();

            localizerOption.SupportedCultures = supportedCultures;
            localizerOption.SupportedUICultures = supportedCultures;
        });

        services.AddControllersWithViews(opt =>
        {
            opt.Filters.AddService<AsyncGlobalExceptionFilter>();
            opt.Filters.AddService<AsyncActionFilter>();
            opt.Conventions.Add(new ApiAuthorizationConvention(new AsyncAuthorizationFilterAttribute()));
        })
        .AddJsonOptions(opt => JsonHelper.JsonOptionAction(opt.JsonSerializerOptions));

        services.AddSingleton<AsyncGlobalExceptionFilter>();
        services.AddSingleton<AsyncActionFilter>();

        services.AddRouting(opt =>
        {
            opt.LowercaseUrls = true;
            opt.LowercaseQueryStrings = true;
        });

        services.Configure<ApiBehaviorOptions>(options =>
        {
            options.InvalidModelStateResponseFactory = (context) =>
            {
                var error = context.ModelState.Values;
                var errorList = error.SelectMany(x => x.Errors.Select(p => p.ErrorMessage)).ToList();
                return new JsonResult(new ResponseModel() { StateCode = ResponseStateCode.ArgsInvalid, Message = string.Join('\t', errorList) });
            };

        });
        //配置请求体内容大小  可用于约束上传文件大小等   超出会抛异常
        services.Configure<FormOptions>(options =>
        {
            options.ValueLengthLimit = int.MaxValue;
            options.MultipartBodyLengthLimit = int.MaxValue;// 60000000; 
            options.MultipartHeadersLengthLimit = int.MaxValue;
        });
        services.AddLogging(log => log.ClearProviders().AddNLog());
        services.AddSwaggerGen(c =>
        {
            c.SwaggerDoc("v1", new OpenApiInfo { Title = Assembly.GetExecutingAssembly().GetName().Name, Version = "v1" });
            // 使用反射获取xml文件。并构造出文件的路径
            var xmlFile = $"{Assembly.GetExecutingAssembly().GetName().Name}.xml";
            var xmlPath = Path.Combine(AppContext.BaseDirectory, xmlFile);
            // 启用xml注释. 该方法第二个参数启用控制器的注释，默认为false.
            c.IncludeXmlComments(xmlPath, true);
            c.OperationFilter<HttpHeaderOperation>(); // 添加httpHeader参数
        });


        services.AddSingleton<JsonSerializerOptions>((provider) =>
        {
            var jsonOption = new JsonSerializerOptions();
            JsonHelper.JsonOptionAction(jsonOption);
            return jsonOption;
        });
        services.AddSingleton<JsonHelper>();

        services.AddJWTService(Configuration);


        services.AddOrlenasClusterClient(Configuration,typeof(IDogGrain)).Wait();
        //server  mqtt
        services.AddMqttServer(Configuration);
        services.AddTransient<IMqttClientOptions>(provider => new MqttClientOptionsBuilder()
            .WithClientId(Guid.NewGuid().ToString())
            .WithTcpServer(opt =>
            {
                opt.Server = provider.GetService<IConfiguration>().GetValue<string>("ServerHost");
                opt.Port = provider.GetService<IConfiguration>().GetValue<int>("MqttServerPort");
            })
            .WithCredentials(Constants.MqttUser, Constants.MqttPwd)
            .Build());


        services.AddSingleton<MqttTopicOptions>();


        //输液泵
        services.AddSingleton<InfusionPumpService>();

        //电子床牌
        services.AddSingleton<ETagService>();
        services.Configure<EtagOptions>(Configuration.GetSection(nameof(EtagOptions)));




        services.AddSingleton<PatientService>();
        services.AddSingleton<CallingService>();
        services.AddSingleton<ImageHelper>();
        services.AddSingleton<QRCoderHelper>();

        //注册跨域服务
        services.AddCors(options =>
        {
            options.AddPolicy("CorsPolicyName", builder =>
            {
                builder.AllowAnyMethod() //允许跨域策略允许所有的方法：GET/POST/PUT/DELETE 等方法 如果进行限制需要 AllowAnyMethod("GET","POST") 这样来进行访问方法的限制
                .AllowAnyHeader() //允许所有的请求头
                .AllowAnyOrigin();//确保策略允许任何来源
            });
        });



        #region             server sider blazor
   
        services.AddScoped(sp =>
        {
            return new HttpClient { BaseAddress = new Uri($"http://{Configuration.GetValue<string>("ServerHost")}:{Configuration.GetValue<int>("WebServerPort")}/api/") };
        });
        services.AddBootstrapBlazor();
        services.AddBlazoredLocalStorage();
        services.AddAuthorizationCore();
        //services.AddAuthentication().AddCookie();
        services.AddScoped<AuthenticationStateProvider, ApiAuthenticationStateProvider>();
        services.AddScoped<IAuthService, AuthService>();
        //services.AddScoped<AudioService>();

        services.AddScoped<LabelTemplateSelectedItemService>();
        services.AddScoped<BedSelectedItemFroPatientService>();
        services.AddScoped<NursingTagSelectedItemService>();
        services.AddScoped<DietSelectedItemService>();
        services.AddScoped<AllergySelectedItemsService>();
        services.AddScoped<PatientSelectedItemsService>();
        services.AddScoped<RoomSelectedItemsService>();
        services.AddScoped<DeptSelectedItemService>();
        services.AddScoped<RoleSelectedItemService>();
        services.AddScoped<HttpService>();
        services.AddScoped<ISpeechService,SpeechService>();
        services.AddScoped<FullScreenStatus>();
        services.AddScoped<ClientInfo>();

        //web端MqttClient
        services.AddTransient<BootstrapBlazorApp.Shared.Services.InfusionMqttClient>();
        services.AddTransient<PatientMqttClient>();
        services.AddTransient<CallMqttClient>();
        services.AddTransient<ScanMqttClient>();
        services.AddTransient<TempMqttClient>();
        services.AddTransient<InfusionPumpMqttClient>();

        var pageOptions = new PageOptions();
        Configuration.Bind(nameof(PageOptions), pageOptions);
        services.AddSingleton(pageOptions);
        #endregion


        services.AddResponseCompression(opts =>
        {
            opts.MimeTypes = ResponseCompressionDefaults.MimeTypes.Concat(
                new[] { "application/octet-stream" });
        });

#if DEMORELEASE
        services.AddHostedService<DemoHostedService>();
#endif

    }

    // This method gets called by the runtime. Use this method to configure the HTTP request pipeline.
    public void Configure(IApplicationBuilder app, IWebHostEnvironment env)
    {
        if (env.IsDevelopment())
        {
            app.UseDeveloperExceptionPage();
            app.UseSwagger();
            app.UseSwaggerUI(c => c.SwaggerEndpoint("/swagger/v1/swagger.json", "SmartNurseStation.WebApi v1"));
        }
        else
        {
            app.UseExceptionHandler("/Error");
        }
        app.UseBootstrapBlazor();
        app.UseStaticFiles();
        app.UseStaticFiles(new StaticFileOptions
        {
            ContentTypeProvider = new FileExtensionContentTypeProvider( new Dictionary<string, string> { { ".apk", "application/vnd.android.package-archive" } })
        });
        app.UseCors("CorsPolicyName");


        var serverSidePort = Configuration.GetValue<int>("WebServerPort");
        var webassemblyPort = Configuration.GetValue<int>("WebAssemblyPort");

        // 启用本地化中间件并设置支持的文化信息
        app.UseRequestLocalization(app.ApplicationServices.GetService<IOptions<RequestLocalizationOptions>>()!.Value);

        app.MapWhen(ctx => ctx.Request.Host.Port == webassemblyPort, blazor =>
        {
            blazor.UseResponseCompression();
            blazor.UseBlazorFrameworkFiles();
            blazor.UseRouting();
            blazor.UseAuthentication();
            blazor.UseAuthorization();

            blazor.UseEndpoints(endpoints =>
            {
                endpoints.MapControllers();
                endpoints.MapConnectionHandler<MqttConnectionHandler>(
                "/mqtt", httpConnectionDispatcherOptions => httpConnectionDispatcherOptions.WebSockets.SubProtocolSelector =
                                                      protocolList =>
                                                          protocolList.FirstOrDefault() ?? string.Empty);
                endpoints.MapFallbackToFile("index.html");

            });
        });

        app.MapWhen(ctx => ctx.Request.Host.Port == serverSidePort, ssr =>
        {
            ssr.UseRouting();
            ssr.UseAuthentication();
            ssr.UseAuthorization();

            ssr.UseEndpoints(endpoints =>
            {
                endpoints.MapBlazorHub();
                endpoints.MapFallbackToPage("/_Host");
                endpoints.MapDefaultControllerRoute();
            });

        });

        app.UseMqttServer();



        _ = StartupTask(app);


    }

    private async Task StartupTask(IApplicationBuilder app)
    {
        Encoding.RegisterProvider(CodePagesEncodingProvider.Instance);
        await app.ApplicationServices.GetService<ETagService>()!.StartAsync();
    }
}