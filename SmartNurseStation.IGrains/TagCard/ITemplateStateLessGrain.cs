using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.DBModel.TagTemplate;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.IGrains.TagCard
{
    public interface ITemplateStateLessGrain : IStateLessGrain<Template>
    {
        Task<List<SelectItem<Guid>>> GetSelectItems();

    }
}
