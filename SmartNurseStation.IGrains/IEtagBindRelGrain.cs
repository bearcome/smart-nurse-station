using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.TagValue;

namespace SmartNurseStation.IGrains;
/// <summary>
/// primaryKey 是bedId / roomId
/// 有三个是实现类  分别是床头卡Grain、床尾卡Grain、门口卡Grain
/// </summary>
public interface IEtagBindRelGrain : IBaseGrain<EtagBindRel>, IGrainWithGuidKey
{
    Task<Dictionary<string, AreaValue>> GetTagValue(Patient patient);

}