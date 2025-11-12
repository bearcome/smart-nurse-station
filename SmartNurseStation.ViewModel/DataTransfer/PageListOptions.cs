namespace SmartNurseStation.ViewModel.DataTransfer
{
    /// <summary>
    /// 配置his接口返回属性的名称
    /// </summary>
    public class PageListOptions
    {
        public string Items { get; set; }
        public string TotalCount { get; set; }
        public string PageIndex { get; set; }
        public string PageSize { get; set; }
    }
}
