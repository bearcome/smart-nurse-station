using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace SmartNurseStation.DBModel
{

    [Table("notice")]
    public class Notice
    {
        [Key]
        [Column("totice_id", TypeName = "varchar(36)")]
        public Guid NoticeId { get; set; }

        [Column("notice_title", TypeName = "varchar(50)")]
        [Required]
        public string NoticeTitle { get; set; }

        [Column("publisher", TypeName = "varchar(50)")]
        [Required]
        public string NoticePublisher { get; set; }

        [Column("pub_time")]
        public DateTime PubTime { get; set; }

        [Column("notice_content", TypeName = "text")]
        [Required]
        public string Content { get; set; }
    }
}
