namespace SmartNurseStation.ViewModel.Duty;

public class DutyView
{
    public Guid NurseId { get; set; }
    [Display(Name ="护士姓名")]
    public string NurseName { get; set; }

    public IEnumerable<SelectItem<Guid>>? BedList { get; set; }
}