using SmartNurseStation.Constant;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Dept;

namespace SmartNurseStation.Grains
{
    public class DepartmentStateLessGrain : BaseStateLessGrain<Department>, IDepartmentStateLessGrain
    {

        public async Task Add(Department dept)
        {
            await EFHelper.InsertAsync(dept);
        }

        public async Task<List<DepartmentView>> GetAllList(Guid? rootDeptId)
        {
            var query = from dept in DBContext.Department select dept;

            var allList = await query.ToListAsync();
            if (rootDeptId.HasValue)
            {
                var list = new List<DepartmentView>();
                var current = allList.First(o => o.DepartmentId == rootDeptId.Value);
                list.Add(new DepartmentView { DeptmentId = current.DepartmentId, DeptmentName = current.DeptmentName, ParentId = current.ParentId });
                RecursionDept(current, list, allList);
                return list;
            }
            return allList.Select(dept => new DepartmentView { DeptmentId = dept.DepartmentId, DeptmentName = dept.DeptmentName, ParentId = dept.ParentId }).ToList();
        }

        private void RecursionDept(Department node, List<DepartmentView> list, List<Department> all)
        {
            foreach (var dept in all.Where(o => o.ParentId == node.DepartmentId))
            {
                list.Add(new DepartmentView { DeptmentId = dept.DepartmentId, DeptmentName = dept.DeptmentName, ParentId = dept.ParentId });
                RecursionDept(dept, list, all);
            }
        }


        public async Task<DepartmentNode> GetAllTree(Guid? rootDeptId)
        {
            var query = from dept in DBContext.Department select dept;

            var allList = await query.ToListAsync();
            var ancient = allList.First(o => (rootDeptId.HasValue && o.ParentId == rootDeptId.Value) || (!rootDeptId.HasValue && o.ParentId == Guid.Empty));
            DepartmentNode rootNode = new DepartmentNode { ParentId = ancient.ParentId, DeptmentId = ancient.DepartmentId, DeptmentName = ancient.DeptmentName };
            RecursionDept(rootNode, allList);
            return rootNode;
        }

        private void RecursionDept(DepartmentNode node, List<Department> all)
        {
            foreach (var dept in all.Where(o => o.ParentId == node.DeptmentId))
            {
                var childNode = new DepartmentNode { DeptmentId = dept.DepartmentId, DeptmentName = dept.DeptmentName, ParentId = dept.ParentId };
                node.Children.Add(childNode);
                RecursionDept(childNode, all);
            }
        }

        public async Task<List<Department>> GetAuthorityDeptList()
        {
            var deptStateLessGrain = GrainFactory.GetGrain<IDepartmentStateLessGrain>(0);
            var list = await deptStateLessGrain.GetCurrentTree(this.UserStatus!.DeptId);
            return list;
        }


        public async Task<List<Department>> GetCurrentTree(Guid deptId)
        {
            var all = await EFHelper.GetListAsync<Department>(null);
            var list = new List<Department>();

            var current = all.FirstOrDefault(o => o.DepartmentId == deptId);
            if (current != null)
            {
                list.Add(current);
                RecursionDept(current, list, all);
            }
            return list;

        }
        private void RecursionDept(Department node, List<Department> res, List<Department> all)
        {
            foreach (var dept in all.Where(o => o.ParentId == node.DepartmentId))
            {
                res.Add(dept);
                RecursionDept(dept, res, all);
            }
        }

    }
}
