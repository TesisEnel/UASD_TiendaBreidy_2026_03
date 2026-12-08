using BonaoSells.Application.DTOs;

namespace BonaoSells.AppAndroid.Services;

public class BonaoSellsApiService
{
    private readonly ApiClientService _api;

    public BonaoSellsApiService(ApiClientService api)
    {
        _api = api;
    }

    public Task<ApiOperationResult<LoginResultDto>> LoginAsync(string usuarioOCorreo, string contrasena, CancellationToken ct = default)
        => _api.PostAsync<LoginRequestDto, LoginResultDto>("api/auth/login", new LoginRequestDto
        {
            UsuarioOCorreo = usuarioOCorreo.Trim(),
            Contrasena = contrasena
        }, ct);

    public Task<ApiOperationResult<List<ProductoDto>>> ObtenerProductosAsync(CancellationToken ct = default)
        => _api.GetListAsync<ProductoDto>("api/productos", ct);

    public Task<ApiOperationResult<List<CategoriaDto>>> ObtenerCategoriasAsync(CancellationToken ct = default)
        => _api.GetListAsync<CategoriaDto>("api/categorias", ct);

    public Task<ApiOperationResult<List<MarcaDto>>> ObtenerMarcasAsync(CancellationToken ct = default)
        => _api.GetListAsync<MarcaDto>("api/marcas", ct);

    public Task<ApiOperationResult<List<EspecificacionTecnicaDto>>> ObtenerEspecificacionesAsync(CancellationToken ct = default)
        => _api.GetListAsync<EspecificacionTecnicaDto>("api/especificacionestecnicas", ct);

    public Task<ApiOperationResult<List<ClienteDto>>> ObtenerClientesAsync(CancellationToken ct = default)
        => _api.GetListAsync<ClienteDto>("api/clientes", ct);

    public Task<ApiOperationResult<ClienteDto>> CrearClienteAsync(ClienteDto cliente, CancellationToken ct = default)
        => _api.PostAsync<ClienteDto, ClienteDto>("api/clientes", cliente, ct);

    public Task<ApiOperationResult<List<CiudadDto>>> ObtenerCiudadesAsync(CancellationToken ct = default)
        => _api.GetListAsync<CiudadDto>("api/ciudades", ct);

    public Task<ApiOperationResult<List<VentaDto>>> ObtenerVentasAsync(CancellationToken ct = default)
        => _api.GetListAsync<VentaDto>("api/ventas", ct);

    public Task<ApiOperationResult<VentaDto>> CrearVentaAsync(VentaDto venta, CancellationToken ct = default)
        => _api.PostAsync<VentaDto, VentaDto>("api/ventas", venta, ct);

    public Task<ApiOperationResult<VentaDetalleDto>> CrearVentaDetalleAsync(VentaDetalleDto detalle, CancellationToken ct = default)
        => _api.PostAsync<VentaDetalleDto, VentaDetalleDto>("api/ventadetalles", detalle, ct);

    public Task<ApiOperationResult<List<MetodoPagoDto>>> ObtenerMetodosPagoAsync(CancellationToken ct = default)
        => _api.GetListAsync<MetodoPagoDto>("api/metodopagos", ct);

    public Task<ApiOperationResult<List<CompraDto>>> ObtenerComprasAsync(CancellationToken ct = default)
        => _api.GetListAsync<CompraDto>("api/compras", ct);

    public Task<ApiOperationResult<List<ProveedorDto>>> ObtenerProveedoresAsync(CancellationToken ct = default)
        => _api.GetListAsync<ProveedorDto>("api/proveedores", ct);

    public Task<ApiOperationResult<List<EmpleadoDto>>> ObtenerEmpleadosAsync(CancellationToken ct = default)
        => _api.GetListAsync<EmpleadoDto>("api/empleados", ct);
}
