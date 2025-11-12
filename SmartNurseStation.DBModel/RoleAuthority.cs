using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 角色权限
    /// </summary>
    [Table("role_authority")]
    public class RoleAuthority
    {
        [Key]
        [Column("role_authority_id", TypeName = "varchar(36)")]
        public Guid RoleAuthorityId { get; set; }
        [Column("role_id", TypeName = "varchar(36)")]
        public Guid RoleId { get; set; }
        [Column("resource_id", TypeName = "varchar(36)")]
        public Guid ResourceId { get; set; }

    }
}
