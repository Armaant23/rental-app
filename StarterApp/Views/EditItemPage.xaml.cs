using StarterApp.ViewModels;

namespace StarterApp.Views;

public partial class EditItemPage : ContentPage, IQueryAttributable
{
    private readonly EditItemViewModel _viewModel;

    // gets the viewmodel
    public EditItemPage(EditItemViewModel viewModel)
    {
        InitializeComponent();

        _viewModel = viewModel;
        BindingContext = _viewModel;
    }

    // loads the item from navigation
    public async void ApplyQueryAttributes(
        IDictionary<string, object> query)
    {
        if (query.TryGetValue("itemId", out var itemId))
        {
            await _viewModel.LoadItem((int)itemId);
        }
    }
}