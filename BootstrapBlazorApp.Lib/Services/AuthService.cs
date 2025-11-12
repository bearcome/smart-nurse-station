using System.Net.Http.Headers;
using Blazored.LocalStorage;
using BootstrapBlazorApp.Lib.IServices;
using Microsoft.AspNetCore.Components.Authorization;
using SmartNurseStation.Common;

namespace BootstrapBlazorApp.Lib.Services
{
    public class AuthService : IAuthService, IDisposable
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authenticationStateProvider;
        private readonly ILocalStorageService _localStorage;
        private readonly JsonHelper _jsonHelper;
        private bool _disposedValue;

        public AuthService(HttpClient httpClient,
            AuthenticationStateProvider authenticationStateProvider,
            ILocalStorageService localStorage,
            JsonHelper jsonHelper)
        {
            _httpClient = httpClient;
            _authenticationStateProvider = authenticationStateProvider;
            _localStorage = localStorage;
            _jsonHelper = jsonHelper;
        }


        public async Task<ResponseModel<string>> Login(LoginModel loginModel)
        {
            var loginAsJson = _jsonHelper.Serialize(loginModel);
            var response = await _httpClient.PostAsync("Login", new StringContent(loginAsJson, Encoding.UTF8, "application/json"));

            if (!response.IsSuccessStatusCode)
            {
                return ResponseModel<string>.BadRequest;
            }

            var loginResult = _jsonHelper.Deserialize<ResponseModel<string>>(await response.Content.ReadAsStringAsync());
            if (loginResult == null || loginResult.StateCode != ResponseStateCode.OK || string.IsNullOrEmpty(loginResult.Data))
            {
                return ResponseModel<string>.ArgsInvalid;
            }

            await _localStorage.SetItemAsync("authToken", loginResult.Data);
            ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsAuthenticated(loginResult.Data);
            _httpClient.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", loginResult.Data);

            return loginResult;
        }

        public async Task Logout()
        {
            await _localStorage.RemoveItemAsync("authToken");
            ((ApiAuthenticationStateProvider)_authenticationStateProvider).MarkUserAsLoggedOut();
            _httpClient.DefaultRequestHeaders.Authorization = null;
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
            // 不要更改此代码。请将清理代码放入“Dispose(bool disposing)”方法中
            Dispose(disposing: true);
            GC.SuppressFinalize(this);
        }
    }
}
