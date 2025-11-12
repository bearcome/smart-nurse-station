using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 过敏项
    /// </summary>
    [Table("allergy_item")]
    public class AllergyItem
    {
        [Key]
        [Column("allergy_item_id", TypeName = "varchar(36)")]
        public Guid ItemId { get; set; }


        [Column("dic_text", TypeName = "varchar(50)")]
        public string ItemText { get; set; }

    }
}
