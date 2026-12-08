using System.Windows.Input;
using BonaoSells.AppAndroid.Services;

namespace BonaoSells.AppAndroid.ViewModels;

public class LoginViewModel : BaseViewModel
{
    private readonly BonaoSellsApiService _apiService;
    private readonly SessionService _sessionService;
    private readonly ApiSettingsService _settingsService;

    private string _usuarioOCorreo = string.Empty;
    private string _contrasena = string.Empty;
    private string _apiBaseUrl;
    private bool _mostrarConfiguracionApi;

    public LoginViewModel(
        BonaoSellsApiService apiService,
        SessionService sessionService,
        ApiSettingsService settingsService)
    {
        _apiService = apiService;
        _sessionService = sessionService;
        _settingsService = settingsService;
        _apiBaseUrl = _settingsService.BaseUrl;

        LoginCommand = new Command(async () => await IniciarSesionAsync(), () => !IsBusy);
        ToggleApiConfigCommand = new Command(() => MostrarConfiguracionApi = !MostrarConfiguracionApi);
        GuardarUrlCommand = new Command(GuardarUrlApi);
    }

    public string UsuarioOCorreo
    {
        get => _usuarioOCorreo;
        set => SetProperty(ref _usuarioOCorreo, value);
    }

    public string Contrasena
    {
        get => _contrasena;
        set => SetProperty(ref _contrasena, value);
    }

    public string ApiBaseUrl
    {
        get => _apiBaseUrl;
        set => SetProperty(ref _apiBaseUrl, value);
    }

    public bool MostrarConfiguracionApi
    {
        get => _mostrarConfiguracionApi;
        set => SetProperty(ref _mostrarConfiguracionApi, value);
    }

    public ICommand LoginCommand { get; }
    public ICommand ToggleApiConfigCommand { get; }
    public ICommand GuardarUrlCommand { get; }

    public event Action? LoginExitoso;

    private void GuardarUrlApi()
    {
        _settingsService.BaseUrl = ApiBaseUrl;
        ApiBaseUrl = _settingsService.BaseUrl;
        ErrorMessage = null;
    }

    private async Task IniciarSesionAsync()
    {
        if (IsBusy) return;

        ErrorMessage = null;
        if (string.IsNullOrWhiteSpace(UsuarioOCorreo) || string.IsNullOrWhiteSpace(Contrasena))
        {
            ErrorMessage = "Ingresa tu usuario o correo electrónico y tu contraseña.";
            return;
        }

        try
        {
            IsBusy = true;
            ((Command)LoginCommand).ChangeCanExecute();
            _settingsService.BaseUrl = ApiBaseUrl;

            var resultado = await _apiService.LoginAsync(UsuarioOCorreo, Contrasena);
            if (!resultado.Exito || resultado.Data is not { Exito: true })
            {
                ErrorMessage = resultado.Data?.MensajeError
                    ?? resultado.MensajeError
                    ?? "Credenciales inválidas.";
                return;
            }

            _sessionService.IniciarSesion(resultado.Data);
            Contrasena = string.Empty;
            LoginExitoso?.Invoke();
        }
        finally
        {
            IsBusy = false;
            ((Command)LoginCommand).ChangeCanExecute();
        }
    }
}
