using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public partial class AddItemViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly IAuthenticationService _authenticationService;
    private readonly INavigationService _navigationService;

    // item details
    public string TitleText { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string PriceText { get; set; } = "";
    public string LocationName { get; set; } = "";

    // gets the services
    public AddItemViewModel(
        IItemService itemService,
        IAuthenticationService authenticationService,
        INavigationService navigationService)
    {
        _itemService = itemService;
        _authenticationService = authenticationService;
        _navigationService = navigationService;

        Title = "Add Item";
    }

    // saves the item
    [RelayCommand]
    public async Task SaveItem()
    {
        ClearError();

        if (IsBusy)
        {
            return;
        }

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        // checks all fields
        if (string.IsNullOrWhiteSpace(TitleText) ||
            string.IsNullOrWhiteSpace(Description) ||
            string.IsNullOrWhiteSpace(Category) ||
            string.IsNullOrWhiteSpace(PriceText) ||
            string.IsNullOrWhiteSpace(LocationName))
        {
            SetError("Fill in all fields.");
            return;
        }

        // checks the price
        if (!decimal.TryParse(PriceText, out decimal price) || price <= 0)
        {
            SetError("Enter a valid price.");
            return;
        }

        // makes the item
        var item = new Item
        {
            Title = TitleText,
            Description = Description,
            Category = Category,
            PricePerDay = price,
            LocationName = LocationName,
            OwnerId = currentUser.Id
        };

        try
        {
            IsBusy = true;

            // saves the item
            await _itemService.AddItemAsync(item);

            // returns to the last page
            await _navigationService.NavigateBackAsync();
        }
        catch (Exception ex)
        {
            var message =
                ex.InnerException?.InnerException?.Message ??
                ex.InnerException?.Message ??
                ex.Message;

            SetError($"Item could not be saved: {message}");
        }
        finally
        {
            IsBusy = false;
        }
    }
}