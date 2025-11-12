using MQTTnet.Server.Internal;

namespace SmartNurseStation.ViewModel.Mqtt;

public class MqttTopicOptions
{

    #region 输液泵
    /// <summary>
    /// 前端订阅topic
    /// 输液/deptId/patientId
    /// </summary>
    public string InfusionPumpWebSubFilter => Constants.InfusionPumpWebSubFilter;
    public string InfusionPumpWebSubFormat => Constants.InfusionPumpWebSubFormat;
    public string GetInfusionPumpWebSubTopic(Guid deptId, Guid? groupId, Guid patientId)
    {
        return string.Format(InfusionPumpWebSubFormat, deptId, groupId == null ? "+" : groupId.ToString(), patientId);
    }
    public string GetInfusionPumpWebSubFilter(Guid deptId,Guid? groupId)
    {
        return string.Format(InfusionPumpWebSubFormat, deptId, groupId==null?  "+": groupId.ToString(), "+");
    }


    #endregion

    #region 床头牌主题
    public string LabelSubTopic => Constants.LabelSubTopic;
    public string LabelPubTopic => Constants.LabelPubTopic;
    #endregion


    #region PDA扫码+体温

    /// <summary>
    /// PDA 扫码发布的topic  服务端Client接受并处理  scan/{pageid:guid}
    /// </summary>
    public string PDAScanPubFilter => Constants.PDAScanPubFilter;
    public string PDAScanPubFormat => Constants.PDAScanPubFormat;
    public Guid GetPDAPubTopic(string topic)
    {
        return Guid.Parse(topic.Split('/').Last());
    }


    /// <summary>
    /// 服务端接受PDA内容 处理后发布 topic    scale/bind/pagient/{pageid:guid}
    /// </summary>
    public string InfusionBind_Patient_WebPubFilter => Constants.InfusionBind_Patient_WebPubFilter;

    public string InfusionBind_Patient_WebPubFormat => Constants.InfusionBind_Patient_WebPubFormat;
    public string GetInfusionBind_Patient_WebPubTopic(Guid pageid)
    {
        return string.Format(InfusionBind_Patient_WebPubFormat, pageid);
    }




    public string PumpBind_Pump_WebPubFilter => Constants.PumpBind_Pump_WebPubFilter;
    public string PumpBind_Pump_WebPubFormat => Constants.PumpBind_Pump_WebPubFormat;
    public string GetPumpBind_Pump_WebPubTopic(Guid pageid)
    {
        return string.Format(PumpBind_Pump_WebPubFormat, pageid);
    }


    #endregion


    #region Call
    /// <summary>
    /// 分机呼叫 topic   call/{deptId}
    /// </summary>
    public string PhonePubFilter => Constants.PhonePubFilter;
    public string PhonePubFormat => Constants.PhonePubFormat;

    public string GetPhonePubFilter(Guid deptId)
    {
        return string.Format(PhonePubFormat, deptId);
    }
    #endregion

    public string GetPatientPubFilter(Guid deptId)
    {
        return string.Format(Constants.PatientCardSubFormat, deptId, "+");
    }
}