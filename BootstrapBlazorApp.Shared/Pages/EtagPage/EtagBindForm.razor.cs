using SmartNurseStation.DBModel.TagModel;

namespace BootstrapBlazorApp.Shared.Pages.EtagPage
{
    public partial class EtagBindForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }

        [Inject, NotNull]
        public RoomSelectedItemsService? RoomSelectedItemsService { get; set; }

        [Inject, NotNull]
        private BedSelectedItemFroPatientService? BedSelectedItemFroPatientService { get; set; }

        [NotNull]
        private IEnumerable<SelectedItem>? RoomNoItems;
        [NotNull]
        private IEnumerable<SelectedItem>? BedSelectItems;
        [NotNull]
        private IEnumerable<SelectedItem>? EtagSelectItems;
        [NotNull]
        private IEnumerable<SelectedItem>? TemplateSelectItems;
        [NotNull]
        private IEnumerable<SelectedItem>? StationSelectItems;

        public EtagBindRel EtagBindRel = new EtagBindRel { BindTargetId = Guid.NewGuid() };

        protected override async Task OnInitializedAsync()
        {
            await RoomSelectedItemsService.InitAsync();
            await BedSelectedItemFroPatientService.InitAsync();
            var etagList =  await HttpService.GetFromJsonAsync<List<Etag>>("etag/list");
            var templateList = await HttpService.GetFromJsonAsync<List<SelectItem<Guid>>>("tagtemplate/select/items");
            var stationList = await HttpService.GetFromJsonAsync<List<EStation>>("estation/list");

            RoomNoItems = RoomSelectedItemsService.RoomNoItems;
            BedSelectItems = BedSelectedItemFroPatientService.BedNoAllItems;
            if (etagList != null)
            {
                EtagSelectItems = etagList.Select(x => new SelectedItem { Text = x.ETagName, Value = x.ETagId });
            }
            if (templateList != null)
            {
                TemplateSelectItems = templateList.Select(x => new SelectedItem { Text=x.Name, Value= x.Value.ToString()});
            }
            if (stationList != null)
            {
                StationSelectItems = stationList.Select(x=>new SelectedItem {Text=x.StationName,Value=x.EStationId });
            }
            await base.OnInitializedAsync();
        }


        private async Task AddAsync(EditContext context)
        {
            await base.PostAsJsonAsync<EtagBindRel>($"etag/bind", EtagBindRel);
            OnClose?.Invoke();
        }

        private  Task OnEtagTypeChanged(SelectedItem selectedItem)
        {
            EtagBindRel.BindTargetId = default;
            return Task.CompletedTask;
        }
    }
}
