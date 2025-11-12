using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 系统资源
    /// </summary>
    [Table("resource")]
    public class Resource
    {
        [Key]
        [Column("resource_id", TypeName = "varchar(36)")]
        public Guid ResourceId { get; set; }
        [Column("resource_name")]
        public string ResourceName { get; set; }
        [Column("resource_path")]
        public string ResourcePath { get; set; }
        [Column("resource_type")]
        public ResourceTypeEnum ResourceType { get; set; }

        [Column("description")]
        public string Description { get; set; }
    }
}
