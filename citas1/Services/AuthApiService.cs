namespace citas1.Services
{
    using citas1.MiddleWare;
    using Citas1.Shared.Response;
    using Microsoft.AspNetCore.Components.Authorization;
    using System.Net.Http.Headers;
    using System.Net.Http.Json;

    public class AuthApiService
    {
        private readonly HttpClient _http;
        private readonly TokenStorageService _storage;
        private readonly JwtAuthStateProvider _authState;

        public AuthApiService(HttpClient http, TokenStorageService storage, AuthenticationStateProvider auth)
        {
            _http = http;
            _storage = storage;
            _authState = (JwtAuthStateProvider)auth;
        }

        public async Task<bool> LoginAsync(string user, string pass, string type)
        {
            var url = type == "admin"
                ? "api/auth/admin/login"
                : "api/auth/user/login";

            var res = await _http.PostAsJsonAsync(url, new
            {
                Username = user,
                Password = pass
            });

            if (!res.IsSuccessStatusCode)
                return false;

            var data = await res.Content.ReadFromJsonAsync<LoginResponse>();
            //await _storage.SetTokenAsync(data!.Token);
            await _storage.SetTokenAsync(data!.Token);
            _authState.NotifyUserAuthentication(data.Token);

            return true;
        }

        public async Task AttachTokenAsync()
        {
            var token = await _storage.GetTokenAsync();
            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }
    }

}
