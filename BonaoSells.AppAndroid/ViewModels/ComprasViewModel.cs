using System.Collections.ObjectModel;
using System.Windows.Input;
using BonaoSells.AppAndroid.Models;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class ComprasViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;

    public ComprasViewModel(BonaoSellsApiService apiService)
    {
        _apiService = apiService;
        RefreshCommand = new Command(async () => await CargarAsync());
    }

    public ObservableCollection<CompraDisplayModel> Compras { get; } = [];
    public ICommand RefreshCommand { get; }

    public async Task CargarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;

            var comprasTask = _apiService.ObtenerComprasAsync();
            var proveedoresTask = _apiService.ObtenerProveedoresAsync();
            await Task.WhenAll(comprasTask, proveedoresTask);

            var comprasRes = await comprasTask;
            if (!comprasRes.Exito)
            {
                ErrorMessage = comprasRes.MensajeError;
                return;
            }

            var proveedores = (await proveedoresTask).Data?.ToDictionary(p => p.ProveedorId, p => p.NombreEmpresa ?? "Proveedor") ?? [];

            Compras.Clear();
            foreach (var c in (comprasRes.Data ?? []).OrderByDescending(x => x.Fecha))
            {
                Compras.Add(new CompraDisplayModel
                {
                    Compra = c,
                    ProveedorNombre = proveedores.GetValueOrDefault(c.ProveedorId, "Proveedor")
                });
            }
        }
        finally
        {
            IsBusy = false;
        }
    }
}
