using SmartNurseStation.ViewModel.RoomModel;

namespace BootstrapBlazorApp.Shared.Pages.Room
{
    public partial class RoomForm : BaseComponent
    {

        [Parameter]
        [NotNull]
        public Action? OnClose { get; set; }
        [Parameter]
        [NotNull]
        public RoomEdit? RoomModel { get; set; }
        [Parameter]
        public bool IsAdd { get; set; }

        [Inject][NotNull]
        private DeptSelectedItemService? DeptSelectedItemService { get; set; }
        [NotNull]
        private List<SelectedItem>? DeptSelectItems { get; set; }

        protected override async Task OnInitializedAsync()
        {
            await base.OnInitializedAsync();
            await DeptSelectedItemService.InitAsync();
            DeptSelectItems = DeptSelectedItemService.DeptChildrenItems;
        }

        private async Task AddOrUpdateRoom(EditContext context)
        {
            bool success = false;
            if (IsAdd)
            {
                success = await base.PostAsJsonAsync<RoomEdit>($"room", RoomModel);
            }
            else
            {
                success = await base.PutAsJsonAsync<RoomEdit>($"room", RoomModel);
            }
            if (success)
                OnClose?.Invoke();

        }
    }
}
