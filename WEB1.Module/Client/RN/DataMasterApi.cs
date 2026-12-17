using Microsoft.JSInterop;
using System.Net.Http.Headers;
using System.Text;
using System.Text.Json;
using WEB1.Module.DTOs;

namespace WEB1.Module.CLIENT.RN
{
    public class DataMasterApi
    {
        private readonly HttpClient _httpClient;
        private readonly IJSRuntime _js;
        private readonly JsonSerializerOptions _jsonOptions = new() { PropertyNameCaseInsensitive = true };

        public DataMasterApi(IHttpClientFactory httpClientFactory, IJSRuntime js)
        {
            _httpClient = httpClientFactory.CreateClient("BackendApi");
            _js = js;
        }

        public string ApiBaseUrl => _httpClient.BaseAddress?.ToString().TrimEnd('/') ?? string.Empty;

        private async Task SetAuthorizationHeaderAsync()
        {
            try
            {
                var token = await _js.InvokeAsync<string>("localStorage.getItem", "authToken");
                _httpClient.DefaultRequestHeaders.Authorization = !string.IsNullOrWhiteSpace(token)
                    ? new AuthenticationHeaderValue("Bearer", token)
                    : null;
            }
            catch
            {
                // Ignorar durante prerendering
            }
        }

        #region Helpers HTTP Nativos

        private async Task<Result<T>> ProcessResponseAsync<T>(HttpResponseMessage response)
        {
            var content = await response.Content.ReadAsStringAsync();

            if (string.IsNullOrWhiteSpace(content))
            {
                return new Result<T>
                {
                    IsSuccess = false,
                    StatusCode = (int)response.StatusCode,
                    Message = $"Error HTTP {(int)response.StatusCode} ({response.ReasonPhrase})."
                };
            }

            try
            {
                var result = JsonSerializer.Deserialize<Result<T>>(content, _jsonOptions);
                if (result != null) return result;
            }
            catch
            {
                // Respuesta no envuelta en Result<T>
            }

            return new Result<T>
            {
                IsSuccess = false,
                StatusCode = (int)response.StatusCode,
                Message = response.IsSuccessStatusCode ? "No se pudo interpretar la respuesta." : $"Error {(int)response.StatusCode}: {content}"
            };
        }

        private async Task<Result<T>> SendGetAsync<T>(string endpoint, bool requiereAuth = true)
        {
            try
            {
                if (requiereAuth) await SetAuthorizationHeaderAsync();
                var response = await _httpClient.GetAsync(endpoint);
                return await ProcessResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return new Result<T> { IsSuccess = false, Message = ex.Message };
            }
        }

        private async Task<Result<T>> SendPostAsync<T>(string endpoint, object? data, bool requiereAuth = true)
        {
            try
            {
                if (requiereAuth) await SetAuthorizationHeaderAsync();
                var payload = data != null
                    ? new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json")
                    : new StringContent("{}", Encoding.UTF8, "application/json");

                var response = await _httpClient.PostAsync(endpoint, payload);
                return await ProcessResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return new Result<T> { IsSuccess = false, Message = ex.Message };
            }
        }

        private async Task<Result<T>> SendPutAsync<T>(string endpoint, object data)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                var payload = new StringContent(JsonSerializer.Serialize(data), Encoding.UTF8, "application/json");
                var response = await _httpClient.PutAsync(endpoint, payload);
                return await ProcessResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return new Result<T> { IsSuccess = false, Message = ex.Message };
            }
        }

        private async Task<Result<T>> SendDeleteAsync<T>(string endpoint)
        {
            try
            {
                await SetAuthorizationHeaderAsync();
                var response = await _httpClient.DeleteAsync(endpoint);
                return await ProcessResponseAsync<T>(response);
            }
            catch (Exception ex)
            {
                return new Result<T> { IsSuccess = false, Message = ex.Message };
            }
        }

        #endregion

        #region AUTH

        public Task<Result<UserProfileDTO>> GetMeAsync() =>
            SendGetAsync<UserProfileDTO>("api/Auth/Me");

        #endregion

        #region NOTAS

        public Task<Result<ResponseListDTO<NotaDTO>>> GetNotasPaginadoAsync(
            int pageNumber = 1,
            int pageSize = 50,
            string? vista = "all",
            string? q = null)
        {
            var url = $"api/Nota/PaginadoAndBuscador?pageNumber={pageNumber}&pageSize={pageSize}";
            if (!string.IsNullOrWhiteSpace(vista))
                url += $"&vista={Uri.EscapeDataString(vista)}";
            if (!string.IsNullOrWhiteSpace(q))
                url += $"&q={Uri.EscapeDataString(q)}";

            return SendGetAsync<ResponseListDTO<NotaDTO>>(url);
        }

        public Task<Result<NotaDTO>> GetNotaByIdAsync(int id) =>
            SendGetAsync<NotaDTO>($"api/Nota/{id}");

        public Task<Result<NotaDTO>> CrearNotaAsync(NotaCrearEditarDTO dto) =>
            SendPostAsync<NotaDTO>("api/Nota/Creacion", dto);

        public Task<Result<NotaDTO>> EditarNotaAsync(NotaCrearEditarDTO dto) =>
            SendPutAsync<NotaDTO>("api/Nota/Edicion", dto);

        public Task<Result<NotaDTO>> AccionRapidaNotaAsync(NotaAccionRapidaDTO dto) =>
            SendPutAsync<NotaDTO>("api/Nota/AccionRapida", dto);

        public Task<Result<object>> EliminarNotaAsync(int id) =>
            SendDeleteAsync<object>($"api/Nota/{id}");

        #endregion

        #region BIOMETRÍA (WEBAUTHN / HUELLA DIGITAL)

        public Task<Result<JsonElement>> RegistrarHuellaOpcionesAsync() =>
            SendPostAsync<JsonElement>("api/Biometria/RegistrarOpciones", null);

        public Task<Result<DispositivoBiometricoDTO>> RegistrarHuellaConfirmarAsync(BiometriaRegistrarConfirmarDTO dto) =>
            SendPostAsync<DispositivoBiometricoDTO>("api/Biometria/RegistrarConfirmar", dto);

        public Task<Result<List<DispositivoBiometricoDTO>>> GetMisDispositivosAsync() =>
            SendGetAsync<List<DispositivoBiometricoDTO>>("api/Biometria/MisDispositivos");

        public Task<Result<object>> EliminarDispositivoAsync(int id) =>
            SendDeleteAsync<object>($"api/Biometria/{id}");

        public Task<Result<BiometriaLoginOpcionesResponseDTO>> LoginHuellaOpcionesAsync(string? nombreUsuario) =>
            SendPostAsync<BiometriaLoginOpcionesResponseDTO>("api/Biometria/LoginOpciones", new BiometriaLoginOpcionesDTO { NombreUsuario = nombreUsuario }, requiereAuth: false);

        public Task<Result<AuthResponseDTO>> LoginHuellaConfirmarAsync(BiometriaLoginConfirmarDTO dto) =>
            SendPostAsync<AuthResponseDTO>("api/Biometria/LoginConfirmar", dto, requiereAuth: false);

        #endregion

        #region NOTIFICACIONES (WEB PUSH)

        public Task<Result<VapidKeyResponseDTO>> GetVapidPublicKeyAsync() =>
            SendGetAsync<VapidKeyResponseDTO>("api/Notificacion/VapidPublicKey");

        public Task<Result<DispositivoPushDTO>> SuscribirPushAsync(PushSuscribirDTO dto) =>
            SendPostAsync<DispositivoPushDTO>("api/Notificacion/Suscribir", dto);

        public Task<Result<List<DispositivoPushDTO>>> GetDispositivosPushAsync() =>
            SendGetAsync<List<DispositivoPushDTO>>("api/Notificacion/MisDispositivos");

        public Task<Result<object>> EliminarDispositivoPushAsync(int id) =>
            SendDeleteAsync<object>($"api/Notificacion/{id}");

        #endregion
    }
}
