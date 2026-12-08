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

public class CambiarContrasenaRequest
{
    public string NuevaContrasena { get; set; } = string.Empty;
}

public class CiudadDto
{
    public int CiudadId { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class EmpleadoDto
{
    public int EmpleadoId { get; set; }
    public string? Nombre { get; set; }
    public string? Apellido { get; set; }
    public string? Cargo { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public DateOnly? FechaContratacion { get; set; }

    public string NombreCompleto =>
        string.Join(" ", new[] { Nombre, Apellido }.Where(s => !string.IsNullOrWhiteSpace(s)));
}

public class ClienteDto
{
    public int ClienteId { get; set; }
    public string? DocumentoIdentidad { get; set; }
    public string? Email { get; set; }
    public string? Telefono { get; set; }
    public string? Direccion { get; set; }
    public DateOnly? FechaRegistro { get; set; }
    public string? NombreCompleto { get; set; }
    public int? CiudadId { get; set; }
}

public class ProveedorDto
{
    public int ProveedorId { get; set; }
    public string? NombreEmpresa { get; set; }
    public string? ContactoNombre { get; set; }
    public string? Telefono { get; set; }
    public string? Email { get; set; }
    public string? Direccion { get; set; }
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

public class MetodoPagoDto
{
    public int MetodoPagoId { get; set; }
    public string Nombre { get; set; } = string.Empty;
}

public class VentaDto
{
    public int VentaId { get; set; }
    public int ClienteId { get; set; }
    public int EmpleadoId { get; set; }
    public DateTime Fecha { get; set; }
    public decimal Total { get; set; }
    public decimal Subtotal { get; set; }
    public decimal Itbis { get; set; }
    public string? ComprobanteFiscal { get; set; }
    public int? MetodoPagoId { get; set; }
}

public class VentaDetalleDto
{
    public int VentaDetalleId { get; set; }
    public int VentaId { get; set; }
    public int ProductoId { get; set; }
    public int? Cantidad { get; set; }
    public decimal Precio { get; set; }
    public decimal Costo { get; set; }
    public decimal Itbis { get; set; }
}

public class CompraDto
{
    public int CompraId { get; set; }
    public int ProveedorId { get; set; }
    public int EmpleadoId { get; set; }
    public DateTime? Fecha { get; set; }
    public decimal Total { get; set; }
    public string? Estado { get; set; }
}

public class CompraDetalleDto
{
    public int CompraDetalleId { get; set; }
    public int CompraId { get; set; }
    public int ProductoId { get; set; }
    public int? Cantidad { get; set; }
    public decimal CostoUnitario { get; set; }
    public decimal Subtotal { get; set; }
}
