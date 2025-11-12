using SmartNurseStation.ViewModel.User;

namespace BootstrapBlazorApp.Shared.Pages.User
{
    public partial class UserForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }

        [Parameter]
        public UserAddEdit UserModel { get; set; }

        [Inject, NotNull]
        private DeptSelectedItemService? DeptSelectedItemService { get; set; }

        [Inject, NotNull]
        private RoleSelectedItemService? RoleSelectedItemService { get; set; }

        [NotNull]
        private IEnumerable<SelectedItem>? RoleItems;

        [NotNull]
        private IEnumerable<SelectedItem>? DeptItems;

        public List<SelectedItem>? GroupSelectItems { get; set; }


       
        protected override async Task OnInitializedAsync()
        {
            await DeptSelectedItemService.InitAsync();
            DeptItems = DeptSelectedItemService.DeptChildrenItems;
            RoleItems = RoleSelectedItemService.RoleItems;
            if (DeptItems!=null && Guid.TryParse(DeptItems.First().Value, out Guid deptId))
                UserModel.DeptmentId = deptId;
            if (Guid.TryParse(RoleItems.First().Value, out Guid roleId))
                UserModel.RoleId = roleId;

            var groupList = await HttpService.GetFromJsonAsync<List<Group>>("group/list");
            GroupSelectItems = groupList?.Select(x => new SelectedItem { Text = x.GroupName, Value = x.GroupId.ToString() }).ToList();
            await base.OnInitializedAsync();
        }

        private async Task AddUser(EditContext context)
        {
            await base.PostAsJsonAsync<UserAddEdit>($"user", UserModel);
            OnClose?.Invoke();
        }
    }
}
