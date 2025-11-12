using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.Grains.Options;
using SmartNurseStation.IGrains.TagCard;
using SmartNurseStation.ViewModel.Tag;
using SmartNurseStation.ViewModel.TagValue;

namespace SmartNurseStation.Grains.TagCard;
public class RoomEtagBindRelGrain : BaseStateGrainNotNull<EtagBindRel>, IEtagBindRelGrain
{

    private TagDataOtpion _tagDataOption;

    public RoomEtagBindRelGrain(TagDataOtpion tagDataOption)
    {
        _tagDataOption = tagDataOption;
    }
    protected override async Task Init()
    {
        State = await EFHelper.GetAsync<EtagBindRel>(x => x.BindTargetId == this.GetPrimaryKey() && x.EtagTypeEnum == Common.EnumModel.EtagTypeEnum.Room);
    }

#warning IEtagBindRelGrain  有三个相同实现
    public async Task<Dictionary<string, AreaValue>> GetTagValue(Patient patient)
    {
        var templateGrain = GrainFactory.GetGrain<ITemplateGrain>(State.TemplateId);
        var template = await templateGrain.GetTagTemplate();
        var templateAreas = await templateGrain.GetTagTemplateAreas();
        Dictionary<string, AreaValue> tagValues = new Dictionary<string, AreaValue>();
        foreach (var item in templateAreas)
        {
            if (_tagDataOption.TagData.TryGetValue(item.ItemKey, out Func<Patient, IGrainFactory, Task<string?>>? func) && _tagDataOption.TagItems.TryGetValue(item.ItemKey, out TagItem? tagItem))
            {
                tagValues.TryAdd(item.ItemKey, new AreaValue { Label = tagItem.DisplayName, Value = await func(patient, GrainFactory) });
            }
            else
            {
                tagValues.TryAdd(item.ItemKey, new AreaValue { Label = null, Value = null });
            }
        }

        return tagValues;
    }
}