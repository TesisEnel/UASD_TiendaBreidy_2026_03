using BonaoSells.WinForms.Models;

namespace BonaoSells.WinForms.Services;

public static class UserSession
{
    public static int UsuarioId { get; private set; }
    public static int EmpleadoId { get; private set; }
    public static string NombreUsuario { get; private set; } = string.Empty;
    public static string NombreCompleto { get; private set; } = string.Empty;
    public static string Cargo { get; private set; } = string.Empty;
    public static string Email { get; private set; } = string.Empty;
    public static bool EstaAutenticado => UsuarioId > 0;

    public static void Iniciar(LoginResponse response)
    {
        UsuarioId = response.Usuario?.UsuarioId ?? 0;
        EmpleadoId = response.Usuario?.EmpleadoId ?? 0;
        NombreUsuario = response.Usuario?.NombreUsuario ?? string.Empty;
        NombreCompleto = string.IsNullOrWhiteSpace(response.NombreCompleto)
            ? NombreUsuario
            : response.NombreCompleto;
        Cargo = string.IsNullOrWhiteSpace(response.Cargo) ? "Usuario" : response.Cargo;
        Email = response.Email ?? string.Empty;
    }

    public static void Cerrar()
    {
        UsuarioId = 0;
        EmpleadoId = 0;
        NombreUsuario = string.Empty;
        NombreCompleto = string.Empty;
        Cargo = string.Empty;
        Email = string.Empty;
    }

    public static void AplicarEnMenu(Label lblUsuario, Label lblRol)
    {
        lblUsuario.Text = EstaAutenticado ? NombreUsuario : "Invitado";
        lblRol.Text = EstaAutenticado ? Cargo : "Sin sesión";
    }
}
