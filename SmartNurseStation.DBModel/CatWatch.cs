using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.DBModel
{

    /// <summary>
    /// 多嘴猫 腕表
    /// </summary>
    [Table("cat_watch")]
    public class CatWatch
    {
        [Key]
        [Column("cat_watch_id", TypeName = "varchar(36)")]
        [Display(Name ="腕表SN")]
        [Required]
        public string CatWatchId { get; set; }

        /// <summary>
        /// 别名
        /// </summary>
        [Column("watch_alias", TypeName = "varchar(36)")]
        [Display(Name = "别名")]
        [Required]
        public string WatchAlias { get; set; }

        [Column("group_id", TypeName = "varchar(36)")]
        [Display(Name = "分组 ")]
        [GuidNotEmpty]
        public Guid GroupId { get; set; }

        [Column("department_id", TypeName = "varchar(36)")]
        [Display(Name = "部门")]
        [GuidNotEmpty]
        public Guid DepartmentId { get; set; }
    }
}
