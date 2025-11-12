using OrleansExtension;
using SmartNurseStation.Constant;
using SmartNurseStation.IGrains.Group;
using SmartNurseStation.ViewModel.InfusionPump.Model;
using SmartNurseStation.ViewModel.PatientCard;

namespace SmartNurseStation.Grains;
public class PatientGrain : BaseStateGrainNotNull<Patient>, IPatientGrain
{

    public async Task<Bed> GetBed()
    {
        var bedGrain = GrainFactory.GetGrain<IBedGrain>(State.BedId);
        return await bedGrain.GetState();
    }



    public async Task<bool> IsUsingPump()
    {
        var patientPumpRelStateLessGrain = GrainFactory.GetGrain<IPatientPumpRelStateLessGrain>(0);
        var rel = await patientPumpRelStateLessGrain.GetByPatientId(this.GetPrimaryKey());
        return rel != null;
    }


    public async Task UnBindPump()
    {
        var patientPumpRelStateLessGrain = GrainFactory.GetGrain<IPatientPumpRelStateLessGrain>(0);
        var rel = await patientPumpRelStateLessGrain.GetByPatientId(this.GetPrimaryKey());
        if (rel == null)
            return;

        var patientPumpRelGrain = GrainFactory.GetGrain<IPatientInfusionPumpRelGrain>(rel.InfusionPumpId);
        await patientPumpRelGrain.DeleteDeactivate();

    }

    public async Task<PatientCardInfo> GetPatientInflusionCard()
    {
        var bedGrain = GrainFactory.GetGrain<IBedGrain>(State.BedId);
        var bed = await bedGrain.GetState();

        var callState = await GrainFactory.GetGrain<ICallGrain>(bed.CallNO).GetState();

        
        return new PatientCardInfo
        {
            PatientCard = await GetPatientCard(),
            
            CallState = callState
        };
    }

    public async Task<InfusionPumpCardInfo> GetPatientInflusionPumpCard()
    {

        var cardInfo = new InfusionPumpCardInfo();
        cardInfo.PatientCard = await GetPatientCard();
        cardInfo.InfusionPumpStatus = await GetInfusionPumpStatus();

        return cardInfo;
    }

    public async Task<InfusionPumpStatus> GetInfusionPumpStatus()
    {
        var patientPumpStateLessGrain = GrainFactory.GetGrain<IPatientPumpRelStateLessGrain>(0);
        var rel = await patientPumpStateLessGrain.GetByPatientId(State.PatientId);

        byte? pumpNetId = rel?.PumpNetId;
        if (rel == null)
        {
            var bedPumpStateLessGrain = GrainFactory.GetGrain<IBedInfusionPumpDefStateLessGrain>(0);
            var bedPumpRel = await bedPumpStateLessGrain.GetBedPumpByBedId(State.BedId);

            PatientInfusionPumpRel? pumpPatientRel = null;
            if (bedPumpRel != null)
            {
                pumpPatientRel = await patientPumpStateLessGrain.GetByPumpId(bedPumpRel.InfusionPumpId);
            }

            if (bedPumpRel == null || pumpPatientRel != null)
            {
                return new InfusionPumpStatus() { PatientId = State.PatientId };
            }
            pumpNetId = bedPumpRel.PumpNetId;
        }



        var pumpGrain = GrainFactory.GetGrain<IInfusionPumpGrain>(pumpNetId!.Value, State.DepartmentId);
        var infusionPumpStatus = await pumpGrain.GetStatus();
        infusionPumpStatus.PatientId = State.PatientId;

        return infusionPumpStatus;
    }

    public Task<string> GetPatientCardTopic()
    {
        return Task.FromResult(string.Format(Constants.PatientCardSubFormat, State.DepartmentId, State.PatientId));
    }
    public async Task<PatientCard> GetPatientCard()
    {
        var bedGrain = GrainFactory.GetGrain<IBedGrain>(State.BedId);
        var bed = await bedGrain.GetState();

        var lastMedicalAdviceGrain = GrainFactory.GetGrain<ILastMedicalAdviceGrain>(State.PatientId);
        var lastMedicalAdvice = await lastMedicalAdviceGrain.GetLastState();

        var patientTemperatureGrain = GrainFactory.GetGrain<IPatientTemperatureGrain>(State.PatientId);

        return new PatientCard
        {
            BedNO = bed.BedNO,
            CallNO = bed.CallNO,
            DepartmentId = State.DepartmentId,
            Gender = State.Gender,
            CareLevel = State.CareLevel,
            PatientAge = State.Age,
            MedicalInsurance = State.MedicalInsurance,
            PatientId = State.PatientId,
            PatientName = State.PatientName,
            Encounter = State.Encounter,
            MedicalAdvice = lastMedicalAdvice?.AdviceContent,
            InHospitalDate = State.InHospitalDate,
            Temperature = await patientTemperatureGrain.GetLastTemperature()
        };
    }
    public async Task<List<Guid>?> GetRelatedGroupList()
    {
        var groupBedGrain = GrainFactory.GetGrain<IGroupBedGrain>(0);
        return await groupBedGrain.GetRelatedGroupList(this.State.BedId);
    }



    /// <summary>
    /// 出院  更改患者状态
    /// </summary>
    /// <returns></returns>
    public async Task Leave()
    {

        State.PatientState = Common.EnumModel.PatientStateEnum.Leave;
        var batchGrain = GrainFactory.GetGrain<IBatchGrain<Patient>>(0);
        await batchGrain.ExecuteUpdateState(State);
        DeactivateOnIdle();

    }
    
}