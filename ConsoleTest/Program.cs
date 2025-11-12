using System.Diagnostics;
using System.Net.Http.Json;
using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;
using SmartNurseStation.Common.EnumModel;
using SmartNurseStation.Common.Extensions;
using SmartNurseStation.ViewModel.Common;
using SmartNurseStation.ViewModel.PatientCard;

namespace ConsoleTest
{
    class Program
    {
#pragma warning disable IDE0060 // 删除未使用的参数
        static void Main(string[] args)
#pragma warning restore IDE0060 // 删除未使用的参数
        {

            var uri = new Uri("http://192.168.2.215:5000");
            GenderEnum gender = GenderEnum.Male;
            Stopwatch stopwatch = new Stopwatch();
            stopwatch.Start();
            for (int i = 0; i < 10000; i++)
            {
                var aa = gender.GetEnumDisplayName<GenderEnum>();
            }
            for (int i = 0; i < 10000; i++)
            {
                var aa = GenderEnum.Famale.GetEnumDisplayName<GenderEnum>();
            }
            stopwatch.Stop();
            Console.WriteLine(stopwatch.ElapsedMilliseconds);




            Task.Run(async () =>
            {
                var httpClient = new HttpClient { BaseAddress = new Uri("http://localhost:5005") };
                var res = await httpClient.GetFromJsonAsync<ResponseModel<List<PatientCardInfo>>>("patient/card/info", new JsonSerializerOptions
                {
                    IgnoreReadOnlyFields = true,
                    IgnoreReadOnlyProperties = true,
                    MaxDepth = 10,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString,
                    PropertyNameCaseInsensitive = false,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Disallow,
                    WriteIndented = false,
                    Encoder = JavaScriptEncoder.Default,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });
                //infusion / topic
                var res2 = await httpClient.GetFromJsonAsync<ResponseModel<List<PatientCardInfo>>>("infusion/topic", new JsonSerializerOptions
                {
                    IgnoreReadOnlyFields = true,
                    IgnoreReadOnlyProperties = true,
                    MaxDepth = 10,
                    NumberHandling = JsonNumberHandling.AllowReadingFromString,
                    PropertyNameCaseInsensitive = false,
                    PropertyNamingPolicy = JsonNamingPolicy.CamelCase,
                    AllowTrailingCommas = true,
                    ReadCommentHandling = JsonCommentHandling.Disallow,
                    WriteIndented = false,
                    Encoder = JavaScriptEncoder.Default,
                    DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull
                });
            });
            Console.ReadKey();
            Console.WriteLine("Hello World!");
        }
    }
}
