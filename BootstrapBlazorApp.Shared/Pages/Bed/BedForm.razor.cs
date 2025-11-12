using SmartNurseStation.ViewModel.BedModel;

namespace BootstrapBlazorApp.Shared.Pages.Bed
{
    public partial class BedForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }
        [Parameter]
        [NotNull]
        public BedEdit? BedModel { get; set; }
        [Parameter]
        public bool IsAdd { get; set; }
        [Inject]
        public RoomSelectedItemsService RoomSelectedItemsService { get; set; }

        [NotNull]
        private IEnumerable<SelectedItem>? RoomNoItems;


        protected override async Task OnInitializedAsync()
        {
            await RoomSelectedItemsService.InitAsync();
            RoomNoItems = RoomSelectedItemsService.RoomNoItems;
            await base.OnInitializedAsync();
        }


        private async Task AddOrUpdateBed(EditContext context)
        {
            if (IsAdd)
            {
                await base.PostAsJsonAsync<BedEdit>($"bed", BedModel);
            }
            else
            {
                await base.PutAsJsonAsync<BedEdit>($"bed", BedModel);
            }
            OnClose?.Invoke();
        }
    }
}
