using StarterApp.ViewModels;

namespace StarterApp.Views;

public partial class RentalsPage : ContentPage
{
    private readonly RentalsViewModel _viewModel;

    // gets the viewmodel
    public RentalsPage(RentalsViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // loads rentals when the page opens
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadRentals();
    }
}