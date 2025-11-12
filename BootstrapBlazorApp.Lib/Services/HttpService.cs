using System.Net.Http.Json;
using System.Text.Json;

namespace BootstrapBlazorApp.Lib.Services
{
    public class HttpService : IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly JsonSerializerOptions _jsonSerializerOptions;
        private bool _disposedValue;

        public HttpService(HttpClient httpClient, JsonSerializerOptions jsonSerializerOptions)
        {
            _jsonSerializerOptions = jsonSerializerOptions;
            _httpClient = httpClient;
        }



        public async Task<T?> GetFromJsonAsync<T>(string url)
        {
            var response = await _httpClient.GetAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return default;
            }
            var resModel = await response.Content.ReadFromJsonAsync<ResponseModel<T>>(_jsonSerializerOptions);
            if (resModel == null || !resModel.IsOK)
            {
                return default;
            }

            return resModel!.Data;

        }

        public async Task<bool> PostAsJsonAsync<T>(string url, T obj)
        {
            var response = await _httpClient.PostAsJsonAsync<T>(url, obj);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var resModel = await response.Content.ReadFromJsonAsync<ResponseModel>(_jsonSerializerOptions);
            if (resModel == null || !resModel.IsOK)
            {
                return false;
            }
            return true;
        }
        public async Task<TRet?> PostAsJsonAsync<T, TRet>(string url, T obj)
        {
            var response = await _httpClient.PostAsJsonAsync<T>(url, obj);
            if (!response.IsSuccessStatusCode)
            {
                return default;
            }

            var resModel = await response.Content.ReadFromJsonAsync<ResponseModel<TRet>>(_jsonSerializerOptions);
            if (resModel == null || !resModel.IsOK)
            {
                return default;
            }
            return resModel.Data;
        }

        public async Task<bool> PutAsJsonAsync<T>(string url, T obj)
        {
            var response = await _httpClient.PutAsJsonAsync<T>(url, obj);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var resModel = await response.Content.ReadFromJsonAsync<ResponseModel>(_jsonSerializerOptions);
            if (resModel == null || !resModel.IsOK)
            {
                return false;
            }
            return true;
        }

        public async Task<bool> DeleteAsync(string url)
        {
            var response = await _httpClient.DeleteAsync(url);
            if (!response.IsSuccessStatusCode)
            {
                return false;
            }

            var resModel = await response.Content.ReadFromJsonAsync<ResponseModel>(_jsonSerializerOptions);
            if (resModel == null || !resModel.IsOK)
            {
                return false;
            }
            return true;
        }

        public async Task<QueryData<TView>> OnQueryAsync<TView, TQuery>(string url, TQuery query, QueryPageOptions options) where TView : class, new() where TQuery : ISearchModel, new()
        {

            PageQuery<TQuery> pageQuery = new PageQuery<TQuery>();
            pageQuery.PageIndex = options.PageIndex;
            pageQuery.PageSize = options.PageItems;
            pageQuery.SearchModel = query;
            pageQuery.SortProp = options.SortName;
            pageQuery.IsAsc = options.SortOrder == SortOrder.Asc;

            var res = await GetFromJsonAsync<PageList<TView>>($"{url}?{pageQuery.ToQueryString()}");

            return new QueryData<TView>()
            {
                Items = res?.Items ?? new List<TView>(),
                TotalCount = ((int?)res?.TotalCount) ?? 0,
                IsSorted = !string.IsNullOrEmpty(pageQuery.SortProp),
                IsFiltered = false,
                IsSearch = true
            };

        }

        public async Task<QueryData<TView>> OnQueryAsync<TView>(string url,  QueryPageOptions options) where TView : class, new()
        {

            PageQuery pageQuery = new PageQuery();
            pageQuery.PageIndex = options.PageIndex;
            pageQuery.PageSize = options.PageItems;
            pageQuery.SortProp = options.SortName;
            pageQuery.IsAsc = options.SortOrder == SortOrder.Asc;

            var res = await GetFromJsonAsync<PageList<TView>>($"{url}?{pageQuery.ToQueryString()}");

            return new QueryData<TView>()
            {
                Items = res?.Items ?? new List<TView>(),
                TotalCount = ((int?)res?.TotalCount) ?? 0,
                IsSorted = !string.IsNullOrEmpty(pageQuery.SortProp),
                IsFiltered = false,
                IsSearch = true
            };

        }

        public async Task<QueryData<TView>> OnQueryListAsync<TView>(string url, QueryPageOptions options) where TView : class, new()
        {
            PageQuery pageQuery = new PageQuery();
            pageQuery.PageIndex = options.PageIndex;
            pageQuery.PageSize = options.PageItems;
            pageQuery.SortProp = options.SortName;
            pageQuery.IsAsc = options.SortOrder == SortOrder.Asc;
            var res = await GetFromJsonAsync<List<TView>>($"{url}?{pageQuery.ToQueryString()}");

            return new QueryData<TView>()
            {
                Items = res ?? new List<TView>(),
                TotalCount = (res?.Count) ?? 0,
                IsSorted = false,
                IsFiltered = false,
                IsSearch = true
            };

        }

        protected virtual void Dispose(bool disposing)
        {
            if (!_disposedValue)
            {
                if (disposing)
                {
                    _httpClient.Dispose();
                }

                _disposedValue = true;
            }
        }

        public void Dispose()
        {
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
