using System.Net.Http.Json;
using System.Text.Json;
using BonaoSells.WinForms.Models;

namespace BonaoSells.WinForms.Services;

public class ApiResult<T>
{
    public bool Exito { get; init; }
    public T? Data { get; init; }
    public string? MensajeError { get; init; }

    public static ApiResult<T> Ok(T? data) => new() { Exito = true, Data = data };
    public static ApiResult<T> Fail(string error) => new() { Exito = false, MensajeError = error };
}

public static class ApiClient
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private static HttpClient Http = CrearHttpClient();

    private static HttpClient CrearHttpClient() => new()
    {
        BaseAddress = new Uri(Environment.GetEnvironmentVariable("BONAOSELLS_API_URL") ?? "http://localhost:5011/"),
        Timeout = TimeSpan.FromSeconds(15)
    };

    public static void ConfigureHttpClient(HttpClient httpClient)
    {
        Http = httpClient ?? throw new ArgumentNullException(nameof(httpClient));
    }

    public static void ResetHttpClient()
    {
        Http = CrearHttpClient();
    }

    public static async Task<LoginResponse> LoginAsync(string usuarioOCorreo, string contrasena)
    {
        try
        {
            var payload = new LoginRequest
            {
                UsuarioOCorreo = usuarioOCorreo.Trim(),
                Contrasena = contrasena
            };

            using var response = await Http.PostAsJsonAsync("api/auth/login", payload);
            var content = await response.Content.ReadAsStringAsync();

            if (!string.IsNullOrWhiteSpace(content))
            {
                var result = JsonSerializer.Deserialize<LoginResponse>(content, JsonOptions);
                if (result != null)
                {
                    if (!response.IsSuccessStatusCode && string.IsNullOrWhiteSpace(result.MensajeError))
                        result.MensajeError = "Credenciales inválidas.";
                    return result;
                }
            }

            return new LoginResponse
            {
                Exito = response.IsSuccessStatusCode,
                MensajeError = response.IsSuccessStatusCode ? null : "No se pudo validar las credenciales."
            };
        }
        catch (HttpRequestException)
        {
            return new LoginResponse
            {
                Exito = false,
                MensajeError = "No se pudo conectar con la API. Verifique que BonaoSells.API esté en ejecución."
            };
        }
        catch (TaskCanceledException)
        {
            return new LoginResponse
            {
                Exito = false,
                MensajeError = "Tiempo de espera agotado al conectar con la API."
            };
        }
    }

    public static async Task<ApiResult<List<T>>> GetListAsync<T>(string endpoint)
    {
        try
        {
            using var response = await Http.GetAsync(endpoint);
            if (!response.IsSuccessStatusCode)
                return ApiResult<List<T>>.Fail(await ExtraerErrorAsync(response));

            var data = await response.Content.ReadFromJsonAsync<List<T>>(JsonOptions);
            return ApiResult<List<T>>.Ok(data ?? []);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiResult<List<T>>.Fail(FormatearExcepcion(ex));
        }
    }

    public static async Task<ApiResult<TRes>> PostAsync<TReq, TRes>(string endpoint, TReq payload)
    {
        try
        {
            using var response = await Http.PostAsJsonAsync(endpoint, payload);
            if (!response.IsSuccessStatusCode)
                return ApiResult<TRes>.Fail(await ExtraerErrorAsync(response));

            if (response.Content.Headers.ContentLength == 0)
                return ApiResult<TRes>.Ok(default);

            var data = await response.Content.ReadFromJsonAsync<TRes>(JsonOptions);
            return ApiResult<TRes>.Ok(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiResult<TRes>.Fail(FormatearExcepcion(ex));
        }
    }

    public static async Task<ApiResult<bool>> PutAsync<TReq>(string endpoint, TReq payload)
    {
        try
        {
            using var response = await Http.PutAsJsonAsync(endpoint, payload);
            return response.IsSuccessStatusCode
                ? ApiResult<bool>.Ok(true)
                : ApiResult<bool>.Fail(await ExtraerErrorAsync(response));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    public static async Task<ApiResult<bool>> PatchAsync<TReq>(string endpoint, TReq payload)
    {
        try
        {
            using var response = await Http.PatchAsJsonAsync(endpoint, payload);
            return response.IsSuccessStatusCode
                ? ApiResult<bool>.Ok(true)
                : ApiResult<bool>.Fail(await ExtraerErrorAsync(response));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    public static async Task<ApiResult<bool>> DeleteAsync(string endpoint)
    {
        try
        {
            using var response = await Http.DeleteAsync(endpoint);
            return response.IsSuccessStatusCode
                ? ApiResult<bool>.Ok(true)
                : ApiResult<bool>.Fail(await ExtraerErrorAsync(response));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    private static async Task<string> ExtraerErrorAsync(HttpResponseMessage response)
    {
        var body = await response.Content.ReadAsStringAsync();
        if (!string.IsNullOrWhiteSpace(body))
            return $"Error {(int)response.StatusCode}: {body}";

        return $"Error HTTP {(int)response.StatusCode} ({response.ReasonPhrase}).";
    }

    private static string FormatearExcepcion(Exception ex) => ex switch
    {
        HttpRequestException => "No se pudo conectar con la API. Verifique que BonaoSells.API esté en ejecución.",
        TaskCanceledException => "Tiempo de espera agotado al comunicarse con la API.",
        JsonException => "La respuesta del servidor no tiene el formato esperado.",
        _ => ex.Message
    };
}
