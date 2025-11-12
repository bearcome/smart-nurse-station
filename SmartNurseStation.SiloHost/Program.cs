using System.Net;
using System.Text.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Logging;
using NLog;
using NLog.Extensions.Logging;
using Orleans;
using Orleans.Configuration;
using Orleans.Hosting;
using SmartNurseStation.Common;
using SmartNurseStation.Constant;
using SmartNurseStation.DBUtility;
using SmartNurseStation.Grains;
using SmartNurseStation.Grains.DataTransfer;
using SmartNurseStation.Grains.DataTransfer.Tools;
using SmartNurseStation.Grains.InfusionPump;
using SmartNurseStation.Grains.Message;
using SmartNurseStation.Grains.Options;
using SmartNurseStation.ViewModel.DataTransfer;

namespace SmartNurseStation.SiloHost;
public class Program
{
    static async Task Main(string[] args)
    {

        LogManager.LoadConfiguration("Nlog.config");
        await StartSiloNode();

    }

    private static async Task StartSiloNode()
    {
        var host = new HostBuilder()
           .UseWindowsService()
           .ConfigureAppConfiguration(hostBuilder =>
               hostBuilder
               .AddJsonFile("hisinterface.json")
               .AddJsonFile("silosettings.json")
               .AddJsonFile("casettings.json")
           )
           .UseOrleans((hostBuilderContext, siloBuilder) =>
           {
               IConfiguration configuration = hostBuilderContext.Configuration;
               string connectionString = configuration["ConnectionStrings:SmartNurseStation"];
               string orleansConnStr = configuration["ConnectionStrings:Orleans"];
               IPAddress siloIpAddress = IPAddress.Parse(configuration["LocalIpAddress"]);

               int siloPort = configuration.GetValue<int>("SiloPort");
               int gatewayPort = configuration.GetValue<int>("GatewayPort");
               int globalGrainCollectAgeMinute = configuration.GetValue<int>("GlobalGrainCollectAgeMinute");
               string dashboardUserName = configuration.GetValue<string>("DashboardUserName");
               string dashboardUserPwd = configuration.GetValue<string>("DashboardUserPwd");
               int dashboardPort = configuration.GetValue<int>("DashboardUserPort");
               int dashboardCounterUpdateIntervalMs = configuration.GetValue<int>("DashboardCounterUpdateIntervalMs");

               siloBuilder
               .UseAdoNetClustering(options =>
               {
                   options.ConnectionString = orleansConnStr;
                   options.Invariant = Constants.MysqlInvariant;
               })
               .ConfigureEndpoints(siloIpAddress, siloPort, gatewayPort, true)
               .Configure<ClusterOptions>(options =>
               {
                   options.ClusterId = Constants.OrleansClusterId;
                   options.ServiceId = Constants.OrleansServiceId;
               })

               .Configure<SchedulingOptions>(options => options.AllowCallChainReentrancy = true)
               .Configure<ConnectionOptions>(opt => { opt.ProtocolVersion = Orleans.Runtime.Messaging.NetworkProtocolVersion.Version2; })
               .ConfigureLogging(logging =>
               {
                   logging.ClearProviders();
                   logging.AddNLog();
               })
               //全局生命周期
               .Configure<GrainCollectionOptions>(options =>
               {
                   options.CollectionAge = TimeSpan.FromMinutes(globalGrainCollectAgeMinute);
                   options.ClassSpecificCollectionAge[typeof(DogGrain).FullName] = TimeSpan.FromSeconds(61);
                   options.ClassSpecificCollectionAge[typeof(InfusionPumpGrain).FullName] = TimeSpan.FromHours(24);
               })
               .ConfigureServices(services =>
               {
                   ConfigureServices(services, configuration);
               })
               .AddSimpleMessageStreamProvider(Constants.SimpleMessageStream)
               .AddMemoryGrainStorage("PubSubStore")
               .AddIncomingGrainCallFilter<ExceptionConversionFilter>()
               .AddOutgoingGrainCallFilter<OutgoingGrainCallFilter>()
               .ConfigureApplicationParts(parts =>
               {
                   parts.AddApplicationPart(typeof(DogGrain).Assembly).WithReferences();
                   parts.AddApplicationPart(typeof(DataTransferGrain).Assembly).WithReferences();
               })
               .UseDashboard(options =>
               {
                   options.Username = dashboardUserName;
                   options.Password = dashboardUserPwd;
                   options.Host = "*";
                   options.Port = dashboardPort;
                   options.HostSelf = true;
                   options.CounterUpdateIntervalMs = dashboardCounterUpdateIntervalMs;
               })
               .UseAdoNetReminderService(options =>
               {
                   options.ConnectionString = orleansConnStr;
                   options.Invariant = Constants.MysqlInvariant;
               })
               .AddStartupTask<SiloStartupTask>();
           })
       .Build();
        await host.RunAsync();
    }

    public static async Task<IHost> StartSiloLocal()
    {
        var host = new HostBuilder()
           .UseWindowsService()
           .ConfigureAppConfiguration(hostBuilder =>
               hostBuilder.AddJsonFile("hisinterface.json").AddJsonFile("silosettings.json")
           )
           .UseOrleans((hostBuilderContext, siloBuilder) =>
           {
               IConfiguration configuration = hostBuilderContext.Configuration;
               string connectionString = configuration["ConnectionStrings:SmartNurseStation"];
               string orleansConnStr = configuration["ConnectionStrings:Orleans"];
               IPAddress siloIpAddress = IPAddress.Parse(configuration["LocalIpAddress"]);

               int siloPort = configuration.GetValue<int>("SiloPort");
               int gatewayPort = configuration.GetValue<int>("GatewayPort");
               int globalGrainCollectAgeMinute = configuration.GetValue<int>("GlobalGrainCollectAgeMinute");
               string dashboardUserName = configuration.GetValue<string>("DashboardUserName");
               string dashboardUserPwd = configuration.GetValue<string>("DashboardUserPwd");
               int dashboardPort = configuration.GetValue<int>("DashboardUserPort");
               int dashboardCounterUpdateIntervalMs = configuration.GetValue<int>("DashboardCounterUpdateIntervalMs");

               siloBuilder
               .UseLocalhostClustering()
                .ConfigureEndpoints(IPAddress.Loopback, siloPort, gatewayPort, true)
               .Configure<ClusterOptions>(options =>
               {
                   options.ClusterId = Constants.OrleansClusterId;
                   options.ServiceId = Constants.OrleansServiceId;
               })

               .Configure<SchedulingOptions>(options => options.AllowCallChainReentrancy = true)
               .Configure<ConnectionOptions>(opt => { opt.ProtocolVersion = Orleans.Runtime.Messaging.NetworkProtocolVersion.Version2; })
               .ConfigureLogging(logging =>
               {
                   logging.ClearProviders();
                   logging.AddNLog();
               })
               //全局生命周期
               .Configure<GrainCollectionOptions>(options =>
               {
                   options.CollectionAge = TimeSpan.FromMinutes(globalGrainCollectAgeMinute);
                   options.ClassSpecificCollectionAge[typeof(DogGrain).FullName] = TimeSpan.FromSeconds(61);
                   options.ClassSpecificCollectionAge[typeof(InfusionPumpGrain).FullName] = TimeSpan.FromHours(24);
               })
               .ConfigureServices(services =>
               {
                   ConfigureServices(services, configuration);
               })
               .AddSimpleMessageStreamProvider(Constants.SimpleMessageStream)
               .AddMemoryGrainStorage("PubSubStore")
               .AddIncomingGrainCallFilter<ExceptionConversionFilter>()
               .AddOutgoingGrainCallFilter<OutgoingGrainCallFilter>()
               .ConfigureApplicationParts(parts =>
               {
                   parts.AddApplicationPart(typeof(DogGrain).Assembly).WithReferences();
                   parts.AddApplicationPart(typeof(DataTransferGrain).Assembly).WithReferences();
               })
               .UseDashboard(options =>
               {
                   options.Username = dashboardUserName;
                   options.Password = dashboardUserPwd;
                   options.Host = "*";
                   options.Port = dashboardPort;
                   options.HostSelf = true;
                   options.CounterUpdateIntervalMs = dashboardCounterUpdateIntervalMs;
               })
               .UseInMemoryReminderService()
               .AddStartupTask<SiloStartupTask>();
           })
       .Build();
        await host.StartAsync();
        return host;
    }

    private static void ConfigureServices(IServiceCollection services, IConfiguration configuration)
    {
        services.AddDbContextPool<SmartNStationContext>(optionsBuilder =>
        {
            optionsBuilder.UseMySql(configuration["ConnectionStrings:SmartNurseStation"],
                            new MySqlServerVersion(new Version(8, 0, 24)),
                            optBuilder =>
                            {
                                optBuilder.CommandTimeout(60);
                            });
            optionsBuilder.UseQueryTrackingBehavior(QueryTrackingBehavior.NoTracking);
        });
        //services.AddDbContextFactory
        services.AddScoped<EFHelper>();

        services.Configure<BatchOption>(opt =>
        {
            var batchPeriodStr = configuration[nameof(opt.BatchPeriod)];
            if (int.TryParse(batchPeriodStr, out int batchPeriod))
            {
                opt.BatchPeriod = TimeSpan.FromSeconds(batchPeriod);
            }

            var maxBatchSizeStr = configuration[nameof(opt.MaxBatchSize)];
            if (int.TryParse(maxBatchSizeStr, out int maxBatchSize))
            {
                opt.MaxBatchSize = maxBatchSize;
            }
        });


        services.AddSingleton<JsonHelper>();
        services.AddSingleton<JsonSerializerOptions>(provider =>
        {
            var jsonSerializerOptions = new JsonSerializerOptions();
            JsonHelper.JsonOptionAction(jsonSerializerOptions);
            return jsonSerializerOptions;
        });
        services.AddSingleton<MD5Helper>();
        services.AddSingleton<TagDataOtpion>();
        services.AddHttpClient();

        services.AddTransient<ApiHelper>();

        //多嘴猫 Watch + 输液报警器
        services.Configure<CAOptions>(configuration.GetSection(nameof(CAOptions)));
        services.AddSingleton<CatLoraService>();

        services.Configure<CareLevelOptions>(configuration.GetSection("careLevelOptions"))
            .PostConfigure<CareLevelOptions>(opt => opt.Build()); ;
        services.Configure<GenderOptions>(configuration.GetSection("genderOptions"))
            .PostConfigure<GenderOptions>(opt => opt.Build());
        services.Configure<InsuranceOptions>(configuration.GetSection("insuranceOptions"))
            .PostConfigure<InsuranceOptions>(opt => opt.Build());

        services.Configure<PageListOptions>(configuration.GetSection("pageListOptions"));
        services.Configure<HisApiOptions>(configuration.GetSection("hisApiOptions"));
        services.Configure<PageQueryOptions>(configuration.GetSection("pageQueryOptions"));
        services.Configure<PatientOptions>(configuration.GetSection("patientOptions"));
        services.Configure<ResponseOptions>(configuration.GetSection("responseOptions"));
    }
}
