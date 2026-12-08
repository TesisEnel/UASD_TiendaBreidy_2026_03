namespace BonaoSells.WinForms.Models;

public class LoginRequest
{
    public string UsuarioOCorreo { get; set; } = string.Empty;
    public string Contrasena { get; set; } = string.Empty;
}

public class LoginResponse
{
    public bool Exito { get; set; }
    public string? MensajeError { get; set; }
    public UsuarioDto? Usuario { get; set; }
    public string? NombreCompleto { get; set; }
    public string? Email { get; set; }
    public string? Cargo { get; set; }
}

public class UsuarioDto
{
    public int UsuarioId { get; set; }
    public int EmpleadoId { get; set; }
    public string NombreUsuario { get; set; } = string.Empty;
    public bool Activo { get; set; }
}

public class CrearUsuarioRequest
{
    public UsuarioDto Usuario { get; set; } = new();
    public string Contrasena { get; set; } = string.Empty;
}

public class EmpleadoDto
{
    public int EmpleadoId { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Cargo { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }

    public string NombreCompleto =>
        string.Join(" ", new[] { Nombre, Apellido }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

public class CategoriaDto
{
    public int CategoriaId { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
}

public class MarcaDto
{
    public int MarcaId { get; set; }
    public string? Nombre { get; set; }
    public string? PaisOrigen { get; set; }
    public string? SitioWeb { get; set; }
}

public class ProductoDto
{
    public int ProductoId { get; set; }
    public int CategoriaId { get; set; }
    public int MarcaId { get; set; }
    public string? Sku { get; set; }
    public string? Nombre { get; set; }
    public string? Descripcion { get; set; }
    public decimal Costo { get; set; }
    public decimal Precio { get; set; }
    public int? Stock { get; set; }
    public int? PuntoReorden { get; set; }
    public string? Garantia { get; set; }
    public decimal? MargenGanancia { get; set; }
    public decimal? Itbis { get; set; }
}
