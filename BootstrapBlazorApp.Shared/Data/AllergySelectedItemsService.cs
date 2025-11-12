

namespace BootstrapBlazorApp.Shared.Data;
public class AllergySelectedItemsService
{
    private readonly HttpService _httpService;
    public List<SelectedItem> AllergyItems { get; private set; }= new List<SelectedItem>();

    public AllergySelectedItemsService(HttpService httpService)
    {
        _httpService = httpService;
    }

    public async Task InitAsync()
    {
        AllergyItems.Clear();
       
        var allergyRes = await _httpService.GetFromJsonAsync<List<string>>("allergy/items");
        if (allergyRes != null)
        {
            
            AllergyItems.AddRange(allergyRes.Select(o => new SelectedItem
            {
                Text = o,
                Value = o
            }));
        }
        
    }




}