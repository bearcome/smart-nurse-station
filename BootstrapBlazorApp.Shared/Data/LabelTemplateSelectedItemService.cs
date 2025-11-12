using BootstrapBlazorApp.Shared.Services;

namespace BootstrapBlazorApp.Shared.Data
{
    public class LabelTemplateSelectedItemService
    {
        private readonly HttpService _httpService;
        public List<SelectedItem> LabelTemplateItems { get; private set; } = new();

        public LabelTemplateSelectedItemService(HttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task InitAsync(bool withEmptyItem =true)
        {
            LabelTemplateItems.Clear();
           

            var res = await _httpService.GetFromJsonAsync<List<SelectItem<Guid>>>("labeltemplate/items");
            if (res != null)
            {
                LabelTemplateItems.AddRange(res.Select(o => new SelectedItem { Text = o.Name, Value = o.Value.ToString() }));
            }
            if (withEmptyItem)
            {
                LabelTemplateItems.Insert(0, EmptySelect.EmptyItem);
            }
        }

    }
}
