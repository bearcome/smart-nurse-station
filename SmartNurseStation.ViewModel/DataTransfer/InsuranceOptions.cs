using System.Collections.Concurrent;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.DataTransfer
{
    public class InsuranceOptions
    {
        private readonly ConcurrentDictionary<string, MedicalInsuranceEnum> _insuranceDictionary = new ConcurrentDictionary<string, MedicalInsuranceEnum>();
        public string[] None { get; set; }
        public string[] RuralCooperation { get; set; }
        public string[] Employee { get; set; }

        public void Build()
        {
            if (None != null)
                foreach (var insu in None)
                {
                    _insuranceDictionary.TryAdd(insu, MedicalInsuranceEnum.None);
                }
            if (RuralCooperation != null)
                foreach (var insu in RuralCooperation)
                {
                    _insuranceDictionary.TryAdd(insu, MedicalInsuranceEnum.RuralCooperation);
                }
            if (Employee != null)
                foreach (var insu in Employee)
                {
                    _insuranceDictionary.TryAdd(insu, MedicalInsuranceEnum.Employee);
                }
        }
        public MedicalInsuranceEnum GetInsurance(string insuranceStr)
        {
            if (!_insuranceDictionary.TryGetValue(insuranceStr, out MedicalInsuranceEnum val))
            {
                val = MedicalInsuranceEnum.None;
            }

            return val;
        }
    }
}
