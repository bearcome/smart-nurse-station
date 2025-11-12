namespace BootstrapBlazorApp.Lib.Formatter
{
    /// <summary>
    /// bootstrap blazor 中用
    /// </summary>
    public class AgeFormatter
    {
        public static Task<string> IntAgeFormatter(object? d)
        {
            var ret = string.Empty;
            var data = d as TableColumnContext<PatientInfo, object?>;
            if (data != null && data.Value != null)
            {
                var val = (int)data.Value;
                ret = string.Format("{0}岁", val);
            }
            return Task.FromResult(ret);
        }

    }

}
