using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Options;
using NLog;
using SmartNurseStation.DBModel;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.DataTransfer;

namespace SmartNurseStation.Grains.DataTransfer.Tools;

public class ApiHelper : IDisposable
{
    private readonly HttpClient _httpClient;
    private readonly ILogger _logger;
    private readonly JsonSerializerOptions _jsonSerializerOptions;
    private readonly IOptionsMonitor<CareLevelOptions> _careLevelOptions;
    private readonly IOptionsMonitor<GenderOptions> _genderOptions;
    private readonly IOptionsMonitor<PatientOptions> _patientOptions;
    private readonly IOptionsMonitor<PageListOptions> _pageListOptions;
    private readonly IOptionsMonitor<ResponseOptions> _responseOptions;
    private readonly IOptionsMonitor<PageQueryOptions> _pageQueryOptions;
    private readonly IOptionsMonitor<HisApiOptions> _hisApiOptions;
    private readonly IOptionsMonitor<InsuranceOptions> _insuranceOptions;

    public ApiHelper(HttpClient httpClient,
            JsonSerializerOptions jsonSerializerOptions,
            IOptionsMonitor<CareLevelOptions> careLevelOptions,
            IOptionsMonitor<GenderOptions> genderOptions,
            IOptionsMonitor<PatientOptions> patientOptions,
            IOptionsMonitor<PageListOptions> pageListOptions,
            IOptionsMonitor<ResponseOptions> responseOptions,
            IOptionsMonitor<PageQueryOptions> pageQueryOptions,
            IOptionsMonitor<InsuranceOptions> insuranceOptions,
            IOptionsMonitor<HisApiOptions> hisApiOptions)
    {
        _httpClient = httpClient;
        _jsonSerializerOptions = jsonSerializerOptions;
        _careLevelOptions = careLevelOptions;
        _genderOptions = genderOptions;
        _patientOptions = patientOptions;
        _pageListOptions = pageListOptions;
        _responseOptions = responseOptions;
        _pageQueryOptions = pageQueryOptions;
        _hisApiOptions = hisApiOptions;
        _insuranceOptions = insuranceOptions;
        _logger = LogManager.GetCurrentClassLogger();
    }


    private async Task<HttpResponseMessage> GetAsync(string url)
    {
        var res = await _httpClient.GetAsync(url);

        return res;
    }



    private async Task<HttpResponseMessage> Post<T>(string url, T obj)
    {
        return await _httpClient.PostAsJsonAsync<T>(url, obj, _jsonSerializerOptions);
    }

    /// <summary>
    /// 默认接口只针对某个科室
    /// </summary>
    /// <param name="pageQuery"></param>
    /// <returns></returns>
    public async Task<PageList<Patient>> QueryPatientPageList(PageQuery pageQuery)
    {
        string url = $"{_hisApiOptions.CurrentValue.ApiBaseUrl}/{_hisApiOptions.CurrentValue.PatientPageQueryApi}?{_pageQueryOptions.CurrentValue.FormatToHisQuery(pageQuery)}";
        var res = await GetAsync(url);

        if (!res.IsSuccessStatusCode)
        {
            return new PageList<Patient>();
        }
        //_logger.Info(await res.Content.ReadAsStringAsync());
        var jsonElement = await res.Content.ReadFromJsonAsync<JsonElement>(_jsonSerializerOptions);


        if (_responseOptions.CurrentValue.Enable)
        {
            return ReadResponseModel(jsonElement).Data!;
        }
        else
        {
            return ReadPatientPageList(jsonElement);
        }

    }
    private ResponseModel<PageList<Patient>> ReadResponseModel(JsonElement jsonElement)
    {
        var responseCodeElement = jsonElement.GetProperty(_responseOptions.CurrentValue.ResponseCode);
        if (responseCodeElement.ValueKind == JsonValueKind.Number &&
            responseCodeElement.GetInt32() != _responseOptions.CurrentValue.SuccessCode)
        {
            throw new Exception("状态码错误");
        }

        if (responseCodeElement.ValueKind == JsonValueKind.String &&
            responseCodeElement.GetString() != _responseOptions.CurrentValue.SuccessCode.ToString())
        {
            throw new Exception("状态码错误");
        }

        ResponseModel<PageList<Patient>> model = new ResponseModel<PageList<Patient>>();
        model.StateCode = ResponseStateCode.OK;
        model.Data = ReadPatientPageList(jsonElement.GetProperty(_responseOptions.CurrentValue.Data));

        return model;
    }
    private PageList<Patient> ReadPatientPageList(JsonElement jsonElement)
    {
        PageList<Patient> pageList = new PageList<Patient>();
        pageList.TotalCount = jsonElement.GetProperty(_pageListOptions.CurrentValue.TotalCount).GetInt64();
        pageList.PageSize = jsonElement.GetProperty(_pageListOptions.CurrentValue.PageSize).GetInt32();
        pageList.PageIndex = jsonElement.GetProperty(_pageListOptions.CurrentValue.PageIndex).GetInt32();

        var listElement = jsonElement.GetProperty(_pageListOptions.CurrentValue.Items);
        pageList.Items = ReadPatientList(listElement);

        return pageList;

    }
    private List<Patient> ReadPatientList(JsonElement listElement)
    {
        List<Patient> list = new List<Patient>();

        if (listElement.ValueKind == JsonValueKind.Array)
        {
            foreach (var element in listElement.EnumerateArray())
            {
                list.Add(ReadPatient(element));
            }
        }
        return list;

    }
    private Patient ReadPatient(JsonElement jsonElement)
    {

        Patient p = new Patient();

        jsonElement.GetProperty(_patientOptions.CurrentValue.Age).GetInt32();
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.Age, out JsonElement ageElement))
        {
            p.Age = ageElement.GetInt32();
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.Allergy, out JsonElement allergyElement))
        {
            p.Allergy = allergyElement.GetString();
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.Birthday, out JsonElement birthdayElement))
        {
            p.Birthday = birthdayElement.GetDateTime();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.CareLevel, out JsonElement careLevelElement))
        {
            var levelStr = careLevelElement.GetString()!;
            p.CareLevel = _careLevelOptions.CurrentValue.GetCareLevel(levelStr);
        }
        else
        {
            p.CareLevel = Common.EnumModel.CareLevelEnum.Level4;
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.MedicalInsurance, out JsonElement insuranceElement))
        {
            var insuranceStr = insuranceElement.GetString()!;
            p.MedicalInsurance = _insuranceOptions.CurrentValue.GetInsurance(insuranceStr);
        }
        else
        {
            p.MedicalInsurance = Common.EnumModel.MedicalInsuranceEnum.None;
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.DietTags, out JsonElement dietTagsElement))
        {
            p.DietTags = dietTagsElement.GetString();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.Encounter, out JsonElement encounterElement))
        {
            p.Encounter = encounterElement.GetString()!;
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.Gender, out JsonElement genderElement))
        {
            var genderStr = genderElement.GetString()!;
            p.Gender = _genderOptions.CurrentValue.GetGender(genderStr);
        }
        else
        {
            p.Gender = Common.EnumModel.GenderEnum.Male;
        }

        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.InHospitalDate, out JsonElement inhospitalDateElement))
        {
            p.InHospitalDate = inhospitalDateElement.GetDateTime();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.MainDoctor, out JsonElement mainDoctorElement))
        {
            p.MainDoctor = mainDoctorElement.GetString();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.MainNurse, out JsonElement mainNurseElement))
        {
            p.MainNurse = mainNurseElement.GetString();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.NursingTags, out JsonElement nursingTagsElement))
        {
            p.NursingTags = nursingTagsElement.GetString();
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.PatientName, out JsonElement patientNameElement))
        {
            p.PatientName = patientNameElement.GetString()!;
        }
        if (jsonElement.TryGetProperty(_patientOptions.CurrentValue.PatientNO, out JsonElement patientNOElement))
        {
            p.HisPatientNO = patientNOElement.GetString()!;
        }

        return p;

    }

    public void Dispose() => _httpClient.Dispose();

}