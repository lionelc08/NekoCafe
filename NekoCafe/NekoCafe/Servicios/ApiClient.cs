using System;
using System.Collections.Generic;
using System.Text;
using System.Configuration;
using System.Net;
using System.Net.Http;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace NekoCafe.Servicios
{
    public class ApiException : Exception
    {
        public HttpStatusCode StatusCode { get; }
        public ApiException(HttpStatusCode statusCode, string message) : base(message)
        {
            StatusCode = statusCode;
        }
    }

    public static class ApiClient
    {
        private static readonly HttpClient _http;
        private static readonly JsonSerializerOptions _jsonOptions = new JsonSerializerOptions
        {
            PropertyNameCaseInsensitive = true,
            PropertyNamingPolicy = JsonNamingPolicy.CamelCase
        };

        static ApiClient()
        {
            string baseUrl = ConfigurationManager.AppSettings["ApiUrl"] ?? "http://localhost:5080/api/";
            if (!baseUrl.EndsWith("/")) baseUrl += "/";

            _http = new HttpClient
            {
                BaseAddress = new Uri(baseUrl),
                Timeout = TimeSpan.FromSeconds(30)
            };
        }

        private static void PrepararToken()
        {
            if (!string.IsNullOrEmpty(Sesion.Token))
                _http.DefaultRequestHeaders.Authorization = new AuthenticationHeaderValue("Bearer", Sesion.Token);
            else
                _http.DefaultRequestHeaders.Authorization = null;
        }

        public static async Task<T> GetAsync<T>(string endpoint)
        {
            PrepararToken();
            return await EjecutarAsync<T>(() => _http.GetAsync(endpoint));
        }

        public static async Task<TResponse> PostAsync<TRequest, TResponse>(string endpoint, TRequest data)
        {
            PrepararToken();
            return await EjecutarAsync<TResponse>(() => _http.PostAsJsonAsync(endpoint, data, _jsonOptions));
        }

        public static async Task PutAsync<TRequest>(string endpoint, TRequest data)
        {
            PrepararToken();
            await EjecutarSinRespuestaAsync(() => _http.PutAsJsonAsync(endpoint, data, _jsonOptions));
        }

        public static async Task DeleteAsync(string endpoint)
        {
            PrepararToken();
            await EjecutarSinRespuestaAsync(() => _http.DeleteAsync(endpoint));
        }

        private static async Task<T> EjecutarAsync<T>(Func<Task<HttpResponseMessage>> peticion)
        {
            try
            {
                using (HttpResponseMessage res = await peticion())
                {
                    await ValidarRespuesta(res);
                    if (res.StatusCode == HttpStatusCode.NoContent) return default;
                    return await res.Content.ReadFromJsonAsync<T>(_jsonOptions);
                }
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con el servidor. Verifique que la API esté encendida.");
            }
        }

        private static async Task EjecutarSinRespuestaAsync(Func<Task<HttpResponseMessage>> peticion)
        {
            try
            {
                using (HttpResponseMessage res = await peticion())
                {
                    await ValidarRespuesta(res);
                }
            }
            catch (HttpRequestException)
            {
                throw new Exception("No se pudo conectar con el servidor. Verifique que la API esté encendida.");
            }
        }

        private static async Task ValidarRespuesta(HttpResponseMessage res)
        {
            if (res.IsSuccessStatusCode) return;

            string detalle = await res.Content.ReadAsStringAsync();

            switch (res.StatusCode)
            {
                case HttpStatusCode.Unauthorized: // 401
                    Sesion.Cerrar();
                    MessageBox.Show("Su sesión ha expirado. Inicie sesión nuevamente.", "Sesión expirada", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    Application.Restart();
                    throw new ApiException(res.StatusCode, "Sesión expirada.");

                case HttpStatusCode.Forbidden: // 403
                    throw new ApiException(res.StatusCode, "No tiene permisos para realizar esta acción.");

                case HttpStatusCode.BadRequest: // 400
                case HttpStatusCode.Conflict:   // 409
                    throw new ApiException(res.StatusCode, string.IsNullOrWhiteSpace(detalle) ? "Datos inválidos o registro duplicado." : detalle);

                default:
                    throw new ApiException(res.StatusCode, $"Error del servidor ({(int)res.StatusCode}): {detalle}");
            }
        }
    }
}