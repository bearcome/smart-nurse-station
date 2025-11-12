using System.ComponentModel.DataAnnotations;

namespace SmartNurseStation.Common.EnumModel
{
    public enum MedicalInsuranceEnum : byte
    {
        [Display(Name = "自费")]
        None = 1,

        [Display(Name = "农合")]
        RuralCooperation = 2,

        [Display(Name = "医保")]
        Employee = 3,


    }
}
