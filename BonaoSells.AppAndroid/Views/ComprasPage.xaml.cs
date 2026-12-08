using BonaoSells.AppAndroid.ViewModels;

namespace BonaoSells.AppAndroid.Views;

public partial class ComprasPage : ContentPage
{
    private readonly ComprasViewModel _viewModel;

    public ComprasPage(ComprasViewModel viewModel)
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
