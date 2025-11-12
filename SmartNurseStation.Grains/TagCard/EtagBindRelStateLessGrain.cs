using SmartNurseStation.DBModel.TagModel;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.ETagBind;

namespace SmartNurseStation.Grains.TagCard;
public class EtagBindRelStateLessGrain : BaseStateLessGrain<EtagBindRel>, IEtagBindRelStateLessGrain
{
    public async Task<PageList<EtagBindView>> GetPageListAuth(PageQuery pageQuery)
    {
        var deptId = this.UserStatus!.DeptId;

        var query = from rel in DBContext.EtagBindRel
                    join etag in DBContext.Etag on rel.ETagId equals etag.ETagId
                    where etag.DepartmentId == deptId
                    select new EtagBindView
                    {
                        BindTargetId = rel.BindTargetId,
                        EStationId = rel.EStationId,
                        EtagBindRelId = rel.EtagBindRelId,
                        ETagId = rel.ETagId,
                        ETagModle = etag.ETagModle,
                        ETagName = etag.ETagName,
                        EtagType = rel.EtagTypeEnum,
                        TemplateId = rel.TemplateId
                    };

        return await query.ToPageListAsync(pageQuery);

    }
}