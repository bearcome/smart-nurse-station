using System.Linq.Expressions;
using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.Common.Extensions;
using SmartNurseStation.Constant;
using SmartNurseStation.ViewModel.Tag;

namespace SmartNurseStation.Grains.Options
{
#pragma warning disable CS8620 // 由于引用类型的可为 null 性差异，实参不能用于形参。
    /// <summary>
    /// 配置管理 标牌上可用的数据
    /// </summary>
    public class TagDataOtpion
    {
        /// <summary>
        /// 所有可选项 及名称
        /// </summary>
        public readonly Dictionary<string, TagItem> TagItems = new Dictionary<string, TagItem>();
        /// <summary>
        /// 可选项及对应的取值方法
        /// </summary>
        public readonly Dictionary<string, Func<Patient, IGrainFactory, Task<string?>>> TagData = new Dictionary<string, Func<Patient, IGrainFactory, Task<string?>>>();

        public TagDataOtpion()
        {
            {
                Func<Patient, IGrainFactory, Task<string>> patientIdFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult($"patient:{patient.PatientId}");
                };
                string patientIdKey = $"{nameof(Patient)}.{nameof(Patient.PatientId)}";

                TagData.Add(patientIdKey, patientIdFunc);
                Expression<Func<Patient, Guid>> expression = p => p.PatientId;

                TagItems.Add(patientIdKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientIdKey.ToString() });
            }
            {
                Func<Patient, IGrainFactory, Task<string?>> hisIdFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.HisPatientNO);
                };
                string hisIdKey = $"{nameof(Patient)}.{nameof(Patient.HisPatientNO)}";

                TagData.Add(hisIdKey, hisIdFunc);
                Expression<Func<Patient, string?>> expression = p => p.HisPatientNO;

                TagItems.Add(hisIdKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = hisIdKey.ToString() });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientAgeFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.Age.ToString());
                };
                string patientAgeKey = $"{nameof(Patient)}.{nameof(Patient.Age)}";
                TagData.Add(patientAgeKey, patientAgeFunc);
                Expression<Func<Patient, int>> expression = (p) => p.Age;
                TagItems.Add(patientAgeKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientAgeKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientNameFunc = (patient, grainFactory) =>
                {

                    return Task.FromResult(patient.PatientName);
                };

                Expression<Func<Patient, string>> expression = (p) => p.PatientName;
                string patientNameKey = $"{nameof(Patient)}.{nameof(Patient.PatientName)}";
                TagData.Add(patientNameKey, patientNameFunc);
                TagItems.Add(patientNameKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientNameKey });
            }


            {
                Func<Patient, IGrainFactory, Task<string>> patientGenderFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.Gender.GetEnumDisplayName()); ;
                };
                Expression<Func<Patient, GenderEnum>> expression = (p) => p.Gender;
                string patientGenderKey = $"{nameof(Patient)}.{nameof(Patient.Gender)}";
                TagData.Add(patientGenderKey, patientGenderFunc);
                TagItems.Add(patientGenderKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientGenderKey });

            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientCareLevelFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.CareLevel.GetEnumDisplayName()); ;
                };
                Expression<Func<Patient, CareLevelEnum>> expression = (p) => p.CareLevel;
                string patientCareLevelKey = $"{nameof(Patient)}.{nameof(Patient.CareLevel)}";
                TagData.Add(patientCareLevelKey, patientCareLevelFunc);
                TagItems.Add(patientCareLevelKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientCareLevelKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientInHospitalDateFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.InHospitalDate.ToString(Constants.DateFormatDot)); ;
                };
                Expression<Func<Patient, DateTime>> expression = (p) => p.InHospitalDate;
                string patientInHospitalDateKey = $"{nameof(Patient)}.{nameof(Patient.InHospitalDate)}";
                TagData.Add(patientInHospitalDateKey, patientInHospitalDateFunc);
                TagItems.Add(patientInHospitalDateKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientInHospitalDateKey });
            }


            {
                Func<Patient, IGrainFactory, Task<string?>> patientAllergyFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.Allergy); ;
                };
                Expression<Func<Patient, string?>> expression = (p) => p.Allergy;
                string patientAllergyDateKey = $"{nameof(Patient)}.{nameof(Patient.Allergy)}";
                TagData.Add(patientAllergyDateKey, patientAllergyFunc);
                TagItems.Add(patientAllergyDateKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientAllergyDateKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string?>> patientMainDoctorFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.MainDoctor); ;
                };
                Expression<Func<Patient, string?>> expression = (p) => p.MainDoctor;
                string patientMainDoctorKey = $"{nameof(Patient)}.{nameof(Patient.MainDoctor)}";
                TagData.Add(patientMainDoctorKey, patientMainDoctorFunc);
                TagItems.Add(patientMainDoctorKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patientMainDoctorKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string?>> patientMainNurseFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.MainNurse); ;
                };
                Expression<Func<Patient, string?>> expression = (p) => p.MainNurse;
                string patienMainNurseKey = $"{nameof(Patient)}.{nameof(Patient.MainNurse)}";
                TagData.Add(patienMainNurseKey, patientMainNurseFunc);
                TagItems.Add(patienMainNurseKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patienMainNurseKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string?>> patientNursingTagsFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.NursingTags); ;
                };
                Expression<Func<Patient, string?>> expression = (p) => p.NursingTags;
                string patienNursingTagsKey = $"{nameof(Patient)}.{nameof(Patient.NursingTags)}";
                TagData.Add(patienNursingTagsKey, patientNursingTagsFunc);
                TagItems.Add(patienNursingTagsKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patienNursingTagsKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string?>> patientDietTagsFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(patient.DietTags); ;
                };
                Expression<Func<Patient, string?>> expression = (p) => p.DietTags;
                string patienDietTagsKey = $"{nameof(Patient)}.{nameof(Patient.DietTags)}";
                TagData.Add(patienDietTagsKey, patientDietTagsFunc);
                TagItems.Add(patienDietTagsKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patienDietTagsKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientDeptFunc = async (patient, grainFactory) =>
                {
                    var deptGrain = grainFactory.GetGrain<IDepartmentGrain>(patient.DepartmentId);
                    var dept = await deptGrain.GetState();
                    return dept.DeptmentName;
                };
                Expression<Func<Department, string>> expression = (d) => d.DeptmentName;
                string patienDeptKey = $"{nameof(Department)}.{nameof(Department.DeptmentName)}";
                TagData.Add(patienDeptKey, patientDeptFunc);
                TagItems.Add(patienDeptKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patienDeptKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> deptDirectorFunc = async (patient, grainFactory) =>
                {
                    var deptGrain = grainFactory.GetGrain<IDepartmentGrain>(patient.DepartmentId);
                    var dept = await deptGrain.GetState();
                    return dept.Director??"";
                };
                Expression<Func<Department, string?>> expression = (d) => d.Director;
                string deptDirectorKey = $"{nameof(Department)}.{nameof(Department.Director)}";
                TagData.Add(deptDirectorKey, deptDirectorFunc);
                TagItems.Add(deptDirectorKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = deptDirectorKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> deptHeadNurseFunc = async (patient, grainFactory) =>
                {
                    var deptGrain = grainFactory.GetGrain<IDepartmentGrain>(patient.DepartmentId);
                    var dept = await deptGrain.GetState();
                    return dept.HeadNurse ?? "";
                };
                Expression<Func<Department, string?>> expression = (d) => d.HeadNurse;
                string headNurseKey = $"{nameof(Department)}.{nameof(Department.HeadNurse)}";
                TagData.Add(headNurseKey, deptHeadNurseFunc);
                TagItems.Add(headNurseKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = headNurseKey });
            }

            {
                Func<Patient, IGrainFactory, Task<string>> patientBedFunc = async (patient, grainFactory) =>
                {
                    var bedGrain = grainFactory.GetGrain<IBedGrain>(patient.BedId);
                    var bed = await bedGrain.GetState();
                    return bed.BedNO;
                };
                Expression<Func<Bed, string>> expression = (d) => d.BedNO;
                string patienBedKey = $"{nameof(Bed)}.{nameof(Bed.BedNO)}";
                TagData.Add(patienBedKey, patientBedFunc);
                TagItems.Add(patienBedKey, new TagItem { DisplayName = expression.GetMemberDisplayName(), ItemKey = patienBedKey });
            }


            {
                Func<Patient, IGrainFactory, Task<string>> placeHolderFunc = (patient, grainFactory) =>
                {
                    return Task.FromResult(string.Empty);
                };
                string placeHolderKey = $"{nameof(Patient)}.{nameof(Patient.PlaceHolder)}";
                TagData.Add(placeHolderKey, placeHolderFunc);
                TagItems.Add(placeHolderKey, new TagItem { DisplayName = "住院日期", ItemKey = placeHolderKey });
            }

        }














    }
}
