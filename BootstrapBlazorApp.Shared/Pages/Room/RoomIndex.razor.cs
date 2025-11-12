using SmartNurseStation.ViewModel.RoomModel;

namespace BootstrapBlazorApp.Shared.Pages.Room
{
    public partial class RoomIndex : BaseComponent
    {
        private RoomQuery SearchModel { get; set; } = new RoomQuery();

        private Table<RoomView> TableRel;

        private async Task<QueryData<RoomView>> OnQueryAsync(QueryPageOptions options)
        {
            return await base.OnQueryAsync<RoomView, RoomQuery>("room/page/list", SearchModel, options);
        }


        /// <summary>
        /// 编辑床位信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAddRoom()
        {
            var op = new DialogOption()
            {
                Title = "编辑床位信息",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<RoomForm>(new Dictionary<string, object?>
            {
                { nameof(RoomForm.RoomModel),new RoomEdit(){ RoomId=Guid.NewGuid()} },
                { nameof(RoomForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(RoomForm.IsAdd),true}
            }).Render();

            await DialogService.Show(op);
        }

        /// <summary>
        /// 编辑床位信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnEditRoom(RoomView room)
        {
            var res = await base.GetFromJsonAsync<RoomEdit>($"room/{room.RoomId}");
            var op = new DialogOption()
            {
                Title = "编辑病房信息",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<RoomForm>(new Dictionary<string, object?>
            {
                { nameof(RoomForm.RoomModel),res! },
                {
                    nameof(RoomForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(RoomForm.IsAdd),false}
            }).Render();

            await DialogService.Show(op);
        }

        private async Task OnDeleteRoom(RoomView room)
        {
            await base.DeleteAsync($"room/{room.RoomId}");
            await TableRel.QueryAsync();
        }
    }
}
