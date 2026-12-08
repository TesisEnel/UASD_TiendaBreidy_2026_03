using BonaoSells.AppAndroid.Services;
using BonaoSells.AppAndroid.ViewModels;
using BonaoSells.AppAndroid.Views;
using Microsoft.Extensions.Logging;

namespace BonaoSells.AppAndroid;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();
        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                // Las fuentes personalizadas pueden agregarse aquí cuando se incluyan en Resources/Fonts
            });

#if DEBUG
        builder.Logging.AddDebug();
#endif

        // Servicios de infraestructura HTTP y sesión
        builder.Services.AddSingleton<ApiSettingsService>();
        builder.Services.AddSingleton<SessionService>();
        builder.Services.AddSingleton(_ => new HttpClient
        {
            Timeout = TimeSpan.FromSeconds(25)
        });
        builder.Services.AddSingleton<ApiClientService>();
        builder.Services.AddSingleton<BonaoSellsApiService>();

        // ViewModels
        builder.Services.AddTransient<LoginViewModel>();
        builder.Services.AddTransient<DashboardViewModel>();
        builder.Services.AddTransient<ProductosViewModel>();
        builder.Services.AddTransient<VentasViewModel>();
        builder.Services.AddTransient<ClientesViewModel>();
        builder.Services.AddTransient<ComprasViewModel>();
        builder.Services.AddTransient<ConfiguracionViewModel>();

        // Vistas XAML
        builder.Services.AddTransient<LoginPage>();
        builder.Services.AddTransient<DashboardPage>();
        builder.Services.AddTransient<ProductosPage>();
        builder.Services.AddTransient<VentasPage>();
        builder.Services.AddTransient<ClientesPage>();
        builder.Services.AddTransient<ComprasPage>();
        builder.Services.AddTransient<ConfiguracionPage>();

        return builder.Build();
    }
}
