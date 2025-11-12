using BootstrapBlazorApp.Shared.Services;
using SmartNurseStation.ViewModel.Dept;

namespace BootstrapBlazorApp.Shared.Data
{
    public class DeptSelectedItemService
    {
        private readonly HttpService _httpService;
        public List<SelectedItem> DeptChildrenItems { get; private set; } = new List<SelectedItem>();

        public DeptSelectedItemService(HttpService httpService)
        {
            _httpService = httpService;
        }


        public async Task InitAsync(bool withEmptyItem = true)
        {
            DeptChildrenItems.Clear();
            var deptChildren = await _httpService.GetFromJsonAsync<List<DepartmentView>>("department/children");
            if (deptChildren != null)
            {
                DeptChildrenItems.AddRange(deptChildren.Select(o => new SelectedItem { Text = o.DeptmentName, Value = o.DeptmentId.ToString() }));
            }
            if (withEmptyItem)
            {
                DeptChildrenItems.Insert(0, EmptySelect.EmptyItem);
            }
        }



    }
}
