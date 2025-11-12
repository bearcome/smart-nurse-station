using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace SmartNurseStation.IGrains.Message;
public interface IMessageGrain:IGrainWithIntegerKey
{
    Task PublishAsync(Guid bedId, string content);
}