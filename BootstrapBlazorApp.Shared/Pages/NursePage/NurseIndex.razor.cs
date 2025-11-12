namespace BootstrapBlazorApp.Shared.Pages.NursePage;
public partial class NurseIndex
{

    private Table<Nurse> TableRel;


    private async Task<QueryData<Nurse>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<Nurse>("nurse/page/list",  options);
    }

    private  Task<Nurse> OnAddAsync()
    {
        return Task.FromResult(new Nurse() { NurseId=Guid.NewGuid() });
    }


    private async Task<bool> OnSaveAsync(Nurse nurse, ItemChangedType changedType)
    {
        bool res;
        if (changedType == ItemChangedType.Add)
        {
            res = await HttpService.PostAsJsonAsync("nurse", nurse);
            await TableRel.QueryAsync();
        }
        else {
            res = await HttpService.PutAsJsonAsync("nurse", nurse);
            await TableRel.QueryAsync();
        }
        return res;
    }

    private async Task<bool> OnDelete(IEnumerable<Nurse> nurses)
    {
        var res = await base.DeleteAsync($"nurse/{nurses.First().NurseId}");
        await TableRel.QueryAsync();
        return res;
    }
}