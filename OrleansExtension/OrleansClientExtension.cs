using System.Net;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using NLog.Extensions.Logging;
using Orleans;
using Orleans.Configuration;
using Orleans.Hosting;
using Orleans.Runtime.Messaging;
using OrleansExtension.Filters;
using SmartNurseStation.Constant;

namespace OrleansExtension;

public static class OrleansClientExtension
{
    public static async Task AddOrlenasClusterClient(this IServiceCollection services, IConfiguration Configuration,params Type[] grainTypes)
    {
        var siloStr = Configuration.GetValue<string>("Silos");
        var siloArr = siloStr.Split(';', StringSplitOptions.RemoveEmptyEntries);
        IPEndPoint[] gateways = new IPEndPoint[siloArr.Length];

        for (int i = 0; i < siloArr.Length; i++)
        {
            var strArr = siloArr[i].Split(':', StringSplitOptions.RemoveEmptyEntries);
            if (IPAddress.TryParse(strArr[0], out IPAddress? ipAddress) && int.TryParse(strArr[1], out int gatewayPort))
                gateways[i] = new IPEndPoint(ipAddress, gatewayPort);
        }


        var client = new ClientBuilder()
        .UseStaticClustering(gateways)
        .Configure<ClusterOptions>(options =>
        {
            options.ClusterId = Constants.OrleansClusterId;
            options.ServiceId = Constants.OrleansServiceId;
        })
        .Configure<ConnectionOptions>(opt => { opt.ProtocolVersion = NetworkProtocolVersion.Version2; })
        .UseAdoNetClustering(options =>
        {
            options.ConnectionString = Configuration["ConnectionStrings:Orleans"];
            options.Invariant = Constants.MysqlInvariant;
        })
        .AddSimpleMessageStreamProvider(Constants.SimpleMessageStream)
        //.AddMemoryGrainStorageAsDefault()
        //客户端注册异常过滤器
        .AddOutgoingGrainCallFilter(new AsyncGrainExceptionFilter())
        .ConfigureLogging(logging => logging.AddNLog());

        foreach (var type in grainTypes.Where(x=>x !=null))
        {
            client = client.ConfigureApplicationParts(config => config.AddApplicationPart(type.Assembly));
        }
        var clusterClient = client.Build();
        await clusterClient.Connect();
        
        services.AddSingleton(clusterClient);

    }


}