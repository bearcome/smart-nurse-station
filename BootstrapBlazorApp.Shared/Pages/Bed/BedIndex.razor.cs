using SmartNurseStation.ViewModel.BedModel;

namespace BootstrapBlazorApp.Shared.Pages.Bed
{
    public partial class BedIndex : BaseComponent
    {
        private BedQuery SearchModel { get; set; } = new BedQuery();

        private Table<BedView> TableRel;

        private async Task<QueryData<BedView>> OnQueryAsync(QueryPageOptions options)
        {
            return await base.OnQueryAsync<BedView, BedQuery>("bed/page/list", SearchModel, options);
        }


        /// <summary>
        /// 编辑床位信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAddBed()
        {

            var op = new DialogOption()
            {
                Title = "新增床位",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<BedForm>(new Dictionary<string, object?>()
            {
                {  nameof(BedForm.BedModel),new BedEdit(){ BedId=Guid.NewGuid()}},
                { nameof(BedForm.OnClose), new Action(async () =>{
                    await TableRel.QueryAsync();
                    await op.Dialog.Close();
                }) },
                { nameof(BedForm.IsAdd),true }
            }).Render();

            await base.DialogService.Show(op);
        }

        /// <summary>
        /// 编辑床位信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnEditBed(BedView bed)
        {
            var res = await HttpService.GetFromJsonAsync<BedEdit>($"bed/{bed.BedId}");
            var op = new DialogOption()
            {
                Title = "编辑床位信息",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<BedForm>(new Dictionary<string, object?>
            {
                { nameof(BedForm.BedModel),res! },
                {
                    nameof(BedForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(BedForm.IsAdd),false}
            }).Render();

            await DialogService.Show(op);
        }

        private async Task OnDeleteBed(BedView bed)
        {
            await base.DeleteAsync($"bed/{bed.BedId}");
            await TableRel.QueryAsync();
        }



    }
}
