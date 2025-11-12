namespace SmartNurseStation.ViewModel.Common
{
    public class PageList<T> where T : class
    {
        public List<T> Items { get; set; } = new List<T>();
        public long TotalCount { get; set; }
        public int PageIndex { get; set; }
        public int PageSize { get; set; }
        public int MaxPageIndex => (int)Math.Ceiling(1.0 * TotalCount / PageSize);


    }
}
