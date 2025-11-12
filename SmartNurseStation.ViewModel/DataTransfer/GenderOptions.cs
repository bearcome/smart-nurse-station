using System.Collections.Concurrent;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.DataTransfer
{
    /// <summary>
    /// 配置his接口返回数据 与本系统的对应关系
    /// </summary>
    public class GenderOptions
    {

        private readonly ConcurrentDictionary<string, GenderEnum> _genderDictionary = new ConcurrentDictionary<string, GenderEnum>();
        public string[] Man { get; set; }
        public string[] Woman { get; set; }

        public void Build()
        {
            _genderDictionary.Clear();
            if (Man != null)
                foreach (var gender in Man)
                {
                    _genderDictionary.TryAdd(gender, GenderEnum.Male);
                }
            if (Woman != null)
                foreach (var gender in Woman)
                {
                    _genderDictionary.TryAdd(gender, GenderEnum.Famale);
                }
        }

        public GenderEnum GetGender(string genderStr)
        {
            if (!_genderDictionary.TryGetValue(genderStr, out GenderEnum result))
            {
                return GenderEnum.Male;
            }
            return result;
        }
    }
}
