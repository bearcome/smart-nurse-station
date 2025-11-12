using SmartNurseStation.ViewModel.InfusionPump.Model;

namespace BootstrapBlazorApp.Shared.Pages.InfusionPumpPage;

public partial class PumpList : BaseComponent
{

    [NotNull]
    private Table<PumpView>? TableRel;


    private async Task<QueryData<PumpView>> OnQueryAsync(QueryPageOptions options)
    {
        return await base.OnQueryListAsync<PumpView>("infusionpump/list", options);
    }



    /// <summary>
    /// 新增输液泵
    /// </summary>
    /// <param name="item"></param>
    /// <returns></returns>
    private async Task OnAddPump()
    {

        var op = new DialogOption()
        {
            Title = "新增输液泵",
            ShowFooter = false,
            Size = Size.ExtraSmall,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<PumpForm>(new Dictionary<string, object?>
            {
                { nameof(PumpForm.PumpModel),new InfusionPump{ InfusionPumpId=Guid.NewGuid() } },
                {
                    nameof(PumpForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
            }).Render();

        await DialogService.Show(op);
    }


    private async Task OnBindBed(PumpView pump)
    {
        var op = new DialogOption()
        {
            Title = "绑定默认床位",
            ShowFooter = false,
            Size = Size.ExtraSmall,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<PumpBedBindDialog>(new Dictionary<string, object?>
            {
                { nameof(PumpBedBindDialog.PumpView),pump },
                {
                    nameof(PumpForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
            }).Render();

        await DialogService.Show(op);
    }

    private async Task OnDeletePump(PumpView pump)
    {
        await base.DeleteAsync($"infusionpump/{pump.InfusionPumpId}");
        await TableRel.QueryAsync();
    }
}