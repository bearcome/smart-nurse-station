using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.ViewModel.Notices
{
    public class NoticeView
    {
        public Guid NoticeId { get; set; }

        [Display(Name = "标题")]
        public string NoticeTitle { get; set; }
        [Display(Name = "发布人")]
        public string NoticePublisher { get; set; }

        [DefSort]
        [Display(Name = "发布时间")]
        public DateTime PubTime { get; set; }
    }
}
