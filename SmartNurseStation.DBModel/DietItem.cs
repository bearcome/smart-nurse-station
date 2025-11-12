using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 饮食注意项
    /// </summary>
    [Table("diet_item")]
    public class DietItem
    {
        [Key]
        [Column("diet_item_id", TypeName = "varchar(36)")]
        public Guid ItemId { get; set; }


        [Column("dic_text", TypeName = "varchar(50)")]
        public string ItemText { get; set; }

    }
}
