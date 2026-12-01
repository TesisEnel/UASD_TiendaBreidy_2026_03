using System.Net.Http.Json;
using System.Text.Json;

namespace BonaoSells.Blazor.Services;

public class ApiOperationResult<T>
{
    public bool Exito { get; init; }
    public T? Data { get; init; }
    public string? MensajeError { get; init; }

    public static ApiOperationResult<T> Ok(T? data) => new() { Exito = true, Data = data };
    public static ApiOperationResult<T> Fail(string error) => new() { Exito = false, MensajeError = error };
}

public interface IApiClientService
{
    Task<ApiOperationResult<List<T>>> GetListAsync<T>(string endpoint, CancellationToken ct = default);
    Task<ApiOperationResult<T>> GetAsync<T>(string endpoint, CancellationToken ct = default);
    Task<ApiOperationResult<TRes>> PostAsync<TReq, TRes>(string endpoint, TReq payload, CancellationToken ct = default);
    Task<ApiOperationResult<bool>> PutAsync<TReq>(string endpoint, TReq payload, CancellationToken ct = default);
    Task<ApiOperationResult<bool>> PatchAsync<TReq>(string endpoint, TReq payload, CancellationToken ct = default);
    Task<ApiOperationResult<bool>> DeleteAsync(string endpoint, CancellationToken ct = default);
}

public class ApiClientService : IApiClientService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public ApiClientService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<ApiOperationResult<List<T>>> GetListAsync<T>(string endpoint, CancellationToken ct = default)
    {
        var result = await GetAsync<List<T>>(endpoint, ct);
        if (!result.Exito)
            return ApiOperationResult<List<T>>.Fail(result.MensajeError ?? "Error al consultar los datos.");

        return ApiOperationResult<List<T>>.Ok(result.Data ?? []);
    }

    public async Task<ApiOperationResult<T>> GetAsync<T>(string endpoint, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(endpoint, ct);
            if (!response.IsSuccessStatusCode)
                return ApiOperationResult<T>.Fail(await ExtraerMensajeErrorAsync(response, ct));

            var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
            return ApiOperationResult<T>.Ok(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiOperationResult<T>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<TRes>> PostAsync<TReq, TRes>(string endpoint, TReq payload, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(endpoint, payload, ct);
            if (!response.IsSuccessStatusCode)
                return ApiOperationResult<TRes>.Fail(await ExtraerMensajeErrorAsync(response, ct));

            if (response.Content.Headers.ContentLength == 0)
                return ApiOperationResult<TRes>.Ok(default);

            var data = await response.Content.ReadFromJsonAsync<TRes>(JsonOptions, ct);
            return ApiOperationResult<TRes>.Ok(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            return ApiOperationResult<TRes>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<bool>> PutAsync<TReq>(string endpoint, TReq payload, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.PutAsJsonAsync(endpoint, payload, ct);
            return response.IsSuccessStatusCode
                ? ApiOperationResult<bool>.Ok(true)
                : ApiOperationResult<bool>.Fail(await ExtraerMensajeErrorAsync(response, ct));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiOperationResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<bool>> PatchAsync<TReq>(string endpoint, TReq payload, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.PatchAsJsonAsync(endpoint, payload, ct);
            return response.IsSuccessStatusCode
                ? ApiOperationResult<bool>.Ok(true)
                : ApiOperationResult<bool>.Fail(await ExtraerMensajeErrorAsync(response, ct));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiOperationResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<bool>> DeleteAsync(string endpoint, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync(endpoint, ct);
            return response.IsSuccessStatusCode
                ? ApiOperationResult<bool>.Ok(true)
                : ApiOperationResult<bool>.Fail(await ExtraerMensajeErrorAsync(response, ct));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException)
        {
            return ApiOperationResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    private static async Task<string> ExtraerMensajeErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var raw = await response.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            var trimmed = raw.Trim().Trim('"');
            if (trimmed.Length <= 220 && !trimmed.StartsWith('{'))
                return trimmed;
        }

        return $"Error {(int)response.StatusCode} ({response.ReasonPhrase}) al comunicarse con la API.";
    }

    private static string FormatearExcepcion(Exception ex) => ex switch
    {
        HttpRequestException => "No se pudo conectar con BonaoSells.API. Verifique que el servicio esté en ejecución.",
        TaskCanceledException => "La solicitud a la API tardó demasiado tiempo.",
        _ => "Error al procesar la respuesta del servidor."
    };
}
