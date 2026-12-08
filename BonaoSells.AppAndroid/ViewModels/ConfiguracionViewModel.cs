using System.Windows.Input;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class ConfiguracionViewModel : BaseViewModel
{
    private readonly ApiSettingsService _settingsService;
    private readonly BonaoSellsApiService _apiService;
    private readonly SessionService _sessionService;

    private string _apiBaseUrl;
    private string? _estadoConexion;

    public ConfiguracionViewModel(
        ApiSettingsService settingsService,
        BonaoSellsApiService apiService,
        SessionService sessionService)
    {
        _settingsService = settingsService;
        _apiService = apiService;
        _sessionService = sessionService;
        _apiBaseUrl = _settingsService.BaseUrl;

        GuardarYProbarCommand = new Command(async () => await GuardarYProbarAsync());
        RestablecerEmuladorCommand = new Command(() =>
        {
            ApiBaseUrl = ApiSettingsService.DefaultEmulatorUrl;
            _settingsService.BaseUrl = ApiBaseUrl;
            EstadoConexion = "URL restablecida al emulador Android (10.0.2.2:5011).";
        });
        CerrarSesionCommand = new Command(() =>
        {
            _sessionService.CerrarSesion();
            SesionCerrada?.Invoke();
        });
    }

    public string UsuarioNombre => _sessionService.UsuarioActual?.NombreCompleto ?? "Usuario";
    public string UsuarioCargo => _sessionService.UsuarioActual?.Cargo ?? "BonaoSells";
    public string UsuarioEmail => _sessionService.UsuarioActual?.Email ?? "";

    public string ApiBaseUrl
    {
        get => _apiBaseUrl;
        set => SetProperty(ref _apiBaseUrl, value);
    }

    public string? EstadoConexion
    {
        get => _estadoConexion;
        set => SetProperty(ref _estadoConexion, value);
    }

    public ICommand GuardarYProbarCommand { get; }
    public ICommand RestablecerEmuladorCommand { get; }
    public ICommand CerrarSesionCommand { get; }

    public event Action? SesionCerrada;

    private async Task GuardarYProbarAsync()
    {
        if (IsBusy) return;

        try
        {
            IsBusy = true;
            ErrorMessage = null;
            _settingsService.BaseUrl = ApiBaseUrl;
            ApiBaseUrl = _settingsService.BaseUrl;

            var res = await _apiService.ObtenerCategoriasAsync();
            EstadoConexion = res.Exito
                ? $"Conexión exitosa ({res.Data?.Count ?? 0} categorías recibidas)."
                : res.MensajeError;
        }
        finally
        {
            IsBusy = false;
        }
    }
}
