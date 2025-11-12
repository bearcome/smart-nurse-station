namespace BootstrapBlazorApp.Shared.Data
{
    public class PatientSelectedItemsService
    {
        private readonly HttpService _httpService;
        public List<SelectedItem> PatientItems { get; private set; } = new List<SelectedItem>();

        public PatientSelectedItemsService(HttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task InitAsync(bool withEmptyItem = true)
        {
            PatientItems.Clear();
            var patientRes = await _httpService.GetFromJsonAsync<List<SelectItem<Guid>>>("patient/list");

            if (patientRes != null)
            {
                PatientItems.AddRange(patientRes.Select(o => new SelectedItem { Text = o.Name, Value = o.Value.ToString() }));
            }
            if (withEmptyItem)
            {
                PatientItems.Insert(0, EmptySelect.EmptyItem);
            }
        }




    }
}
