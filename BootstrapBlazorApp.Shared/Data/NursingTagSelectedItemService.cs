using BootstrapBlazorApp.Shared.Services;

namespace BootstrapBlazorApp.Shared.Data
{
    public class NursingTagSelectedItemService
    {
        private readonly HttpService _httpService;
        public List<SelectedItem> NursingTagItems { get; private set; }=new List<SelectedItem>();

        public NursingTagSelectedItemService(HttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task InitAsync()
        {
            NursingTagItems.Clear();


            var nursingRes = await _httpService.GetFromJsonAsync<List<string>>("nursing/items");
            if (nursingRes != null)
            {
                NursingTagItems.AddRange(nursingRes.Select(o => new SelectedItem
                {
                    Text = o,
                    Value = o
                }));
            }

           
        }
    }
}
