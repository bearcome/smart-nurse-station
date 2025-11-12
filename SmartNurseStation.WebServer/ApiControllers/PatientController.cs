using SmartNurseStation.Common.Attributes;
using SmartNurseStation.Grains.TagCard;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using SmartNurseStation.ViewModel.Patient;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.WebServer.ApiControllers;

[ApiController]
[Route("api/[controller]")]
public class PatientController : ControllerBase
{
    private readonly ILogger _logger;
    private readonly IClusterClient _clusterClient;
    private readonly PatientService _patientService;

    public PatientController( IClusterClient clusterClient,  PatientService patientService)
    {
        _logger = LogManager.GetCurrentClassLogger();
        _clusterClient = clusterClient;
        _patientService = patientService;
    }




    [HttpGet("card/info")]
    public async Task<ResponseModel<List<PatientCardInfo>>> GetPatientInfusionList()
    {
        var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var patientList = await patientStateLessGrain.GetPatientListAuth();
        List<PatientCardInfo> retList = new List<PatientCardInfo>();
        if (patientList != null && patientList.Any())
        {
            foreach (var p in patientList)
            {
                var patientGrain = _clusterClient.GetGrain<IPatientGrain>(p.PatientId);
                var patientInflusionInfo = await patientGrain.GetPatientInflusionCard();
                retList.Add(patientInflusionInfo);
            }

        }

        return new ResponseModel<List<PatientCardInfo>>(retList);
    }

    [HttpGet("pump/card")]
    public async Task<ResponseModel<List<InfusionPumpCardInfo>>> GetPatientInfusionPumpCardList()
    {

        var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var patientList = await patientStateLessGrain.GetPatientListAuth();
        List<InfusionPumpCardInfo> retList = new List<InfusionPumpCardInfo>();
        if (patientList == null)
            return new ResponseModel<List<InfusionPumpCardInfo>>();

        foreach (var p in patientList)
        {
            var patientGrain = _clusterClient.GetGrain<IPatientGrain>(p.PatientId);
            var patientInflusionPumpInfo = await patientGrain.GetPatientInflusionPumpCard();
            retList.Add(patientInflusionPumpInfo);
        }

        return new ResponseModel<List<InfusionPumpCardInfo>>(retList);
    }

    [HttpGet("{patientId}")]
    public async Task<ResponseModel<PatientEdit>> GetPatient(Guid patientId)
    {
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patient = await patientGrain.GetState();
        return new ResponseModel<PatientEdit>(new PatientEdit
        {
            Age = patient.Age,
            Allergy = patient.Allergy,
            BedId = patient.BedId,
            Birthday = patient.Birthday,
            CareLevel = patient.CareLevel,
            DepartmentId = patient.DepartmentId,
            DietTags = patient.DietTags,
            Gender = patient.Gender,
            InHospitalDate = patient.InHospitalDate,
            MainDoctor = patient.MainDoctor,
            MainNurse = patient.MainNurse,
            MedicalInsurance = patient.MedicalInsurance,
            Encounter = patient.Encounter,
            NursingTags = patient.NursingTags,
            PatientId = patient.PatientId,
            PatientName = patient.PatientName,
            HisPatientNO = patient.HisPatientNO,
            PatientState = patient.PatientState
        });
    }


    /// <summary>
    /// pda扫码
    /// </summary>
    /// <param name="patientId"></param>
    /// <returns></returns>
    [HttpGet("card/{patientId}")]
    public async Task<ResponseModel<PatientCard?>> GetPatientCard([GuidNotEmpty]Guid patientId)
    {

        var patientStatelessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var patient = await patientStatelessGrain.FindAsync(patientId);
        if(patient==null)
            return ResponseModel<PatientCard?>.ArgsInvalid;

        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patientCard = await patientGrain.GetPatientCard();

        if (patientCard != null)
            return new ResponseModel<PatientCard?>(patientCard);

        return ResponseModel<PatientCard?>.ArgsInvalid;

    }

    [HttpGet("{patientId}/select")]
    public async Task<ResponseModel<PatientBindInfo>> GetPatientSelectInfo(Guid patientId)
    {
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        var patient = await patientGrain.GetState();
        var bedGrain = _clusterClient.GetGrain<IBedGrain>(patient.BedId);
        var bed = await bedGrain.GetState();
        return new ResponseModel<PatientBindInfo>(new PatientBindInfo
        {
            PatientId = patient.PatientId,
            PatientName = patient.PatientName,
            BedNO = bed.BedNO
        });
    }


    [HttpPost("{patientId}")]
    public async Task<ResponseModel> SavePatient(Guid patientId, [FromBody] PatientEdit patientEdit)
    {
        if (patientId != patientEdit.PatientId)
            return ResponseModel.ArgsInvalid;

        var patient = new Patient
        {
            
            Age = patientEdit.Age,
            Allergy = patientEdit.Allergy,
            BedId = patientEdit.BedId,
            Birthday = patientEdit.Birthday,
            CareLevel = patientEdit.CareLevel,
            DepartmentId = this.GetUserStatus()!.DeptId,
            DietTags = patientEdit.DietTags,
            Gender = patientEdit.Gender,
            InHospitalDate = patientEdit.InHospitalDate,
            MainDoctor = patientEdit.MainDoctor,
            MainNurse = patientEdit.MainNurse,
            MedicalInsurance = patientEdit.MedicalInsurance,
            Encounter = patientEdit.Encounter,
            NursingTags = patientEdit.NursingTags,
            PatientId = patientEdit.PatientId,
            PatientName = patientEdit.PatientName,
            HisPatientNO = patientEdit.HisPatientNO,
            PatientState =  Common.EnumModel.PatientStateEnum.InHospital
        };

        var batchGrain = _clusterClient.GetGrain<IBatchGrain<Patient>>(0);
        await batchGrain.ExecuteAddState(patient);

        await _patientService.PublishPatientCard(patientId);

        await RefreshTagCard(patientId, true);
        return ResponseModel.Ok;
    }


    [HttpPut("{patientId}")]
    public async Task<ResponseModel> UpdatePatient(Guid patientId, [FromBody] PatientEdit patientEdit)
    {
        if (patientId != patientEdit.PatientId)
            return ResponseModel.ArgsInvalid;

        var patient = new Patient
        {
            Age = patientEdit.Age,
            Allergy = patientEdit.Allergy,
            BedId = patientEdit.BedId,
            Birthday = patientEdit.Birthday,
            CareLevel = patientEdit.CareLevel,
            DepartmentId = patientEdit.DepartmentId,
            DietTags = patientEdit.DietTags,
            Gender = patientEdit.Gender,
            InHospitalDate = patientEdit.InHospitalDate,
            MainDoctor = patientEdit.MainDoctor,
            MainNurse = patientEdit.MainNurse,
            MedicalInsurance = patientEdit.MedicalInsurance,
            Encounter = patientEdit.Encounter,
            NursingTags = patientEdit.NursingTags,
            PatientId = patientEdit.PatientId,
            PatientName = patientEdit.PatientName,
            HisPatientNO = patientEdit.HisPatientNO,
            PatientState = patientEdit.PatientState
        };

        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        await patientGrain.UpdateState(patient);
        await _patientService.PublishPatientCard(patientId);

        await RefreshTagCard(patientId,true);
        return ResponseModel.Ok;
    }


    [HttpGet("pagelist")]
    public async Task<ResponseModel<PageList<PatientInfo>>> GetPatientPageList([FromQuery] PageQuery<PatientQuery> pageQuery)
    {
        var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var data = await patientStateLessGrain.GetPantientInfoListAuth(pageQuery);
        return new ResponseModel<PageList<PatientInfo>>(data);
    }


    [HttpGet("list")]
    public async Task<ResponseModel<List<SelectItem<Guid>>>> GetPatientList()
    {
        var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var list = await patientStateLessGrain.GetPatientListAuth();
        return new ResponseModel<List<SelectItem<Guid>>>(list?.Select(o => new SelectItem<Guid> { Name = o.PatientName, Value = o.PatientId }).ToList());
    }

    /// <summary>
    /// 刷新标牌
    /// </summary>
    /// <param name="patientId"></param>
    /// <param name="publish"></param>
    /// <returns></returns>
    [HttpGet("refresh/label/card")]
    public async Task<ResponseModel> RefreshTagCard([FromQuery] Guid patientId, bool publish = false)
    {
        await _patientService.RefreshRoomCard(patientId);

        await _patientService.RefreshBedCardEtag(patientId, typeof(BedSideEtagBindRelGrain).FullName!);
        await _patientService.RefreshBedCardEtag(patientId, typeof(BedTailEtagBindRelGrain).FullName!);
        return ResponseModel.Ok;
    }


    [HttpPut("{patientId}/leave")]
    public async Task<ResponseModel> Leave(Guid patientId)
    {
        var patientGrain = _clusterClient.GetGrain<IPatientGrain>(patientId);
        await patientGrain.Leave();
        return ResponseModel.Ok;
    }

    [HttpGet("current/count")]
    public async Task<ResponseModel<int>> GetPatientCount()
    {
        var patientStateLessGrain = _clusterClient.GetGrain<IPatientStateLessGrain>(0);
        var count = await patientStateLessGrain.GetPatientCountAuth();
        return new ResponseModel<int>(count);
    }
}
