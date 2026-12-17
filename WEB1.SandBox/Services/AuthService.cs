using Microsoft.AspNetCore.Components.Authorization;
using System.Net.Http.Json;
using WEB1.SandBox.Authentication;
using WEB1.SandBox.DTOs;

namespace WEB1.SandBox.Services
{
    public class AuthService
    {
        private readonly HttpClient _httpClient;
        private readonly AuthenticationStateProvider _authStateProvider;

        public AuthService(
            IHttpClientFactory httpClientFactory,
            AuthenticationStateProvider authStateProvider)
        {
            _httpClient = httpClientFactory.CreateClient("BackendApi");
            _authStateProvider = authStateProvider;
        }

        public async Task<(bool Success, string Message)> LoginAsync(LoginDTO loginModel)
        {
            try
            {
                var response = await _httpClient.PostAsJsonAsync("api/Auth/Login", loginModel);
                var result = await response.Content.ReadFromJsonAsync<ApiResponse<AuthResponseDTO>>();

                if (response.IsSuccessStatusCode && result != null && result.IsSuccess && result.Value != null)
                {
                    await MarkAuthenticatedWithTokenAsync(result.Value.Token);
                    return (true, result.Message ?? "Inicio de sesión exitoso.");
                }

                return (false, BuildErrorMessage(result, "Credenciales inválidas o error en el servidor."));
            }
            catch (Exception ex)
            {
                return (false, $"Error al conectar con el servidor: {ex.Message}");
            }
        }

        public async Task MarkAuthenticatedWithTokenAsync(string token)
        {
            if (_authStateProvider is CustomAuthStateProvider customProvider)
            {
                await customProvider.MarkUserAsAuthenticated(token);
            }
        }

        public async Task LogoutAsync()
        {
            if (_authStateProvider is CustomAuthStateProvider customProvider)
            {
                await customProvider.MarkUserAsLoggedOut();
            }
        }

        public async Task<string?> GetTokenAsync()
        {
            if (_authStateProvider is CustomAuthStateProvider customProvider)
            {
                return await customProvider.GetTokenAsync();
            }
            return null;
        }

        private static string BuildErrorMessage(ApiResponse<AuthResponseDTO>? result, string fallback)
        {
            var errorMsg = result?.Message ?? fallback;
            if (result?.Errors != null && result.Errors.Count > 0)
            {
                errorMsg += $" ({string.Join(", ", result.Errors)})";
            }
            return errorMsg;
        }
    }
}
