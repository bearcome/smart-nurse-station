using SmartNurseStation.ViewModel.User;

namespace BootstrapBlazorApp.Shared.Pages.User
{
    public partial class PwdEditForm : BaseComponent
    {

        [Parameter]
        public Action? OnClose { get; set; }
        public UserPwdEdit PwdModel = new UserPwdEdit();

       

        private async Task UpdatePwd(EditContext context)
        {
            await base.PutAsJsonAsync<UserPwdEdit>($"user/pwd", PwdModel);
            OnClose?.Invoke();
        }
    }
}
