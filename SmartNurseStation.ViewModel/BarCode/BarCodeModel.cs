namespace SmartNurseStation.ViewModel.BarCode;

#warning 考虑 Provider 设计模式
public class BarCodeModel
{
    //键值分隔符
    private const char SplitChar = ':';

    public const string PatientBarCodePrefix = "patient";
    public const string InfusionPumpBarCodePrefix = "infusion_pump";
    public string BarCodeValue { get; set; }

    public BarCodeModel(string barCodeValue)
    {
        BarCodeValue = barCodeValue;
    }

    public bool IsPatientBarCode()
    {
        return BarCodeValue.IndexOf(PatientBarCodePrefix) == 0;
    }

    public bool IsInfusionPumpBarCode()
    {
        return BarCodeValue.IndexOf(InfusionPumpBarCodePrefix) == 0;
    }

    public Guid ReadPatientId()
    {
        var index = BarCodeValue.IndexOf(SplitChar);
        string guidStr = BarCodeValue.Substring(index + 1);

        Guid.TryParse(guidStr, out Guid patientId);
        return patientId;
    }

    public string ReadInfusionScaleId()
    {
        var index = BarCodeValue.IndexOf(SplitChar);
        return BarCodeValue.Substring(index + 1);
    }

    public Guid ReadInfusionPumpId()
    {
        var index = BarCodeValue.IndexOf(SplitChar);
        string guidStr = BarCodeValue.Substring(index + 1);

        Guid.TryParse(guidStr, out Guid infusionPumpId);
        return infusionPumpId;
    }

    public static BarCodeModel BuildPatientBarCode(Guid patientId)
    {
        return new BarCodeModel($"{PatientBarCodePrefix}{SplitChar}{patientId}");
    }



}


