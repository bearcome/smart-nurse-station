using BootstrapBlazorApp.Shared.Pages.User;

namespace BootstrapBlazorApp.Shared.Shared
{
    public partial class LoginDisplay
    {
        private async Task OnUpdatePwd()
        {
            var op = new DialogOption()
            {
                Title = "修改密码",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<PwdEditForm>(new Dictionary<string, object?>
            {
                {
                    nameof(PwdEditForm.OnClose),
                    new Action(async () =>{
                        await op.Dialog.Close();
                    })
                },
            }).Render();

            await DialogService.Show(op);
        }
    }
}
