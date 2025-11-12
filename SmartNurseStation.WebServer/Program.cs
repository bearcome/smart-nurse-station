using MQTTnet.AspNetCore.Extensions;
using SmartNurseStation.WebServer;


await Task.Delay(5000);

Host.CreateDefaultBuilder(args)
            .UseWindowsService()
            .ConfigureWebHostDefaults(webBuilder =>
            {
                webBuilder.UseKestrel(opt =>
                {
                    opt.ListenAnyIP(opt.ApplicationServices.GetService<IConfiguration>().GetValue<int>("MqttServerPort"), opt => opt.UseMqtt());
                    opt.ListenAnyIP(opt.ApplicationServices.GetService<IConfiguration>().GetValue<int>("WebServerPort"));
                    opt.ListenAnyIP(opt.ApplicationServices.GetService<IConfiguration>().GetValue<int>("WebAssemblyPort"));
                });
                LogManager.LoadConfiguration("nlog.config");

                webBuilder.UseStartup<Startup>();
            }).Build().Run();
