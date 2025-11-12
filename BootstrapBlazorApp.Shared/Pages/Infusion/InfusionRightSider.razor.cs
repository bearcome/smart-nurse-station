using System.Collections.ObjectModel;
using BootstrapBlazorApp.Shared.Pages.Notice;
using BootstrapBlazorApp.Shared.Services;
using SmartNurseStation.ViewModel.Notices;
using SmartNurseStation.ViewModel.Warning;

namespace BootstrapBlazorApp.Shared.Pages.Infusion
{
    public partial class InfusionRightSider
    {

        [NotNull]
        [CascadingParameter]
        public ObservableCollection<WarningInfo>? WarningInfoList { get; set; }

        private IEnumerable<NoticeView>? NoticeList;

        protected override async Task OnInitializedAsync()
        {
            WarningInfoList.CollectionChanged += async (sender, e) =>
            {
                await this.InvokeAsync(() => this.StateHasChanged());
            };
            await InitNoticeListAsync();
            await base.OnInitializedAsync();
        }
        protected override void OnAfterRender(bool firstRender)
        {
            base.OnAfterRender(firstRender);
        }
        private async Task StopInfusionWarning(WarningInfo warning)
        {
            var success = await HttpService.PostAsJsonAsync<WarningInfo>("warning/infusion/stop", warning);
            if (success)
                WarningInfoList.Remove(warning);
        }


        private async Task StopCallingWarning(WarningInfo warning)
        {

            var success = await HttpService.PostAsJsonAsync<WarningInfo>("warning/calling/stop", warning);
            if (success)
                WarningInfoList.Remove(warning);
        }

        private async Task InitNoticeListAsync()
        {
            var noticeQuery = new QueryPageOptions
            {
                PageIndex = 1,
                PageItems = 5,

            };
            var pageList = await OnQueryAsync<NoticeView, NoticeQuery>("notice/page/list", new NoticeQuery(), noticeQuery);
            NoticeList = pageList?.Items;
        }

        private async Task OnPreviewNotice(NoticeView notice)
        {
            var res = await HttpService.GetFromJsonAsync<SmartNurseStation.DBModel.Notice>($"notice/{notice.NoticeId}");

            var op = new DialogOption()
            {
                Title = "通知查看",
                ShowFooter = false,
                Size = Size.ExtraLarge,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<NoticePreview>(new Dictionary<string, object?>
            {
                { nameof(NoticePreview.NoticeModel),res! },
            }).Render();

            await DialogService.Show(op);
        }


    }
}
