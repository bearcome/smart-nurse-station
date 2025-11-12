namespace BootstrapBlazorApp.Shared.Pages.ShiftReord;

public partial class ShiftRecordForm
{
    [Inject, NotNull]
    private NavigationManager? NavigationManager { get; set; }


    public NursingShiftRecord NursingShiftRecord = new NursingShiftRecord { ShiftRecordId = Guid.NewGuid(), UpdateTime = DateTime.Now };



    private async Task AddShiftRecord(EditContext editContext)
    {
        if (string.IsNullOrEmpty(NursingShiftRecord.Base64Content)  && string.IsNullOrEmpty(NursingShiftRecord.TextContent))
        {
            await ToastService.Warning("操作无效", "交班记录不能为空");
            return;
        }
        var res = await HttpService.PostAsJsonAsync<NursingShiftRecord>("shiftrecord", NursingShiftRecord);
        if (res)
            await ToastSuccess();
        //OnClose?.Invoke();
        NavigationManager.NavigateTo("/shiftrecord/index");
    }
}