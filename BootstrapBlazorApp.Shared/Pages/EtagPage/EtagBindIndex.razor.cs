using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.ETagBind;

namespace BootstrapBlazorApp.Shared.Pages.EtagPage;

public partial class EtagBindIndex
{
    private Table<EtagBindView> TableRel;

    [Inject,NotNull]
    private BedSelectedItemFroPatientService? BedSelectedItemFroPatientService { get; set; }

    [Inject, NotNull]
    private RoomSelectedItemsService? RoomSelectedItemsService { get; set; }

    private List<SelectedItem> BindTargetLookup = new List<SelectedItem>();
    private List<SelectedItem> StationLookup = new List<SelectedItem>();
    private List<SelectedItem> TemplateLookup = new List<SelectedItem>();

    protected override async Task OnInitializedAsync()
    {
        await BedSelectedItemFroPatientService.InitAsync();
        await RoomSelectedItemsService.InitAsync();
        var stationList = await HttpService.GetFromJsonAsync<List<EStation>>("estation/list");

        if (BedSelectedItemFroPatientService.BedNoAllItems != null)
            BindTargetLookup.AddRange(BedSelectedItemFroPatientService.BedNoAllItems);

        if (RoomSelectedItemsService.RoomNoItems != null)
            BindTargetLookup.AddRange(RoomSelectedItemsService.RoomNoItems);

        var templateList = await HttpService.GetFromJsonAsync<List<SelectItem<Guid>>>("TagTemplate/select/items");
        if(templateList!=null)
            TemplateLookup.AddRange(templateList.Select(x=>new SelectedItem { Text=x.Name, Value=x.Value.ToString() }));

        if (stationList != null)
        {
            StationLookup = stationList.Select(x => new SelectedItem { Text = x.StationName, Value = x.EStationId }).ToList();
        }

        await base.OnInitializedAsync();
    }

    private async Task<QueryData<EtagBindView>> OnQueryAsync(QueryPageOptions options)
    {
        return await HttpService.OnQueryAsync<EtagBindView>("etag/bind/page/list", options);
    }

    private async Task OnAdd()
    {

        var op = new DialogOption()
        {
            Title = "墨水瓶绑定",
            ShowFooter = false,
            Size = Size.ExtraLarge,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<EtagBindForm>(new Dictionary<string, object?>()
            {
                { nameof(EtagBindForm.OnClose), new Action(async () =>{
                    await TableRel.QueryAsync();
                    await op.Dialog.Close();
                }) },
            }).Render();

        await base.DialogService.Show(op);
    }


    private async Task<bool> OnDelete(EtagBindView etagBindView)
    {
        var res= await HttpService.DeleteAsync($"etag/bind/{etagBindView.BindTargetId}/{etagBindView.EtagType}");
        await TableRel.QueryAsync();
        return res;
    }

}