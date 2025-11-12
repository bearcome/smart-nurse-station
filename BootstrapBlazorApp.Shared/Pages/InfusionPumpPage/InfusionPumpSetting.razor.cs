namespace BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;
public partial class InfusionPumpSetting
{
    private Table<InfusionPumpThreshold> TableRel;


    private async Task<QueryData<InfusionPumpThreshold>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryListAsync<InfusionPumpThreshold>("infusionPumpThreshold/list", options);
    }

    private Task<InfusionPumpThreshold> OnAddAsync()
    {
        return Task.FromResult(new InfusionPumpThreshold() { InfusionThresholdId=Guid.NewGuid() });
    }


    private async Task<bool> OnSaveAsync(InfusionPumpThreshold threshold, ItemChangedType changedType)
    {
        bool res;
        if (changedType == ItemChangedType.Add)
        {
            res = await base.PostAsJsonAsync("infusionPumpThreshold", threshold);
            await TableRel.QueryAsync();
        }
        else
        {
            res = await base.PutAsJsonAsync("infusionPumpThreshold", threshold);
            await TableRel.QueryAsync();
        }
        return res;
    }

    private async Task<bool> OnDelete(IEnumerable<InfusionPumpThreshold> thresholds)
    {
        var res = await HttpService.DeleteAsync($"infusionPumpThreshold/{thresholds.First().InfusionThresholdId}");
        await TableRel.QueryAsync();
        return res;
    }
}