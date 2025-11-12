using SmartNurseStation.Common.Extensions;
using SmartNurseStation.IGrains.Group;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.Patient;

namespace SmartNurseStation.Grains
{
    [StatelessWorker]
    public class PatientStateLessGrain : BaseStateLessGrain<Patient>, IPatientStateLessGrain
    {

        public async Task<List<Patient>?> GetPatientListAuth()
        {
            var query = from p in DBContext.Patient
                        join b in DBContext.Bed on p.BedId equals b.BedId
                        where p.DepartmentId == this.UserStatus!.DeptId && p.PatientState == Common.EnumModel.PatientStateEnum.InHospital
                        orderby b.BedNO
                        select p;
            if (this.UserStatus!.GroupId.HasValue)
            {
                var groupBedGrain = GrainFactory.GetGrain<IGroupBedGrain>(0);
                var bedList = await groupBedGrain.GetBedListRelated(UserStatus!.GroupId.Value);
                if (bedList == null || !bedList.Any())
                    return null;

                query = query.Where(x => bedList.Contains(x.BedId));
            }

            return await query.ToListAsync();
        }
        public async Task<List<Patient>?> GetPatientUsingPumpAuth()
        {
            var query = from p in DBContext.Patient
                        join b in DBContext.Bed on p.BedId equals b.BedId
                        join pp in DBContext.PatientInfusionPumpRel on p.PatientId equals pp.PatientId
                        where p.DepartmentId == UserStatus!.DeptId && p.PatientState == Common.EnumModel.PatientStateEnum.InHospital
                        orderby b.BedNO
                        select p;
            if (this.UserStatus!.GroupId.HasValue)
            {
                var groupBedGrain = GrainFactory.GetGrain<IGroupBedGrain>(0);
                var bedList = await groupBedGrain.GetBedListRelated(UserStatus!.GroupId.Value);
                if (bedList == null || !bedList.Any())
                    return null;

                query = query.Where(x => bedList.Contains(x.BedId));
            }

            return await query.ToListAsync();
        }

        public async Task<PageList<PatientInfo>> GetPantientInfoListAuth(PageQuery<PatientQuery> pageQuery)
        {
            var query = from p in DBContext.Patient
                        join bed in DBContext.Bed on p.BedId equals bed.BedId
                        join dept in DBContext.Department on p.DepartmentId equals dept.DepartmentId
                        join pp in DBContext.PatientInfusionPumpRel on p.PatientId equals pp.PatientId
                        into cc
                        from c in cc.DefaultIfEmpty()
                        where p.DepartmentId == this.UserStatus!.DeptId
                        && p.PatientState == Common.EnumModel.PatientStateEnum.InHospital
                        select new PatientInfo
                        {
                            PatientId = p.PatientId,
                            Age = p.Age,
                            BedNO = bed.BedNO,
                            Birthday = p.Birthday,
                            Gender = p.Gender,
                            DepartmentName = dept.DeptmentName,
                            InHospitalDate = p.InHospitalDate,
                            PatientName = p.PatientName,
                            PatientState = p.PatientState,
                            InfusionPumpId = c==null? default(Guid?):c.InfusionPumpId,
                            PumpNetId = c == null ? default : c.PumpNetId,
                        };

            if (!string.IsNullOrEmpty(pageQuery.SearchModel.PatientName))
            {
                query = query.Where(o => o.PatientName.Contains(pageQuery.SearchModel.PatientName));
            }
            if (!string.IsNullOrEmpty(pageQuery.SearchModel.BedNO))
            {
                query = query.Where(o => o.BedNO.Contains(pageQuery.SearchModel.BedNO));
            }
            return new PageList<PatientInfo>
            {
                Items = await query.OrderByStrProp(pageQuery.SortProp).Skip((pageQuery.PageIndex - 1) * pageQuery.PageSize).Take(pageQuery.PageSize).ToListAsync(),
                PageIndex = pageQuery.PageIndex,
                PageSize = pageQuery.PageSize,
                TotalCount = await query.CountAsync()
            };
        }


        /// <summary>
        /// 当前住院人数
        /// </summary>
        /// <returns></returns>
        public async Task<int> GetPatientCountAuth()
        {
            return await DBContext.Patient.CountAsync(o => o.DepartmentId == this.UserStatus!.DeptId && o.PatientState == Common.EnumModel.PatientStateEnum.InHospital);
        }

        public async Task<Patient?> GetPatientByBedId(Guid bedId)
        {
            return await DBContext.Patient.FirstOrDefaultAsync(o => o.BedId == bedId);
        }
    }
}
