using System.Net.Http.Json;
using System.Text.Json;

namespace BonaoSells.AppAndroid.Services;

public class ApiOperationResult<T>
{
    public bool Exito { get; init; }
    public T? Data { get; init; }
    public string? MensajeError { get; init; }

    public static ApiOperationResult<T> Ok(T? data) => new() { Exito = true, Data = data };
    public static ApiOperationResult<T> Fail(string error) => new() { Exito = false, MensajeError = error };
}

public class ApiClientService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;
    private readonly ApiSettingsService _settings;

    public ApiClientService(HttpClient httpClient, ApiSettingsService settings)
    {
        _httpClient = httpClient;
        _settings = settings;
    }

    public async Task<ApiOperationResult<List<T>>> GetListAsync<T>(string endpoint, CancellationToken ct = default)
    {
        var result = await GetAsync<List<T>>(endpoint, ct);
        return result.Exito
            ? ApiOperationResult<List<T>>.Ok(result.Data ?? [])
            : ApiOperationResult<List<T>>.Fail(result.MensajeError ?? "Error al consultar la API.");
    }

    public async Task<ApiOperationResult<T>> GetAsync<T>(string endpoint, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.GetAsync(_settings.BuildUri(endpoint), ct);
            if (!response.IsSuccessStatusCode)
                return ApiOperationResult<T>.Fail(await ExtraerMensajeErrorAsync(response, ct));

            var data = await response.Content.ReadFromJsonAsync<T>(JsonOptions, ct);
            return ApiOperationResult<T>.Ok(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or UriFormatException)
        {
            return ApiOperationResult<T>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<TRes>> PostAsync<TReq, TRes>(string endpoint, TReq payload, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.PostAsJsonAsync(_settings.BuildUri(endpoint), payload, ct);
            if (!response.IsSuccessStatusCode)
                return ApiOperationResult<TRes>.Fail(await ExtraerMensajeErrorAsync(response, ct));

            if (response.Content.Headers.ContentLength == 0)
                return ApiOperationResult<TRes>.Ok(default);

            var data = await response.Content.ReadFromJsonAsync<TRes>(JsonOptions, ct);
            return ApiOperationResult<TRes>.Ok(data);
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException or UriFormatException)
        {
            return ApiOperationResult<TRes>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<bool>> PutAsync<TReq>(string endpoint, TReq payload, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.PutAsJsonAsync(_settings.BuildUri(endpoint), payload, ct);
            return response.IsSuccessStatusCode
                ? ApiOperationResult<bool>.Ok(true)
                : ApiOperationResult<bool>.Fail(await ExtraerMensajeErrorAsync(response, ct));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
        {
            return ApiOperationResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    public async Task<ApiOperationResult<bool>> DeleteAsync(string endpoint, CancellationToken ct = default)
    {
        try
        {
            using var response = await _httpClient.DeleteAsync(_settings.BuildUri(endpoint), ct);
            return response.IsSuccessStatusCode
                ? ApiOperationResult<bool>.Ok(true)
                : ApiOperationResult<bool>.Fail(await ExtraerMensajeErrorAsync(response, ct));
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or UriFormatException)
        {
            return ApiOperationResult<bool>.Fail(FormatearExcepcion(ex));
        }
    }

    private static async Task<string> ExtraerMensajeErrorAsync(HttpResponseMessage response, CancellationToken ct)
    {
        var raw = await response.Content.ReadAsStringAsync(ct);
        if (!string.IsNullOrWhiteSpace(raw))
        {
            try
            {
                using var doc = JsonDocument.Parse(raw);
                if (doc.RootElement.TryGetProperty("mensajeError", out var msg) &&
                    msg.ValueKind == JsonValueKind.String &&
                    !string.IsNullOrWhiteSpace(msg.GetString()))
                {
                    return msg.GetString()!;
                }
            }
            catch (JsonException)
            {
                var trimmed = raw.Trim().Trim('"');
                if (trimmed.Length <= 220)
                    return trimmed;
            }
        }

        return $"Error {(int)response.StatusCode} ({response.ReasonPhrase}) al comunicarse con BonaoSells.API.";
    }

    private static string FormatearExcepcion(Exception ex) => ex switch
    {
        HttpRequestException => "No se pudo conectar con BonaoSells.API. Verifica que la API esté activa y la URL sea correcta.",
        TaskCanceledException => "La solicitud a BonaoSells.API excedió el tiempo de espera.",
        UriFormatException => "La URL configurada para la API no tiene un formato válido.",
        _ => "No se pudo procesar la respuesta de la API."
    };
}
