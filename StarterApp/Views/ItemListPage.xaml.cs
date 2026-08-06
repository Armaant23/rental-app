using StarterApp.ViewModels;

namespace StarterApp.Views;

public partial class ItemListPage : ContentPage
{
    private readonly ItemListViewModel _viewModel;

    // gets the viewmodel
    public ItemListPage(ItemListViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // loads items when the page opens
    protected override async void OnAppearing()
    {
        base.OnAppearing();

        await _viewModel.LoadItems();
    }
}