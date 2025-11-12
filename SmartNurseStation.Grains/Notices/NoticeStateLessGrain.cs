using SmartNurseStation.Common.Extensions;
using SmartNurseStation.IGrains.Notices;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Notices;

namespace SmartNurseStation.Grains.Notices
{
    public class NoticeStateLessGrain : BaseStateLessGrain<Notice>, INoticeStateLessGrain
    {

        public async Task<PageList<NoticeView>> GetPageList(PageQuery<NoticeQuery> pageQuery)
        {
            var query = from n in DBContext.Notice
                        select new NoticeView
                        {
                            NoticeId = n.NoticeId,
                            NoticePublisher = n.NoticePublisher,
                            NoticeTitle = n.NoticeTitle,
                            PubTime = n.PubTime
                        };

            if (!string.IsNullOrEmpty(pageQuery.SearchModel.Title))
            {
                query = query.Where(o => o.NoticeTitle.Contains(pageQuery.SearchModel.Title));
            }
            if (pageQuery.SearchModel.StartDate.HasValue)
            {
                query = query.Where(o => o.PubTime >= pageQuery.SearchModel.StartDate.Value);
            }
            if (pageQuery.SearchModel.EndDate.HasValue)
            {
                query = query.Where(o => o.PubTime <= pageQuery.SearchModel.EndDate.Value);
            }
            return await query.ToPageListSearchAsync<NoticeView, NoticeQuery>(pageQuery);
            

        }
    }
}
