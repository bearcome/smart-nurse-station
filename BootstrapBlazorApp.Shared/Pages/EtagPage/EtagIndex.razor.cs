using SmartNurseStation.DBModel.TagModel;

namespace BootstrapBlazorApp.Shared.Pages.EtagPage;

public partial class EtagIndex
{
    private Table<Etag> TableRel;


    private async Task<QueryData<Etag>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<Etag>("etag/page/list", options);
    }

    private Task<Etag> OnAddAsync()
    {
        return Task.FromResult(new Etag());
    }


    private async Task<bool> OnSaveAsync(Etag etag, ItemChangedType changedType)
    {
        bool res;
        if (changedType == ItemChangedType.Add)
        {
            res = await base.PostAsJsonAsync("etag", etag);
            await TableRel.QueryAsync();
        }
        else
        {
            res = await base.PutAsJsonAsync("etag", etag);
            await TableRel.QueryAsync();
        }
        return res;
    }

    private async Task<bool> OnDelete(IEnumerable<Etag> etags)
    {
        var res = await base.DeleteAsync($"etag/{etags.First().ETagId}");
        await TableRel.QueryAsync();
        return res;
    }
}