using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel
{
    public class PatientInfo
    {
        public Guid PatientId { get; set; }
        [Display(Name = "姓名")]
        public string PatientName { get; set; }
        [Display(Name = "性别")]
        public GenderEnum Gender { get; set; }
        [Display(Name = "出生日期")]
        public DateTime? Birthday { get; set; }
        [Display(Name = "住院日期")]
        public DateTime InHospitalDate { get; set; }
        [Display(Name = "年龄")]
        public int Age { get; set; }
        [Display(Name = "床位号")]
        [DefSort(Asc =true)]
        public string BedNO { get; set; }
        [Display(Name = "科室")]
        public string DepartmentName { get; set; }
        [Display(Name = "状态")]
        public PatientStateEnum PatientState { get; set; }
 
        [Display(Name = "输液泵Id")]
        public Guid? InfusionPumpId { get; set; }
        public byte PumpNetId { get; set; }
    }
}
