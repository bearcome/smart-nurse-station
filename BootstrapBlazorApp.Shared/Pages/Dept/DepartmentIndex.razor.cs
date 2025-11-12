using SmartNurseStation.ViewModel.Dept;

namespace BootstrapBlazorApp.Shared.Pages.Dept
{
    public partial class DepartmentIndex : BaseComponent
    {

        private DepartmentQuery SearchModel { get; set; } = new DepartmentQuery();

        private Table<DepartmentNode> TableRel;


        private async Task<QueryData<DepartmentNode>> OnQueryAsync(QueryPageOptions options)
        {
            string url = $"department/tree";
            var list = await base.GetFromJsonAsync<List<DepartmentNode>>(url);

            var query = list!.AsQueryable();

            if (!string.IsNullOrEmpty(SearchModel.DeptName))
            {
                query = query.Where(o => o.DeptmentName.Contains(SearchModel.DeptName));
            }
            var res = new QueryData<DepartmentNode>()
            {
                Items = query.OrderBy(o => o.DeptmentName).Skip((options.PageIndex - 1) * options.PageItems).Take(options.PageItems).ToList(),
                TotalCount = query.Count(),
                IsSorted = false,
                IsFiltered = false,
                IsSearch = true
            };
            return res;
        }
        private Task<IEnumerable<DepartmentNode>> OnTreeExpand(DepartmentNode deptView)
        {
            return Task.FromResult((IEnumerable<DepartmentNode>)deptView.Children);
        }

        /// <summary>
        /// 新增科室
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnAddDept(DepartmentNode departmentNode)
        {
            var op = new DialogOption()
            {
                Title = "新增科室",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<DepartmentForm>(new Dictionary<string, object?>
            {
                { nameof(DepartmentForm.EditModel),new DepartmentEdit(){ DepartmentId=Guid.NewGuid(), ParentId= departmentNode.DeptmentId} },
                { nameof(DepartmentForm.OnClose), new Action(async () =>{
                    await TableRel.QueryAsync();
                    await op.Dialog.Close();
                })},
                { nameof(DepartmentForm.IsAdd),true}
            }).Render();

            await DialogService.Show(op);
        }

        /// <summary>
        /// 编辑床位信息
        /// </summary>
        /// <param name="item"></param>
        /// <returns></returns>
        private async Task OnEditRoom(DepartmentNode departmentNode)
        {
            var res = await base.GetFromJsonAsync<DepartmentEdit>($"department/{departmentNode.DeptmentId}");
            var op = new DialogOption()
            {
                Title = "编辑科室",
                ShowFooter = false,
                Size = Size.ExtraSmall,
            };
            op.BodyTemplate = BootstrapDynamicComponent.CreateComponent<DepartmentForm>(new Dictionary<string, object?>
            {
                { nameof(DepartmentForm.EditModel),res! },
                {
                    nameof(DepartmentForm.OnClose),
                    new Action(async () =>{
                        await TableRel.QueryAsync();
                        await op.Dialog.Close();
                    })
                },
                { nameof(DepartmentForm.IsAdd),false}
            }).Render();

            await DialogService.Show(op);
        }


        private async Task OnDeleteRoom(DepartmentNode dept)
        {
            if (dept.HasChildren)
            {
                await ToastService.Show(new ToastOption()
                {
                    Category = ToastCategory.Error,
                    Title = "操作失败",
                    Content = "该部门有下级部门，不能直接删除",
                });
                return;
            }
            await base.DeleteAsync($"department/{dept.DeptmentId}");

            await TableRel.QueryAsync();
        }



    }
}
