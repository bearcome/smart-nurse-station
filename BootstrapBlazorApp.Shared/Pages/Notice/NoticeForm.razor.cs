namespace BootstrapBlazorApp.Shared.Pages.Notice;
public partial class NoticeForm
{
    [Parameter]
    public Action? OnClose { get; set; }
    [Parameter]
    public SmartNurseStation.DBModel.Notice NoticeModel { get; set; }
    [Parameter]
    public bool IsAdd { get; set; }





    private async Task AddOrUpdateNotice(EditContext context)
    {
        if (string.IsNullOrEmpty(NoticeModel.Content))
        {
            await ToastService.Warning("操作无效", "通知内容不能为空");
            return;
        }
        bool success = false;
        if (IsAdd)
        {
            success = await base.PostAsJsonAsync<SmartNurseStation.DBModel.Notice>($"notice", NoticeModel);
        }
        else
        {
            success = await base.PutAsJsonAsync<SmartNurseStation.DBModel.Notice>($"notice", NoticeModel);
        }
        if (success)
            OnClose?.Invoke();
    }
}