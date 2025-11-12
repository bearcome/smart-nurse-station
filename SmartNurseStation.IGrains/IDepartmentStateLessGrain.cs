using SmartNurseStation.ViewModel.Dept;

namespace SmartNurseStation.IGrains
{
    public interface IDepartmentStateLessGrain : IStateLessGrain<Department>
    {
        Task Add(Department dept);
        Task<List<DepartmentView>> GetAllList(Guid? rootDeptId);
        Task<List<Department>> GetAuthorityDeptList();
        Task<DepartmentNode> GetAllTree(Guid? rootDeptId);
        Task<List<Department>> GetCurrentTree(Guid deptId);
    }
}
