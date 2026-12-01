using System.Net.Http.Json;
using System.Text.Json;

namespace BonaoSells.Blazor.Services;

public interface IAuthApiService
{
    Task<LoginResponse> LoginAsync(string usuarioOCorreo, string contrasena, CancellationToken cancellationToken = default);
}

public class AuthApiService : IAuthApiService
{
    private static readonly JsonSerializerOptions JsonOptions = new()
    {
        PropertyNameCaseInsensitive = true
    };

    private readonly HttpClient _httpClient;

    public AuthApiService(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    public async Task<LoginResponse> LoginAsync(string usuarioOCorreo, string contrasena, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(usuarioOCorreo) || string.IsNullOrWhiteSpace(contrasena))
        {
            return new LoginResponse
            {
                Exito = false,
                MensajeError = "Debe ingresar el usuario o correo electrónico y la contraseña."
            };
        }

        try
        {
            var payload = new LoginApiRequest
            {
                UsuarioOCorreo = usuarioOCorreo.Trim(),
                Contrasena = contrasena
            };

            using var response = await _httpClient.PostAsJsonAsync("api/auth/login", payload, cancellationToken);
            var content = await response.Content.ReadAsStringAsync(cancellationToken);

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
                MensajeError = "No fue posible conectar con el servicio de autenticación. Verifique que la API esté en ejecución."
            };
        }
        catch (TaskCanceledException)
        {
            return new LoginResponse
            {
                Exito = false,
                MensajeError = "Tiempo de espera agotado al conectar con el servicio de autenticación."
            };
        }
    }
}

public class LoginApiRequest
{
    public string UsuarioOCorreo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Exito { get; set; }
    public string? MensajeError { get; set; }
    public UsuarioAuthDto? Usuario { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Email { get; set; }
    public string? Cargo { get; set; }
}

public class UsuarioAuthDto
{
    public int UsuarioId { get; set; }
    public int EmpleadoId { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public bool Activo { get; set; }
}
