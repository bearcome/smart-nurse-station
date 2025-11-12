using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.ViewModel.DataTransfer
{
    public class PageQueryOptions
    {
        public string PageIndex { get; set; }
        public string PageSize { get; set; }

        public string SortProp { get; set; }
        public string IsAsc { get; set; }

        public string FormatToHisQuery(PageQuery pageQuery)
        {
            return $"{PageIndex}={pageQuery.PageIndex}&{PageSize}={pageQuery.PageSize}&{SortProp}={pageQuery.SortProp}&{IsAsc}={pageQuery.IsAsc}";
        }
    }
}
