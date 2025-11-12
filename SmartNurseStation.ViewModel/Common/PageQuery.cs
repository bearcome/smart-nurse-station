namespace SmartNurseStation.ViewModel.Common
{
    public class PageQuery
    {
        public int PageIndex { get; set; } = 1;
        public int PageSize { get; set; } = 5;

        public string? SortProp { get; set; }
        public bool IsAsc { get; set; } = true;
        public string ToQueryString()
        {
            return $"PageIndex={PageIndex}&PageSize={PageSize}&SortProp={SortProp}&IsAsc={IsAsc}";
        }
    }


    public class PageQuery<T> : PageQuery where T : ISearchModel, new()
    {
        public T SearchModel { get; set; } = new T();

        public new string ToQueryString()
        {
            return $"{base.ToQueryString()}&{SearchModel.ToQueryString($"{nameof(SearchModel)}.")}";
        }
    }
}
