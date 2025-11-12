using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using SmartNurseStation.IGrains.Group;
using SmartNurseStation.IGrains.Message;

namespace SmartNurseStation.Grains.Message;
public class MessageGrain : BaseGrain, IMessageGrain
{
    private readonly CatLoraService _catLoraService;
    public MessageGrain(CatLoraService catLoraService)
    {
        _catLoraService = catLoraService;
    }

    public async Task PublishAsync(Guid bedId, string content)
    {
        if (!_catLoraService.Connected)
            return;

        var groupBedGrain = GrainFactory.GetGrain<IGroupBedGrain>(0);
        var list = await groupBedGrain.GetWatchListRelated(bedId);
        if (list == null || !list.Any())
            return;

        foreach (var watchId in list)
        {
            _catLoraService.PublishAsync(watchId, content);
        }
    }
}