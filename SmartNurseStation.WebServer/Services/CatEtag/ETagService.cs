using System.Drawing;
using System.Threading.Channels;
using eTag.SDK.Core;
using eTag.SDK.Core.Entity;
using eTag.SDK.Core.Enum;
using eTag.SDK.Core.Event;
using Microsoft.Extensions.Options;

namespace SmartNurseStation.WebServer.Services.CatEtag;

public class ETagService
{
    private readonly ILogger _logger;
    private readonly IOptions<EtagOptions> _etagOptions;
    private readonly Channel<ETagEntity> _channel = Channel.CreateUnbounded<ETagEntity>();
    private ushort token = 1;

    private const int TryTimes = 10;
    private const int TryInterval = 5000;

    public ETagService(IOptions<EtagOptions> etagOptions )
    {
        _logger = LogManager.GetCurrentClassLogger();
        _etagOptions = etagOptions;
    }

    public async Task StartAsync()
    {
        if (!_etagOptions.Value.SwitchOn)
            return;

        Server.Instance.StationEventHandler += Instance_StationEventHandler;
        Server.Instance.ResultEventHandler += Instance_ResultEventHandler;
        Server.Instance.Start(_etagOptions.Value.LocalPort);
        _ = StartReaderAsync();
        await Task.CompletedTask;
    }


    public ETagEntity BuildEtagEntity( Image img,string tagId,string stationId)
    {

        var etag = new TagEntity
        {
            TagID = tagId,
            Token = token++,
            G = true,
            Before = true,
            Times = 3,
            DataList = new List<DataEntity>
                {
                    new ImageEntity
                    {
                        ID = 0,
                        Top = 1,
                        Left = 1,
                        Data = img,
                    }

                }
        };

        if (token >= ushort.MaxValue)
            token = 0;

        return new ETagEntity(etag, stationId);
    }

    public async Task PushAsync(ETagEntity etagEntity)
    {
        await _channel.Writer.WriteAsync(etagEntity);
    }

    private async Task StartReaderAsync()
    {
        while (await _channel.Reader.WaitToReadAsync())
        {
            using var entity = await _channel.Reader.ReadAsync();
            await SendAsync(entity.TagEntity, entity.StationId, TryTimes);
        }

    }

    private async Task SendAsync(TagEntity entity, string stationId, int tryTimes)
    {
        tryTimes--;
        var result = Server.Instance.Send(_etagOptions.Value.ShopCode, stationId, new List<TagEntity> { entity }, true, true);
        _logger.Trace(result);

        if (result != Result.OK && tryTimes > 0)
        {
            await Task.Delay(TryInterval);
            await SendAsync(entity, stationId, tryTimes);
        }

    }


    private void Instance_ResultEventHandler(object? sender, ResultEventArgs e)
    {
        _logger.Info("Shop Code:{0}, AP:{1}, Result Type:{2}, Count:{3}", e.ShopCode, e.StationID, e.ResultType, e.ResultList.Count);
        foreach (var item in e.ResultList)
        {
            _logger.Info(" >> Tag ID:{0}, Status:{1}, Temperature:{2}, Power:{3}, Signal:{4}, Token:{5}",
                item.TagID, item.TagStatus, item.Temperature, item.PowerValue, item.Signal, item.Token);
        }
    }

    /// <summary>
    /// Instance of station event handler
    /// </summary>
    /// <param name="sender"></param>
    /// <param name="e"></param>
    private void Instance_StationEventHandler(object? sender, StationEventArgs e)
    {
        _logger.Info("Shop Code:{0} AP: {1} IP:{2} Online:{3}", e.ShopCode, e.StationID, e.IP, e.Online);
    }

}