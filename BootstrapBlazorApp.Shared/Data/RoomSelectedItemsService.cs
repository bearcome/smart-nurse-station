namespace BootstrapBlazorApp.Shared.Data
{
    public class RoomSelectedItemsService
    {
        private readonly HttpService _httpService;
        public List<SelectedItem> RoomNoItems { get; private set; } = new List<SelectedItem>();

        public RoomSelectedItemsService(HttpService httpService)
        {
            _httpService = httpService;
        }

        public async Task InitAsync(bool withEmptyItem=true)
        {
            RoomNoItems.Clear();
         
            var roomRes = await _httpService.GetFromJsonAsync<List<SelectItem<Guid>>>("room/select/items");
            if (roomRes != null)
            {
                RoomNoItems.AddRange(roomRes.Select(o => new SelectedItem { Text = o.Name, Value = o.Value.ToString() }));
            }
            if (withEmptyItem)
            {
                RoomNoItems.Insert(0, EmptySelect.EmptyItem);
            }
        }




    }
}
