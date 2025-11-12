namespace BootstrapBlazorApp.Shared.Data
{
    public class RoleSelectedItemService
    {
        public IEnumerable<SelectedItem> RoleItems => Role.RoleList.Select(o => new SelectedItem { Text = o.RoleName, Value = o.RoleId.ToString() }).ToList();
    }
}
