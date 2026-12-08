using System.Collections.ObjectModel;
using System.Windows.Input;
using BonaoSells.AppAndroid.Models;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class DashboardViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;
    private readonly SessionService _sessionService;

    private int _totalProductos;
    private int _productosStockBajo;
    private int _totalClientes;
    private string _totalVentasTexto = "RD$ 0.00";
    private int _cantidadVentas;
    private int _comprasPendientes;

    public DashboardViewModel(BonaoSellsApiService apiService, SessionService sessionService)
    {
        _apiService = apiService;
        _sessionService = sessionService;
        RefreshCommand = new Command(async () => await CargarAsync());
    }

    public string Saludo => string.IsNullOrWhiteSpace(_sessionService.UsuarioActual?.NombreCompleto)
        ? "Bienvenido a BonaoSells"
        : $"Hola, {_sessionService.UsuarioActual.NombreCompleto}";

    public string CargoUsuario => _sessionService.UsuarioActual?.Cargo ?? "Equipo BonaoSells";

    public int TotalProductos { get => _totalProductos; set => SetProperty(ref _totalProductos, value); }
    public int ProductosStockBajo { get => _productosStockBajo; set => SetProperty(ref _productosStockBajo, value); }
    public int TotalClientes { get => _totalClientes; set => SetProperty(ref _totalClientes, value); }
    public string TotalVentasTexto { get => _totalVentasTexto; set => SetProperty(ref _totalVentasTexto, value); }
    public int CantidadVentas { get => _cantidadVentas; set => SetProperty(ref _cantidadVentas, value); }
    public int ComprasPendientes { get => _comprasPendientes; set => SetProperty(ref _comprasPendientes, value); }

    public ObservableCollection<VentaDisplayModel> VentasRecientes { get; } = [];
    public ICommand RefreshCommand { get; }

    public async Task CargarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            OnPropertyChanged(nameof(Saludo));
            OnPropertyChanged(nameof(CargoUsuario));

            var productosTask = _apiService.ObtenerProductosAsync();
            var clientesTask = _apiService.ObtenerClientesAsync();
            var ventasTask = _apiService.ObtenerVentasAsync();
            var comprasTask = _apiService.ObtenerComprasAsync();
            var pagosTask = _apiService.ObtenerMetodosPagoAsync();

            await Task.WhenAll(productosTask, clientesTask, ventasTask, comprasTask, pagosTask);

            var productosRes = await productosTask;
            var clientesRes = await clientesTask;
            var ventasRes = await ventasTask;
            var comprasRes = await comprasTask;
            var pagosRes = await pagosTask;

            if (!productosRes.Exito)
            {
                ErrorMessage = productosRes.MensajeError;
                return;
            }

            var productos = productosRes.Data ?? [];
            var clientes = clientesRes.Data ?? [];
            var ventas = ventasRes.Data ?? [];
            var compras = comprasRes.Data ?? [];
            var pagos = pagosRes.Data ?? [];

            TotalProductos = productos.Count;
            ProductosStockBajo = productos.Count(p => (p.Stock ?? 0) <= (p.PuntoReorden ?? 0));
            TotalClientes = clientes.Count;
            CantidadVentas = ventas.Count;
            TotalVentasTexto = $"RD$ {ventas.Sum(v => v.Total):N2}";
            ComprasPendientes = compras.Count(c => string.Equals(c.Estado, "Pendiente", StringComparison.OrdinalIgnoreCase));

            var clientesDict = clientes.ToDictionary(c => c.ClienteId, c => c.NombreCompleto ?? "Cliente");
            var pagosDict = pagos.ToDictionary(p => p.MetodoPagoId, p => p.Nombre);

            VentasRecientes.Clear();
            foreach (var v in ventas.OrderByDescending(x => x.Fecha).Take(5))
            {
                VentasRecientes.Add(new VentaDisplayModel
                {
                    Venta = v,
                    ClienteNombre = clientesDict.GetValueOrDefault(v.ClienteId, "Cliente"),
                    MetodoPagoNombre = v.MetodoPagoId.HasValue
                        ? pagosDict.GetValueOrDefault(v.MetodoPagoId.Value, "Otro")
                        : "N/A"
                });
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
