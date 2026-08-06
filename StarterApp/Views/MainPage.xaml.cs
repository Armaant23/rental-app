using StarterApp.ViewModels;

namespace StarterApp.Views;

public partial class MainPage : ContentPage
{
    // gets the viewmodel
    public MainPage(MainViewModel viewModel)
    {
        InitializeComponent();

        BindingContext = viewModel;
    }
}