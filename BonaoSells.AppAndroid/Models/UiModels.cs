using BonaoSells.Application.DTOs;

namespace BonaoSells.AppAndroid.Models;

public class ProductoDisplayModel
{
    public ProductoDto Producto { get; init; } = new();
    public string CategoriaNombre { get; init; } = "General";
    public string MarcaNombre { get; init; } = "Sin marca";

    public int ProductoId => Producto.ProductoId;
    public string Nombre => Producto.Nombre ?? "Producto sin nombre";
    public string Sku => string.IsNullOrWhiteSpace(Producto.Sku) ? "N/A" : Producto.Sku;
    public decimal Precio => Producto.Precio;
    public string PrecioTexto => $"RD$ {Producto.Precio:N2}";
    public int Stock => Producto.Stock ?? 0;
    public int PuntoReorden => Producto.PuntoReorden ?? 0;
    public bool StockBajo => Stock <= PuntoReorden;
    public string StockTexto => StockBajo ? $"Stock bajo: {Stock} uds" : $"Disponible: {Stock} uds";
    public Color StockBadgeColor => StockBajo ? Color.FromArgb("#FEE2E2") : Color.FromArgb("#D1FAE5");
    public Color StockTextColor => StockBajo ? Color.FromArgb("#B91C1C") : Color.FromArgb("#047857");
}

public class VentaDisplayModel
{
    public VentaDto Venta { get; init; } = new();
    public string ClienteNombre { get; init; } = "Cliente";
    public string MetodoPagoNombre { get; init; } = "N/A";

    public int VentaId => Venta.VentaId;
    public string Comprobante => string.IsNullOrWhiteSpace(Venta.ComprobanteFiscal) ? $"Venta #{Venta.VentaId}" : Venta.ComprobanteFiscal;
    public string FechaTexto => Venta.Fecha.ToString("dd/MM/yyyy HH:mm");
    public string TotalTexto => $"RD$ {Venta.Total:N2}";
    public string DesgloseTexto => $"Subtotal RD$ {Venta.Subtotal:N2}  •  ITBIS RD$ {Venta.Itbis:N2}";
}

public class CompraDisplayModel
{
    public CompraDto Compra { get; init; } = new();
    public string ProveedorNombre { get; init; } = "Proveedor";

    public int CompraId => Compra.CompraId;
    public string Estado => string.IsNullOrWhiteSpace(Compra.Estado) ? "Pendiente" : Compra.Estado;
    public string FechaTexto => Compra.Fecha?.ToString("dd/MM/yyyy HH:mm") ?? "Sin fecha";
    public string TotalTexto => $"RD$ {Compra.Total:N2}";

    public Color EstadoBadgeColor => Estado.ToLowerInvariant() switch
    {
        "recibida" => Color.FromArgb("#D1FAE5"),
        "cancelada" => Color.FromArgb("#FEE2E2"),
        _ => Color.FromArgb("#FEF3C7")
    };

    public Color EstadoTextColor => Estado.ToLowerInvariant() switch
    {
        "recibida" => Color.FromArgb("#047857"),
        "cancelada" => Color.FromArgb("#B91C1C"),
        _ => Color.FromArgb("#B45309")
    };
}

public class ClienteDisplayModel
{
    public ClienteDto Cliente { get; init; } = new();
    public string CiudadNombre { get; init; } = "Sin ciudad";

    public string NombreCompleto => Cliente.NombreCompleto ?? "Sin nombre";
    public string Documento => string.IsNullOrWhiteSpace(Cliente.DocumentoIdentidad) ? "Sin documento" : Cliente.DocumentoIdentidad;
    public string Telefono => string.IsNullOrWhiteSpace(Cliente.Telefono) ? "Sin teléfono" : Cliente.Telefono;
    public string Email => string.IsNullOrWhiteSpace(Cliente.Email) ? "Sin correo" : Cliente.Email;
    public string Direccion => string.IsNullOrWhiteSpace(Cliente.Direccion) ? "Sin dirección" : Cliente.Direccion;
}
