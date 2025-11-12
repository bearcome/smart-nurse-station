using SmartNurseStation.ViewModel.Duty;

namespace BootstrapBlazorApp.Shared.Pages.Duty;

public partial class DutySetting
{
    [Parameter]
    public Action? OnClose { get; set; }
    private Table<DutyView> TableRel;

    private Guid? SelectedNurseId { get; set; }
    private List<SelectedItem>? CheckBoxSelectItems { get; set; }

    private IEnumerable<Guid> BedListOfCurrentNurse { get; set; } = new List<Guid>();


    protected override async Task OnInitializedAsync()
    {
        var bedList = await HttpService.GetFromJsonAsync<List<SelectItem<Guid>>>("bed/list");
        CheckBoxSelectItems = bedList?.Select(x => new SelectedItem { Text = $"{x.Name}床", Value = x.Value.ToString() }).ToList();
        await base.OnInitializedAsync();
    }

    private async Task<QueryData<DutyView>> OnQueryAsync(QueryPageOptions options)
    {
        string url = $"duty/list";
        var list = await base.GetFromJsonAsync<List<DutyView>>(url);

        list = list ?? new List<DutyView>();
        var res = new QueryData<DutyView>()
        {
            Items = list,
            TotalCount = list.Count(),
            IsSorted = false,
            IsFiltered = false,
            IsSearch = true
        };
        return res;
    }

    private async Task SelectChanged(List<DutyView> selectedItem)
    {
        var bedList = await HttpService.GetFromJsonAsync<List<SelectItem<Guid>>>("bed/list");
        BedListOfCurrentNurse = selectedItem.FirstOrDefault()?.BedList?.Select(x => x.Value).ToList() ?? new List<Guid>();
        SelectedNurseId = selectedItem.FirstOrDefault()?.NurseId;
    }

    private async Task SaveNurseDuty()
    {
        if (SelectedNurseId == null)
        {
            await ToastService.Warning("操作无效","请选择医护人员");
            return;
        }

        var list = new List<NurseDuty>();
        if (BedListOfCurrentNurse != null)
        {
            foreach (var bed in BedListOfCurrentNurse)
            {
                list.Add(new NurseDuty { NurseDutyId = Guid.NewGuid(), BedId = bed, NurseId = SelectedNurseId.Value });
            }
        }

        var success = await HttpService.PostAsJsonAsync<List<NurseDuty>>($"duty/{SelectedNurseId}", list);

        if (success)
        {
            await ToastSuccess();
            await TableRel.QueryAsync();
            OnClose?.Invoke();

        }
    }
}