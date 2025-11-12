using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.DBModel.TagTemplate;
using SmartNurseStation.IGrains.TagCard;

namespace SmartNurseStation.Grains.TagCard
{
    public class TagTemplateGrain : BaseGrain, ITemplateGrain
    {
        [NotNull]
        private Template? _tagTemplate;
        private List<TemplateArea> _tagTemplateAreaList = new List<TemplateArea>();

        public override async Task OnActivateAsync()
        {
            _tagTemplate = await DBContext.Template.FindAsync(this.GetPrimaryKey());
            if (_tagTemplate == null)
                throw new NotImplementedException($"TemplateGrain not found primaryKey:{this.GetPrimaryKey()}");

            var textAreaList = await DBContext.TextArea.Where(o => o.TemplateId == this.GetPrimaryKey()).ToListAsync();
            var enumableTextAreaList = await DBContext.EnumableTextArea.Where(o => o.TemplateId == this.GetPrimaryKey()).ToListAsync();
            var qrcodeAreaList = await DBContext.QrcodeArea.Where(o => o.TemplateId == this.GetPrimaryKey()).ToListAsync();
            var imageAreaList = await DBContext.ImageArea.Where(o => o.TemplateId == this.GetPrimaryKey()).ToListAsync();
            var lineAreaList = await DBContext.LineArea.Where(o => o.TemplateId == this.GetPrimaryKey()).ToListAsync();
            if (textAreaList != null && textAreaList.Any())
                _tagTemplateAreaList.AddRange(textAreaList);
            if (enumableTextAreaList != null && enumableTextAreaList.Any())
                _tagTemplateAreaList.AddRange(enumableTextAreaList);
            if (qrcodeAreaList != null && qrcodeAreaList.Any())
                _tagTemplateAreaList.AddRange(qrcodeAreaList);
            if (imageAreaList != null && imageAreaList.Any())
                _tagTemplateAreaList.AddRange(imageAreaList);
            if (lineAreaList != null && lineAreaList.Any())
                _tagTemplateAreaList.AddRange(lineAreaList);

            if (_tagTemplateAreaList == null)
                throw new NotImplementedException($"TagTemplateArea not found primaryKey:{this.GetPrimaryKey()}");

            await base.OnActivateAsync();
        }

        public Task<Template> GetTagTemplate()
        {
            return Task.FromResult(_tagTemplate);
        }
        public Task<List<TemplateArea>> GetTagTemplateAreas()
        {
            return Task.FromResult(_tagTemplateAreaList);
        }
    }
}
