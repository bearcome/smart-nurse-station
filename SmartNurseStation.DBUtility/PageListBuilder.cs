using Microsoft.EntityFrameworkCore;
using SmartNurseStation.Common.Extensions;
using SmartNurseStation.ViewModel.Common;

namespace SmartNurseStation.DBUtility
{
    public static class PageListBuilder
    {
        public static async Task<PageList<T>> ToPageListAsync<T>(this IQueryable<T> query, PageQuery search) where T : class
        {
            return new PageList<T>
            {
                PageIndex = search.PageIndex,
                PageSize = search.PageSize,
                TotalCount = await query.CountAsync(),
                Items = await query.OrderByStrProp(search.SortProp).Skip((search.PageIndex - 1) * search.PageSize).Take(search.PageSize).ToListAsync()
            };
        }

        public static async Task<PageList<T>> ToPageListSearchAsync<T, TSearch>(this IQueryable<T> query, PageQuery<TSearch>  search) where T : class where TSearch : ISearchModel, new()
        {
            return new PageList<T>
            {
                PageIndex = search.PageIndex,
                PageSize = search.PageSize,
                TotalCount = await query.CountAsync(),
                Items = await query.OrderByStrProp(search.SortProp).Skip((search.PageIndex - 1) * search.PageSize).Take(search.PageSize).ToListAsync()
            };
        }
    }
}
