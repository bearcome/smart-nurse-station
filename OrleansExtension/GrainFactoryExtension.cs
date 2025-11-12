using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Orleans;

namespace OrleansExtension;

public static class GrainFactoryExtension
{

    public static TGrainInterface GetGrain<TGrainInterface>(this IClusterClient clusterClient, long primaryKey, Guid keyExtension) where TGrainInterface : IGrainWithIntegerCompoundKey
    {
        return clusterClient.GetGrain<TGrainInterface>(primaryKey, keyExtension.ToString(),null);
    }

    public static TGrainInterface GetGrain<TGrainInterface>(this IGrainFactory grainFactory, long primaryKey, Guid keyExtension) where TGrainInterface : IGrainWithIntegerCompoundKey
    {
        return grainFactory.GetGrain<TGrainInterface>(primaryKey, keyExtension.ToString(), null);
    }
}