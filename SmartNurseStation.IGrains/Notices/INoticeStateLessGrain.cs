using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Notices;

namespace SmartNurseStation.IGrains.Notices;

public interface INoticeStateLessGrain : IStateLessGrain<Notice>
{
    Task<PageList<NoticeView>> GetPageList(PageQuery<NoticeQuery> pageQuery);
}
