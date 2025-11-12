using System.Text.Encodings.Web;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartNurseStation.Common
{
    public class JsonHelper
    {
        private readonly JsonSerializerOptions _jsonSerializerOptions;
        public JsonHelper()
        {
            _jsonSerializerOptions = new JsonSerializerOptions();
            JsonOptionAction(_jsonSerializerOptions);
        }
        public T? Deserialize<T>(string str) where T : class
        {
            return JsonSerializer.Deserialize<T>(str, _jsonSerializerOptions);
        }

        public string Serialize<T>(T obj) where T : class
        {
            return JsonSerializer.Serialize<T>(obj, _jsonSerializerOptions);
        }

        public static Action<JsonSerializerOptions> JsonOptionAction = (opt) =>
        {
            opt.IgnoreReadOnlyFields = true;
            opt.IgnoreReadOnlyProperties = true;
            opt.MaxDepth = 10;
            opt.NumberHandling = JsonNumberHandling.AllowReadingFromString;
            opt.PropertyNameCaseInsensitive = false;
            opt.PropertyNamingPolicy = JsonNamingPolicy.CamelCase;
            opt.AllowTrailingCommas = true;
            opt.ReadCommentHandling = JsonCommentHandling.Disallow;
            opt.WriteIndented = false;
            //opt.ReferenceHandler = ReferenceHandler.Preserve;
            opt.Encoder = JavaScriptEncoder.Default;
            opt.DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull;
            opt.Converters.Add(new NumberJsonConverterDot00());
        };
    }
}
