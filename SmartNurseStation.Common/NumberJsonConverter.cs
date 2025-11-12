using System.Text.Json;
using System.Text.Json.Serialization;

namespace SmartNurseStation.Common
{

    public class NumberJsonConverter : JsonConverter<double>
    {
        private int _digit;


        /// <summary>
        /// 小数点后位数
        /// </summary>
        /// <param name="digit"></param>
        protected NumberJsonConverter(int digit)
        {
            _digit = digit;
        }
        public override double Read(ref Utf8JsonReader reader, Type typeToConvert, JsonSerializerOptions options)
        {
            return reader.GetDouble();
        }

        public override void Write(Utf8JsonWriter writer, double value, JsonSerializerOptions options)
        {
            writer.WriteNumberValue(Math.Round(value, _digit));
        }

    }

    public class NumberJsonConverterDot00 : NumberJsonConverter
    {
        public NumberJsonConverterDot00() : base(2) { }
    }
}
