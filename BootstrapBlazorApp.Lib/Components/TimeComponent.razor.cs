namespace BootstrapBlazorApp.Lib.Components;

public partial class TimeComponent
{
    private DateTime CurrentTime = DateTime.Now;
    protected override async Task OnInitializedAsync()
    {
        await base.OnInitializedAsync();
        _ = RefreshAsync();
    }
    private async Task RefreshAsync()
    {
        using (var timer = new PeriodicTimer(TimeSpan.FromSeconds(1)))
        {
            //在到达指定周期后执行方法
            while (await timer.WaitForNextTickAsync())
            {
                CurrentTime = DateTime.Now;
                this.StateHasChanged();

            }
        }
    }
    //private async Task RefreshAsync()
    //{
    //    await Task.Delay(1000);
    //    CurrentTime = DateTime.Now;
    //    _ = RefreshAsync();
    //    this.StateHasChanged();
    //}

    private string GetDayOfWeek()
    {
        switch (CurrentTime.DayOfWeek)
        {

            case DayOfWeek.Monday:
                return "周一";
            case DayOfWeek.Tuesday:
                return "周二";
            case DayOfWeek.Wednesday:
                return "周三";
            case DayOfWeek.Thursday:
                return "周四";
            case DayOfWeek.Friday:
                return "周五";
            case DayOfWeek.Saturday:
                return "周六";
            case DayOfWeek.Sunday:
                return "周日";
            default:
                return "周日";
        }
    }
}