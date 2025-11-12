namespace BootstrapBlazorApp.Shared.Data;
public class DietSelectedItemService
{
    private readonly HttpService _httpService;
    public List<SelectedItem> DietItems { get; private set; } = new List<SelectedItem>();

    public DietSelectedItemService(HttpService httpService)
    {
        _httpService = httpService;
    }

    public async Task InitAsync()
    {
        DietItems.Clear();
      
        var dietRes = await _httpService.GetFromJsonAsync<List<string>>("diet/items");
        if (dietRes != null)
        {
            DietItems.AddRange(dietRes.Select(o => new SelectedItem { Text = o, Value = o }));
        }
    }




}
