using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public partial class AddItemViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly IAuthenticationService _authenticationService;

    // item details
    public string TitleText { get; set; } = "";
    public string Description { get; set; } = "";
    public string Category { get; set; } = "";
    public string PriceText { get; set; } = "";
    public string LocationName { get; set; } = "";

    // gets the services
    public AddItemViewModel(
        IItemService itemService,
        IAuthenticationService authenticationService)
    {
        _itemService = itemService;
        _authenticationService = authenticationService;

        Title = "Add Item";
    }

    // saves the item
    [RelayCommand]
    public async Task SaveItem()
    {
        // clears the old error
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // stops if there is no user
        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        // checks all the boxes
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

        // saves the item
        await _itemService.AddItemAsync(item);
    }
}