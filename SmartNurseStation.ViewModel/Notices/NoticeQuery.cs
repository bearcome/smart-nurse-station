using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.Notices
{
    public class NoticeQuery : ISearchModel
    {
        public string? Title { get; set; }
        public DateTime? StartDate { get; set; }
        public DateTime? EndDate { get; set; }

        public string ToQueryString(string prefix) => $"{prefix}{nameof(Title)}={Title}&{prefix}{nameof(StartDate)}={StartDate?.ToString(Constant.Constants.DateFormat)}&{prefix}{nameof(EndDate)}={EndDate?.AddDays(1).ToString(Constant.Constants.DateFormat)}";
    }
}
