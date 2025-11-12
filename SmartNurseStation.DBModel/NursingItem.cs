using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 护理项
    /// </summary>
    [Table("nursing_item")]
    public class NursingItem
    {
        [Key]
        [Column("nursing_item_id", TypeName = "varchar(36)")]
        public Guid ItemId { get; set; }


        [Column("dic_text", TypeName = "varchar(50)")]
        public string ItemText { get; set; }

    }
}
