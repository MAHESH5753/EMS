using EMS_API.ViewModels;
using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace EMS.Services
{
    public class AuthService
    {
        private readonly HttpClient _http;
        private readonly IJSRuntime _js;

        public AuthService(HttpClient http, IJSRuntime js)
        {
            _http = http;
            _js = js;
        }

        public async Task<bool> Login(LoginViewModel login)
        {
            var response = await _http.PostAsJsonAsync("auth/Login", login);

            if (!response.IsSuccessStatusCode)
                return false;

            var result = await response.Content.ReadFromJsonAsync<TokenResponse>();

            await _js.InvokeVoidAsync("localStorage.setItem", "token", result.token);

            return true;
        }


        public async Task Register(RegisterViewModel user)
        {
            var response = await _http.PostAsJsonAsync("auth/Registration", user);

            response.EnsureSuccessStatusCode();
        }
        public async Task Logout()
        {
            await _js.InvokeVoidAsync("localStorage.removeItem", "token");
        }

        public async Task<string> GetToken()
        {
            return await _js.InvokeAsync<string>("localStorage.getItem", "token");
        }


        
        public async Task<bool> IsAuthenticated()
        {
            var token = await _js.InvokeAsync<string>("localStorage.getItem", "token");

            Console.WriteLine($"TOKEN: {token}");

            if (string.IsNullOrEmpty(token))
                return false;

            return true;
        }

        public async Task AttachToken()
        {
            var token = await GetToken();

            if (!string.IsNullOrEmpty(token))
            {
                _http.DefaultRequestHeaders.Authorization =
                    new AuthenticationHeaderValue("Bearer", token);
            }
        }

        class TokenResponse
        {
            public string token { get; set; }
        }
    }
}