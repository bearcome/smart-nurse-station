using SmartNurseStation.ViewModel.ShiftRecord;

namespace BootstrapBlazorApp.Shared.Pages.ShiftReord;

public partial class ShiftRecordIndex
{
    [Inject]
    [NotNull]
    private NavigationManager? NavigationManager { get; set; }
    private ShirtRecordQuery SearchModel { get; set; } = new ShirtRecordQuery();

    [NotNull]
    private Table<NursingShiftRecord>? TableRel;


    private async Task<QueryData<NursingShiftRecord>> OnQueryAsync(QueryPageOptions options)
    {
        return await base.OnQueryAsync<NursingShiftRecord, ShirtRecordQuery>("shiftrecord/page/list", SearchModel, options);
    }




    private async Task OnPreviewShiftRecord(NursingShiftRecord shiftRecord)
    {
        var op = new DialogOption()
        {
            Title = "交班记录",
            ShowFooter = false,
            Size = Size.ExtraLarge,
        };
        op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<ShiftRecordPreview>(new Dictionary<string, object?>
        {
            { nameof(ShiftRecordPreview.NursingShiftRecord),shiftRecord},

        }).Render();

        await DialogService.Show(op);
    }

    private  Task AddShiftRecord()
    {
        NavigationManager.NavigateTo("/shiftrecord/form");
        return Task.CompletedTask;
        //var op = new DialogOption()
        //{
        //    Title = "交班记录",
        //    ShowFooter = false,
        //    Size = Size.ExtraLarge,
        //};
        //op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<ShiftRecordForm>(new Dictionary<string, object?>
        //{
        //    { nameof(ShiftRecordForm.NursingShiftRecord),new NursingShiftRecord{ ShiftRecordId=Guid.NewGuid(),UpdateTime=DateTime.Now} },
        //    { nameof(ShiftRecordForm.IsAdd),true },
        //    { nameof(ShiftRecordForm.OnClose),
        //        new Action( async()=>{
        //            await op.Dialog.Close();
        //            await TableRel.OnSearch();
        //        })
        //    }

        //}).Render();

        //await DialogService.Show(op);
    }

    //private async Task OnEditShiftRecord(NursingShiftRecord nursingShiftRecord)
    //{
    //    var op = new DialogOption()
    //    {
    //        Title = "交班记录",
    //        ShowFooter = false,
    //        Size = Size.ExtraLarge,
    //    };
    //    op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<ShiftRecordForm>(new Dictionary<string, object?>
    //    {
    //        { nameof(ShiftRecordForm.NursingShiftRecord),nursingShiftRecord },
    //        { nameof(ShiftRecordForm.IsAdd),false },
    //        { nameof(ShiftRecordForm.OnClose),
    //            new Action( async()=>{
    //                await op.Dialog.Close();
    //                await TableRel.OnSearch();
    //            })
    //        }

    //    }).Render();

    //    await DialogService.Show(op);
    //}

    private async Task OnDeleteShiftRecord(NursingShiftRecord shiftRecord)
    {
        await base.DeleteAsync($"shiftrecord/{shiftRecord.ShiftRecordId}");
        await TableRel.QueryAsync();
    }
}