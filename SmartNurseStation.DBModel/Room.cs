using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{
    /// <summary>
    /// 房间
    /// </summary>
    [Table("room")]
    public class Room
    {
        [Key]
        [Column("room_id", TypeName = "varchar(36)")]
        public Guid RoomId { get; set; }

        [Column("room_no", TypeName = "varchar(50)")]
        [Display(Name = "房间号")]
        public string RoomNO { get; set; }

        [Column("department_id", TypeName = "varchar(36)")]
        public Guid DepartmentId { get; set; }
    }
}
