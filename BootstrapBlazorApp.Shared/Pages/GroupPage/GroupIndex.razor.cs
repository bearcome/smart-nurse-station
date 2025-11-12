namespace BootstrapBlazorApp.Shared.Pages.GroupPage;
public partial class GroupIndex
{
    private Table<Group> TableRel;

    [Inject,NotNull]
    private BedSelectedItemFroPatientService? BedSelectedItemFroPatientService { get; set; }

    [NotNull]
    private List<SelectedItem>? BedSelectItems;
    [NotNull]
    private List<Guid> SelectedBedItems { get; set; } = new List<Guid>();

    private Group? SelectedGroup { get; set; }


    protected override async Task OnInitializedAsync()
    {
        await BedSelectedItemFroPatientService.InitAsync(false);
        BedSelectItems = BedSelectedItemFroPatientService.BedNoAllItems;
        BedSelectItems.ForEach(x => x.Text = $"{x.Text}床");
        await  base.OnInitializedAsync();
    }

    private async Task<QueryData<Group>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<Group>("group/page/list", options);
    }

    private Task<Group> OnAddAsync()
    {
        return Task.FromResult(new Group() { GroupId=Guid.NewGuid() });
    }


    private async Task<bool> OnSaveAsync(Group group, ItemChangedType changedType)
    {
        bool res;
        if (changedType == ItemChangedType.Add)
        {
            res = await base.PostAsJsonAsync("group", group);
            await TableRel.QueryAsync();
        }
        else
        {
            res = await base.PutAsJsonAsync("group", group);
            await TableRel.QueryAsync();
        }
        return res;
    }

    private async Task<bool> OnDelete(IEnumerable<Group> groups)
    {
        var res = await base.DeleteAsync($"group/{groups.First().GroupId}");
        await TableRel.QueryAsync();
        return res;
    }

    private async Task ClickGroup(Group group)
    {
        SelectedGroup = group;

        var groupBedList = await HttpService.GetFromJsonAsync<List<GroupBed>>($"group/{group.GroupId}/bedlist");
        SelectedBedItems = groupBedList?.Select(x => x.BedId).ToList()??new List<Guid>();
        this.StateHasChanged();
    }

    private async Task SaveRel()
    {
        if (SelectedGroup == null)
        {
            await ToastService.Warning("操作无效","请选择分组");
            return;
        }

        var res = await HttpService.PostAsJsonAsync<List<Guid>>($"group/{SelectedGroup.GroupId}/bedlist", SelectedBedItems);
        if (res)
            await ToastSuccess();
        else
            await ToastFail();
    }

}
