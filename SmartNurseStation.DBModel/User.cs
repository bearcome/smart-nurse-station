using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 用户
    /// </summary>
    [Table("user")]
    [Index(nameof(UserName),IsUnique =true)]
    public class User
    {
        [Key]
        [Column("user_id", TypeName = "varchar(36)")]
        public Guid UserId { get; set; }

        [Column("user_name")]
        [MaxLength(50)]
        [Required]
        public string UserName { get; set; }

        [Column("user_password")]
        [MaxLength(500)]
        public string UserPassword { get; set; }
        [Column("real_name")]
        [MaxLength(50)]
        public string RealName { get; set; }
        [Column("deptment_id", TypeName = "varchar(36)")]
        public Guid DepartmentId { get; set; }
        [Column("role_id", TypeName = "varchar(36)")]
        public Guid RoleId { get; set; }
        [Column("group", TypeName = "varchar(36)")]
        public Guid? GroupId { get; set; }
       
    }
}
