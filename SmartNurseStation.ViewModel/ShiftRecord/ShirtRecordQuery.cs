
namespace SmartNurseStation.ViewModel.ShiftRecord;

public class ShirtRecordQuery : ISearchModel
{
    public DateTime? StartTime { get; set; }
    public DateTime? EndTime { get; set; }

    public string ToQueryString(string prefix)
    {
        return $"{prefix}{nameof(StartTime)}={StartTime?.ToString(Constants.DateTimeFormatWithSecond)}&{prefix}{nameof(EndTime)}={EndTime?.ToString(Constants.DateTimeFormatWithSecond)}";
    }
}