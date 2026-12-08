using BonaoSells.AppAndroid.ViewModels;

namespace BonaoSells.AppAndroid.Views;

public partial class ConfiguracionPage : ContentPage
{
    public ConfiguracionPage(ConfiguracionViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.SesionCerrada += OnSesionCerrada;
    }

    private async void OnSesionCerrada()
    {
        await Shell.Current.GoToAsync("//login");
    }
}
