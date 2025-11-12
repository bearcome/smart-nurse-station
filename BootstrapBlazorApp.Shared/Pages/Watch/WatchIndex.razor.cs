namespace BootstrapBlazorApp.Shared.Pages.Watch;

public partial class WatchIndex
{
    [NotNull]
    [Inject]
    private DeptSelectedItemService? DeptSelectedItemService { get; set; }

    [NotNull]
    private Table<CatWatch>? TableRel;

    [NotNull]
    private List<SelectedItem>? DeptSelectedItems;

    [NotNull]
    private List<SelectedItem>? GroupSelectedItems;
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        await DeptSelectedItemService.InitAsync();
        DeptSelectedItems = DeptSelectedItemService.DeptChildrenItems;
        var groupList = await HttpService.GetFromJsonAsync<List<Group>>("group/list");

        GroupSelectedItems = groupList?.Select(x => new SelectedItem { Text = x.GroupName, Value = x.GroupId.ToString() }).ToList();
    }

    private async Task<QueryData<CatWatch>> OnQueryAsync(QueryPageOptions options)
    {
        return await base.OnQueryListAsync<CatWatch>("watch/list",options);
    }


    /// <summary>
    /// 新增腕表
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    private Task<CatWatch> OnAddWatch()
    {
        return Task.FromResult(new CatWatch());

    }

    private async Task<bool> OnSaveWatch(CatWatch watch,ItemChangedType itemChangedType)
    {
        if(ItemChangedType.Add == itemChangedType)
            return await HttpService.PostAsJsonAsync($"watch", watch);
        else
            return await HttpService.PutAsJsonAsync($"watch", watch);
    }

    private async Task<bool> OnDeleteWatch(IEnumerable<CatWatch> watches)
    {
        foreach (var watch in watches)
        {
            await base.DeleteAsync($"watch/{watch.CatWatchId}");
        }
        return true;
    }
   
}