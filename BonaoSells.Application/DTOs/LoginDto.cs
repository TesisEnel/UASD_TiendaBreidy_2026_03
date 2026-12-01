namespace BonaoSells.Application.DTOs;

public class LoginRequestDto
{
    public string UsuarioOCorreo { get; set; } = string.Empty;

    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResultDto
{
    public bool Exito { get; set; }

    public string? MensajeError { get; set; }

    public UsuarioDto? Usuario { get; set; }

    public string? NombreCompleto { get; set; }

    public string? Email { get; set; }

    public string? Cargo { get; set; }
}
