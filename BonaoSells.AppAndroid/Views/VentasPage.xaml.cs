using BonaoSells.AppAndroid.ViewModels;

namespace BonaoSells.AppAndroid.Views;

public partial class VentasPage : ContentPage
{
    private readonly VentasViewModel _viewModel;

    public VentasPage(VentasViewModel viewModel)
    {
        InitializeComponent();
        _viewModel = viewModel;
        BindingContext = viewModel;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await _viewModel.CargarAsync();
    }
}
