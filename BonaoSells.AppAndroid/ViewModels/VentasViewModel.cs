using System.Collections.ObjectModel;
using System.Windows.Input;
using BonaoSells.AppAndroid.Models;
using BonaoSells.AppAndroid.Services;
using BonaoSells.Application.DTOs;

namespace BonaoSells.AppAndroid.ViewModels;

public class VentasViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;
    private readonly SessionService _sessionService;

    private bool _mostrarFormulario;
    private ClienteDto? _clienteSeleccionado;
    private ProductoDto? _productoSeleccionado;
    private MetodoPagoDto? _metodoPagoSeleccionado;
    private int _cantidad = 1;
    private string _comprobanteFiscal = string.Empty;
    private string? _mensajeExito;

    public VentasViewModel(BonaoSellsApiService apiService, SessionService sessionService)
    {
        _apiService = apiService;
        _sessionService = sessionService;

        RefreshCommand = new Command(async () => await CargarAsync());
        ToggleFormularioCommand = new Command(() =>
        {
            MostrarFormulario = !MostrarFormulario;
            MensajeExito = null;
            ErrorMessage = null;
        });
        RegistrarVentaCommand = new Command(async () => await RegistrarVentaAsync(), () => !IsBusy);
    }

    public ObservableCollection<VentaDisplayModel> Ventas { get; } = [];
    public ObservableCollection<ClienteDto> ClientesDisponibles { get; } = [];
    public ObservableCollection<ProductoDto> ProductosDisponibles { get; } = [];
    public ObservableCollection<MetodoPagoDto> MetodosPagoDisponibles { get; } = [];

    public bool MostrarFormulario
    {
        get => _mostrarFormulario;
        set => SetProperty(ref _mostrarFormulario, value);
    }

    public ClienteDto? ClienteSeleccionado
    {
        get => _clienteSeleccionado;
        set => SetProperty(ref _clienteSeleccionado, value);
    }

    public ProductoDto? ProductoSeleccionado
    {
        get => _productoSeleccionado;
        set
        {
            if (SetProperty(ref _productoSeleccionado, value))
                NotificarCalculo();
        }
    }

    public MetodoPagoDto? MetodoPagoSeleccionado
    {
        get => _metodoPagoSeleccionado;
        set => SetProperty(ref _metodoPagoSeleccionado, value);
    }

    public int Cantidad
    {
        get => _cantidad;
        set
        {
            var valid = value < 1 ? 1 : value;
            if (SetProperty(ref _cantidad, valid))
                NotificarCalculo();
        }
    }

    public string ComprobanteFiscal
    {
        get => _comprobanteFiscal;
        set => SetProperty(ref _comprobanteFiscal, value);
    }

    public string? MensajeExito
    {
        get => _mensajeExito;
        set
        {
            if (SetProperty(ref _mensajeExito, value))
                OnPropertyChanged(nameof(HasSuccess));
        }
    }

    public bool HasSuccess => !string.IsNullOrWhiteSpace(MensajeExito);

    public string ResumenCalculo
    {
        get
        {
            if (ProductoSeleccionado == null)
                return "Selecciona un producto para calcular el total.";

            var tasa = ProductoSeleccionado.Itbis is > 0 and <= 1 ? ProductoSeleccionado.Itbis.Value : 0.18m;
            var subtotal = ProductoSeleccionado.Precio * Cantidad;
            var itbis = Math.Round(subtotal * tasa, 2);
            var total = subtotal + itbis;
            return $"Subtotal: RD$ {subtotal:N2}  •  ITBIS: RD$ {itbis:N2}  •  Total: RD$ {total:N2}";
        }
    }

    public ICommand RefreshCommand { get; }
    public ICommand ToggleFormularioCommand { get; }
    public ICommand RegistrarVentaCommand { get; }

    private void NotificarCalculo() => OnPropertyChanged(nameof(ResumenCalculo));

    public async Task CargarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var ventasTask = _apiService.ObtenerVentasAsync();
            var clientesTask = _apiService.ObtenerClientesAsync();
            var productosTask = _apiService.ObtenerProductosAsync();
            var pagosTask = _apiService.ObtenerMetodosPagoAsync();

            await Task.WhenAll(ventasTask, clientesTask, productosTask, pagosTask);

            var ventasRes = await ventasTask;
            if (!ventasRes.Exito)
            {
                ErrorMessage = ventasRes.MensajeError;
                return;
            }

            var clientes = (await clientesTask).Data ?? [];
            var productos = (await productosTask).Data ?? [];
            var pagos = (await pagosTask).Data ?? [];

            ClientesDisponibles.Clear();
            foreach (var c in clientes) ClientesDisponibles.Add(c);
            ClienteSeleccionado ??= ClientesDisponibles.FirstOrDefault();

            ProductosDisponibles.Clear();
            foreach (var p in productos.Where(x => (x.Stock ?? 0) > 0)) ProductosDisponibles.Add(p);
            ProductoSeleccionado ??= ProductosDisponibles.FirstOrDefault();

            MetodosPagoDisponibles.Clear();
            foreach (var m in pagos) MetodosPagoDisponibles.Add(m);
            MetodoPagoSeleccionado ??= MetodosPagoDisponibles.FirstOrDefault();

            var cliDict = clientes.ToDictionary(c => c.ClienteId, c => c.NombreCompleto ?? "Cliente");
            var pagDict = pagos.ToDictionary(p => p.MetodoPagoId, p => p.Nombre);

            Ventas.Clear();
            foreach (var v in (ventasRes.Data ?? []).OrderByDescending(x => x.Fecha))
            {
                Ventas.Add(new VentaDisplayModel
                {
                    Venta = v,
                    ClienteNombre = cliDict.GetValueOrDefault(v.ClienteId, "Cliente"),
                    MetodoPagoNombre = v.MetodoPagoId.HasValue
                        ? pagDict.GetValueOrDefault(v.MetodoPagoId.Value, "Otro")
                        : "N/A"
                });
            }

            NotificarCalculo();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private async Task RegistrarVentaAsync()
    {
        if (IsBusy) return;

        ErrorMessage = null;
        MensajeExito = null;

        if (ClienteSeleccionado == null || ProductoSeleccionado == null || MetodoPagoSeleccionado == null)
        {
            ErrorMessage = "Selecciona cliente, producto y método de pago.";
            return;
        }

        if (Cantidad > (ProductoSeleccionado.Stock ?? 0))
        {
            ErrorMessage = $"Stock insuficiente. Disponible: {ProductoSeleccionado.Stock ?? 0}.";
            return;
        }

        try
        {
            IsBusy = true;
            ((Command)RegistrarVentaCommand).ChangeCanExecute();

            var empleadoId = _sessionService.UsuarioActual?.Usuario?.EmpleadoId ?? 2;
            var tasa = ProductoSeleccionado.Itbis is > 0 and <= 1 ? ProductoSeleccionado.Itbis.Value : 0.18m;
            var subtotal = ProductoSeleccionado.Precio * Cantidad;
            var itbis = Math.Round(subtotal * tasa, 2);
            var total = subtotal + itbis;

            var nuevaVenta = new VentaDto
            {
                ClienteId = ClienteSeleccionado.ClienteId,
                EmpleadoId = empleadoId,
                Fecha = DateTime.Now,
                Subtotal = subtotal,
                Itbis = itbis,
                Total = total,
                ComprobanteFiscal = string.IsNullOrWhiteSpace(ComprobanteFiscal)
                    ? $"B02{DateTime.Now:HHmmss}"
                    : ComprobanteFiscal.Trim(),
                MetodoPagoId = MetodoPagoSeleccionado.MetodoPagoId
            };

            var ventaCreada = await _apiService.CrearVentaAsync(nuevaVenta);
            if (!ventaCreada.Exito || ventaCreada.Data == null)
            {
                ErrorMessage = ventaCreada.MensajeError ?? "No se pudo registrar la venta.";
                return;
            }

            var detalle = new VentaDetalleDto
            {
                VentaId = ventaCreada.Data.VentaId,
                ProductoId = ProductoSeleccionado.ProductoId,
                Cantidad = Cantidad,
                Precio = ProductoSeleccionado.Precio,
                Costo = ProductoSeleccionado.Costo,
                Itbis = itbis
            };

            var detalleRes = await _apiService.CrearVentaDetalleAsync(detalle);
            if (!detalleRes.Exito)
            {
                ErrorMessage = detalleRes.MensajeError ?? "Venta creada, pero falló el registro del detalle.";
                return;
            }

            ComprobanteFiscal = string.Empty;
            Cantidad = 1;
            MostrarFormulario = false;
            MensajeExito = $"Venta #{ventaCreada.Data.VentaId} registrada por RD$ {total:N2}.";
        }
        finally
        {
            IsBusy = false;
            ((Command)RegistrarVentaCommand).ChangeCanExecute();
        }

        await CargarAsync();
    }
}
