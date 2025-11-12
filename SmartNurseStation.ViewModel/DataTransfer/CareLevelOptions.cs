using System.Collections.Concurrent;
using SmartNurseStation.Common.EnumModel;

namespace SmartNurseStation.ViewModel.DataTransfer
{
    /// <summary>
    /// 配置his接口返回数据 与本系统的对应关系
    /// </summary>
    public class CareLevelOptions
    {
        private readonly ConcurrentDictionary<string, CareLevelEnum> _careLevelDictionary = new ConcurrentDictionary<string, CareLevelEnum>();
        public string[] CareLevel1 { get; set; }

        public string[] CareLevel2 { get; set; }

        public string[] CareLevel3 { get; set; }

        public string[] CareLevel4 { get; set; }

        public void Build()
        {
            _careLevelDictionary.Clear();
            if (CareLevel1 != null)
                foreach (var cl in CareLevel1)
                {
                    _careLevelDictionary.TryAdd(cl, CareLevelEnum.Level1);
                }
            if (CareLevel2 != null)
                foreach (var cl in CareLevel2)
                {
                    _careLevelDictionary.TryAdd(cl, CareLevelEnum.Level2);
                }
            if (CareLevel3 != null)
                foreach (var cl in CareLevel3)
                {
                    _careLevelDictionary.TryAdd(cl, CareLevelEnum.Level3);
                }
            if (CareLevel4 != null)
                foreach (var cl in CareLevel4)
                {
                    _careLevelDictionary.TryAdd(cl, CareLevelEnum.Level4);
                }
        }

        public CareLevelEnum GetCareLevel(string levelStr)
        {
            if (!_careLevelDictionary.TryGetValue(levelStr, out CareLevelEnum val))
            {
                val = CareLevelEnum.Level4;
            }

            return val;
        }
    }
}
