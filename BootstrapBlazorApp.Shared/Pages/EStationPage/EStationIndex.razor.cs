using System.Collections.Generic;
using SmartNurseStation.DBModel.TagModel;

namespace BootstrapBlazorApp.Shared.Pages.EStationPage;
public partial class EStationIndex
{

    private Table<EStation> TableRel;


    private async Task<QueryData<EStation>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<EStation>("estation/page/list",  options);
    }

    private  Task<EStation> OnAddAsync()
    {
        return Task.FromResult(new EStation());
    }


    private async Task<bool> OnSaveAsync(EStation station, ItemChangedType changedType)
    {
        bool res;
        if (changedType == ItemChangedType.Add)
        {
            res = await base.PostAsJsonAsync("estation", station);
            await TableRel.QueryAsync();
        }
        else {
            res = await base.PutAsJsonAsync("estation", station);
            await TableRel.QueryAsync();
        }
        return res;
    }

    private async Task<bool> OnDelete(IEnumerable<EStation> stations)
    {
        var res = await base.DeleteAsync($"estation/{stations.First().EStationId}");
        await TableRel.QueryAsync();
        return res;
    }
}