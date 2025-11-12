using SmartNurseStation.Constant;

namespace SmartNurseStation.ViewModel.TagValue;
public  class AreaValue
{
    public string? Label { get; set; }
    public string? Value { get; set; }

    public List<string>? ValueList => Value?.Split(Constants.SplitChars, StringSplitOptions.RemoveEmptyEntries).ToList();
}