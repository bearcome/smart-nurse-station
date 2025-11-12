using SmartNurseStation.ViewModel.User;

namespace BootstrapBlazorApp.Shared.Pages.User
{
    public partial class UserIndex : BaseComponent
    {
        private UserQuery SearchModel { get; set; } = new UserQuery();

        private Table<UserView> TableRel;

        
        private async Task<QueryData<UserView>> OnQueryAsync(QueryPageOptions options)
        {
            return await base.OnQueryAsync<UserView, UserQuery>("user/page/list", SearchModel, options);
        }


        /// <summary>
        /// 
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAdd()
        {

            var op = new DialogOption()
            {
                Title = "新增用户",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<UserForm>(new Dictionary<string, object?>
            {
                { nameof(UserForm.UserModel),new UserAddEdit(){ UserId=Guid.NewGuid(), UserName="",UserPassword="" } },
                {
                    nameof(UserForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
            }).Render();

            await DialogService.Show(op);
        }



        private async Task OnDeleteUser(UserView user)
        {
            await base.DeleteAsync($"user/{user.UserId}");
            await TableRel.QueryAsync();
        }

    }
}
