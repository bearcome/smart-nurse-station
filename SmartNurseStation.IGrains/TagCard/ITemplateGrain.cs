using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.DBModel.TagTemplate;

namespace SmartNurseStation.IGrains.TagCard
{
    public interface ITemplateGrain : IGrainWithGuidKey
    {
        Task<Template> GetTagTemplate();
        Task<List<TemplateArea>> GetTagTemplateAreas();
    }
}
