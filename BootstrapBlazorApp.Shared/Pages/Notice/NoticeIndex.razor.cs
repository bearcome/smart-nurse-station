using SmartNurseStation.ViewModel.Notices;

namespace BootstrapBlazorApp.Shared.Pages.Notice
{
    public partial class NoticeIndex
    {
        private NoticeQuery SearchModel = new NoticeQuery();
        private DateTimeRangeValue DateTimeRangeVal = new DateTimeRangeValue() { Start = DateTime.Now.AddMonths(-3), End = DateTime.Now };

        private Table<NoticeView> TableRel;


        private async Task<QueryData<NoticeView>> OnQueryAsync(QueryPageOptions options)
        {
            SearchModel.StartDate = DateTimeRangeVal.Start;
            SearchModel.EndDate = DateTimeRangeVal.End;
            return await base.OnQueryAsync<NoticeView, NoticeQuery>("notice/page/list", SearchModel, options);
        }


        /// <summary>
        /// 新增床头屏信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAddNotice()
        {
            var op = new DialogOption()
            {
                Title = "新增通知",
                ShowFooter = false,
                Size = Size.ExtraLarge,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<NoticeForm>(new Dictionary<string, object?>
            {
                { nameof(NoticeForm.NoticeModel),new SmartNurseStation.DBModel.Notice(){ NoticeId=Guid.NewGuid(),PubTime = DateTime.Now } },
                {
                    nameof(NoticeForm.OnClose), new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(NoticeForm.IsAdd),true }
            }).Render();

            await DialogService.Show(op);
        }

        /// <summary>
        /// 编辑通知
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnEditNotice(NoticeView notice)
        {
            var res = await base.GetFromJsonAsync<SmartNurseStation.DBModel.Notice>($"notice/{notice.NoticeId}");

            var op = new DialogOption()
            {
                Title = "编辑通知",
                ShowFooter = false,
                Size = Size.ExtraLarge,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<NoticeForm>(new Dictionary<string, object?>
            {
                { nameof(NoticeForm.NoticeModel),res! },
                {
                    nameof(NoticeForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(NoticeForm.IsAdd),false}
            }).Render();

            await DialogService.Show(op);
        }

        private async Task OnPreviewNotice(NoticeView notice)
        {
            var res = await base.GetFromJsonAsync<SmartNurseStation.DBModel.Notice>($"notice/{notice.NoticeId}");

            var op = new DialogOption()
            {
                Title = "查看通知",
                ShowFooter = false,
                Size = Size.ExtraLarge,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<NoticePreview>(new Dictionary<string, object?>
            {
                { nameof(NoticePreview.NoticeModel),res! },
            }).Render();

            await DialogService.Show(op);
        }



        private async Task OnDeleteNotice(NoticeView notice)
        {
            await base.DeleteAsync($"notice/{notice.NoticeId}");
            await TableRel.QueryAsync();
        }
    }
}
