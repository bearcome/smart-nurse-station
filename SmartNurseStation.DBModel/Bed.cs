using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 床位
    /// </summary>
    [Table("bed")]
    public class Bed
    {
        [Key]
        [Column("bed_id", TypeName = "varchar(36)")]
        public Guid BedId { get; set; }

        /// <summary>
        ///  床位 同时也是 呼叫编号
        /// </summary>
        [Column("bed_no", TypeName = "varchar(50)")]
        [Display(Name = "床位")]
        public string BedNO { get; set; }

        [Column("call_no")]
        [Display(Name = "呼叫编号")]
        public int CallNO { get; set; }

        [Column("room_id", TypeName = "varchar(50)")]
        [Display(Name = "房间号")]
        public Guid RoomId { get; set; }

    }
}
