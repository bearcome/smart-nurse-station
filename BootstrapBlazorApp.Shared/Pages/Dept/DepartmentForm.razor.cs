using SmartNurseStation.ViewModel.Dept;

namespace BootstrapBlazorApp.Shared.Pages.Dept
{
    public partial class DepartmentForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }
        [Parameter]
        public DepartmentEdit EditModel { get; set; }
        [Parameter]
        public bool IsAdd { get; set; }



        private async Task AddOrUpdateDept(EditContext context)
        {
            if (IsAdd)
            {
                await base.PostAsJsonAsync<DepartmentEdit>($"department", EditModel);
            }
            else
            {
                await base.PutAsJsonAsync<DepartmentEdit>($"department", EditModel);
            }

        }
    }
}
