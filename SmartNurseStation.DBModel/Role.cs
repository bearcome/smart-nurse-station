namespace SmartNurseStation.DBModel;

/// <summary>
/// 角色
/// </summary>
public class Role
{
    /// <summary>
    /// 全部角色
    /// </summary>
    private static readonly List<Role> FullRoleList;
    /// <summary>
    /// 除系统管理员外的其他角色
    /// </summary>
    public static readonly List<Role> RoleList;
   

    public static readonly Role SysAdmin = new Role { RoleId = Guid.Parse("D1115262-3C29-4842-AF10-57C19E251CF0"), RoleCode = nameof(SysAdmin), RoleName = "系统管理员", Description = "系统管理员" };
    /// <summary>
    /// 整个科室的权限
    /// </summary>
    public static readonly Role Admin = new Role { RoleId = Guid.Parse("5E76A1F0-51D1-414F-979A-BE2BB3E766E6"), RoleCode = nameof(Admin), RoleName = "科室管理员", Description = "科室管理员" };

    public static readonly Role Nurser = new Role { RoleId = Guid.Parse("5C1CA9B5-3436-4B8B-8B5E-772F3C6B0BE1"), RoleCode = nameof(Nurser), RoleName = "护士", Description = "护士" };
    public static readonly Role Doctor = new Role { RoleId = Guid.Parse("1C54E583-5604-4773-8B04-4D7258037C14"), RoleCode = nameof(Nurser), RoleName = "医生", Description = "医生" };

    public static Role GetRoleById(Guid roleId) => FullRoleList.First(o => o.RoleId == roleId);

    static Role()
    {
        //不含系统管理员  该角色对用户受限 
        RoleList = new List<Role> {  Admin, Nurser, Doctor };
        FullRoleList = new List<Role> { SysAdmin, Admin, Nurser, Doctor };
    }
    private Role() { }

    public Guid RoleId { get; private set; }
    public string RoleCode { get; private set; }
    public string RoleName { get; private set; }
    public string Description { get; private set; }
}