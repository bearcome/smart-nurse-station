namespace BootstrapBlazorApp.Shared.Data;

public class BedSelectedItemFroPatientService
{
    private readonly HttpService _httpService;
    public List<SelectedItem> BedNoEnabledItems { get; private set; } = new();
    public List<SelectedItem> BedNoAllItems { get; private set; } = new();

    public BedSelectedItemFroPatientService(HttpService httpService)
    {
        _httpService = httpService;
    }

    public async Task InitAsync(bool withEmptyItem = true)
    {

        var bedRes = await _httpService.GetFromJsonAsync<List<SelectItem<Guid>>>("bed/select/items/for/patient");

        if (bedRes != null)
        {
            BedNoEnabledItems = bedRes.Select(o => new SelectedItem { Text = o.Name, Value = o.Value.ToString(), IsDisabled = o.Disabled }).ToList();
            BedNoAllItems = bedRes.Select(o => new SelectedItem { Text = o.Name, Value = o.Value.ToString() }).ToList();
        }
        if (withEmptyItem)
        {
            BedNoEnabledItems.Insert(0, EmptySelect.EmptyItem);
            BedNoAllItems.Insert(0, EmptySelect.EmptyItem);
        }

    }

}