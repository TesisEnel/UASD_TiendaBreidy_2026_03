using BonaoSells.AppAndroid.ViewModels;

namespace BonaoSells.AppAndroid.Views;

public partial class LoginPage : ContentPage
{
    public LoginPage(LoginViewModel viewModel)
    {
        InitializeComponent();
        BindingContext = viewModel;
        viewModel.LoginExitoso += OnLoginExitoso;
    }

    private async void OnLoginExitoso()
    {
        await Shell.Current.GoToAsync("//main/dashboard");
    }
}
