using SmartNurseStation.DBModel.TagTemplate;
using SmartNurseStation.IGrains.TagCard;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.Grains.TagCard
{
    public class TemplateStateLessGrain : BaseStateLessGrain<Template>, ITemplateStateLessGrain
    {
        public async Task<List<SelectItem<Guid>>> GetSelectItems()
        {
            return await DBContext.Template.Select(o => new SelectItem<Guid> { Name = o.TemplateName, Value = o.TemplateId }).ToListAsync();
        }



    }
}
