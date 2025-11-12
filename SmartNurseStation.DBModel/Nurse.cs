using SmartNurseStation.Common.Attributes;

namespace SmartNurseStation.DBModel
{

    [Table("nurse")]
    public class Nurse
    {
        [Key]
        [Column("nurse_id", TypeName = "varchar(36)")]
        public Guid NurseId { get; set; }

        [Column("department_id", TypeName = "varchar(36)")]
        public Guid DepartmentId { get; set; }

        [DefSort(Asc =true)]
        [Display(Name ="姓名")]
        [Column("nurse_name", TypeName = "varchar(50)")]
        public string NurseName { get; set; }

    }
}
