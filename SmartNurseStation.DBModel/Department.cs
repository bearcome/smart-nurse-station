using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 科室
    /// </summary>
    [Table("department")]
    public class Department
    {
        [Key]
        [Column("deptment_id", TypeName = "varchar(36)")]
        public Guid DepartmentId { get; set; }
        [Column("deptment_name")]
        [Display(Name = "科室")]
        public string DeptmentName { get; set; }
        [Column("parent_id", TypeName = "varchar(36)")]
        public Guid ParentId { get; set; }

        [Column("director")]
        [Display(Name = "科主任")]
        public string? Director { get; set; }

        [Column("head_nurse")]
        [Display(Name = "护士长")]
        public string? HeadNurse { get; set; }
    }
}
