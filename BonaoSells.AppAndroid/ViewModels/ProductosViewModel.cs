using System.Collections.ObjectModel;
using System.Windows.Input;
using BonaoSells.AppAndroid.Models;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class ProductosViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;
    private List<ProductoDisplayModel> _todos = [];
    private string _filtroTexto = string.Empty;
    private bool _soloStockBajo;

    public ProductosViewModel(BonaoSellsApiService apiService)
    {
        _apiService = apiService;
        RefreshCommand = new Command(async () => await CargarAsync());
        ToggleStockBajoCommand = new Command(() =>
        {
            SoloStockBajo = !SoloStockBajo;
            AplicarFiltros();
        });
    }

    public string FiltroTexto
    {
        get => _filtroTexto;
        set
        {
            if (SetProperty(ref _filtroTexto, value))
                AplicarFiltros();
        }
    }

    public bool SoloStockBajo
    {
        get => _soloStockBajo;
        set => SetProperty(ref _soloStockBajo, value);
    }

    public ObservableCollection<ProductoDisplayModel> Productos { get; } = [];
    public ICommand RefreshCommand { get; }
    public ICommand ToggleStockBajoCommand { get; }

    public async Task CargarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var productosTask = _apiService.ObtenerProductosAsync();
            var categoriasTask = _apiService.ObtenerCategoriasAsync();
            var marcasTask = _apiService.ObtenerMarcasAsync();

            await Task.WhenAll(productosTask, categoriasTask, marcasTask);

            var prodRes = await productosTask;
            if (!prodRes.Exito)
            {
                ErrorMessage = prodRes.MensajeError;
                return;
            }

            var categorias = (await categoriasTask).Data?.ToDictionary(c => c.CategoriaId, c => c.Nombre ?? "General") ?? [];
            var marcas = (await marcasTask).Data?.ToDictionary(m => m.MarcaId, m => m.Nombre ?? "Sin marca") ?? [];

            _todos = (prodRes.Data ?? [])
                .OrderBy(p => p.Nombre)
                .Select(p => new ProductoDisplayModel
                {
                    Producto = p,
                    CategoriaNombre = categorias.GetValueOrDefault(p.CategoriaId, "General"),
                    MarcaNombre = marcas.GetValueOrDefault(p.MarcaId, "Sin marca")
                })
                .ToList();

            AplicarFiltros();
        }
        finally
        {
            IsBusy = false;
        }
    }

    private void AplicarFiltros()
    {
        IEnumerable<ProductoDisplayModel> query = _todos;

        if (SoloStockBajo)
            query = query.Where(p => p.StockBajo);

        if (!string.IsNullOrWhiteSpace(FiltroTexto))
        {
            var term = FiltroTexto.Trim().ToLowerInvariant();
            query = query.Where(p =>
                p.Nombre.ToLowerInvariant().Contains(term) ||
                p.Sku.ToLowerInvariant().Contains(term) ||
                p.CategoriaNombre.ToLowerInvariant().Contains(term) ||
                p.MarcaNombre.ToLowerInvariant().Contains(term));
        }

        Productos.Clear();
        foreach (var item in query)
            Productos.Add(item);
    }
}
