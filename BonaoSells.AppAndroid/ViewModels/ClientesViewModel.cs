using System.Collections.ObjectModel;
using System.Windows.Input;
using BonaoSells.AppAndroid.Models;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class ClientesViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;
    private List<ClienteDisplayModel> _todos = [];
    private string _filtroTexto = string.Empty;

    public ClientesViewModel(BonaoSellsApiService apiService)
    {
        _apiService = apiService;
        RefreshCommand = new Command(async () => await CargarAsync());
    }

    public string FiltroTexto
    {
        get => _filtroTexto;
        set
        {
            if (SetProperty(ref _filtroTexto, value))
                AplicarFiltro();
        }
    }

    public ObservableCollection<ClienteDisplayModel> Clientes { get; } = [];
    public ICommand RefreshCommand { get; }

    public async Task CargarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var clientesTask = _apiService.ObtenerClientesAsync();
            var ciudadesTask = _apiService.ObtenerCiudadesAsync();
            await Task.WhenAll(clientesTask, ciudadesTask);

            var clientesRes = await clientesTask;
            if (!clientesRes.Exito)
            {
                ErrorMessage = clientesRes.MensajeError;
                return;
            }

            var ciudades = (await ciudadesTask).Data?.ToDictionary(c => c.CiudadId, c => c.Nombre) ?? [];

            _todos = (clientesRes.Data ?? [])
                .OrderBy(c => c.NombreCompleto)
                .Select(c => new ClienteDisplayModel
                {
                    Cliente = c,
                    CiudadNombre = c.CiudadId.HasValue
                        ? ciudades.GetValueOrDefault(c.CiudadId.Value, "Sin ciudad")
                        : "Sin ciudad"
                })
                .ToList();

            AplicarFiltro();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AplicarFiltro()
    {
        IEnumerable<ClienteDisplayModel> query = _todos;
        if (!string.IsNullOrWhiteSpace(FiltroTexto))
        {
            var term = FiltroTexto.Trim().ToLowerInvariant();
            query = query.Where(c =>
                c.NombreCompleto.ToLowerInvariant().Contains(term) ||
                c.Documento.ToLowerInvariant().Contains(term) ||
                c.CiudadNombre.ToLowerInvariant().Contains(term));
        }

        Clientes.Clear();
        foreach (var item in query)
            Clientes.Add(item);
    }
}
