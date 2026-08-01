using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;
using static Android.Util.EventLogTags;

namespace StarterApp.ViewModels;

public partial class EditItemViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly IAuthenticationService _authenticationService;

    private Item? _item;

    // item title
    [ObservableProperty]
    private string titleText = "";

    // item description
    [ObservableProperty]
    private string description = "";

    // item category
    [ObservableProperty]
    private string category = "";

    // item price
    [ObservableProperty]
    private string priceText = "";

    // gets the services
    public EditItemViewModel(
        IItemService itemService,
        IAuthenticationService authenticationService)
    {
        _itemService = itemService;
        _authenticationService = authenticationService;

        Title = "Edit Item";
    }

    // loads the item
    public async Task LoadItem(int itemId)
    {
        ClearError();

        _item = await _itemService.GetItemByIdAsync(itemId);

        if (_item == null)
        {
            SetError("Item not found.");
            return;
        }

        TitleText = _item.Title;
        Description = _item.Description;
        Category = _item.Category;
        PriceText = _item.PricePerDay.ToString();
    }

    // saves the changes
    [RelayCommand]
    public async Task SaveChanges()
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // checks the user and item
        if (currentUser == null || _item == null)
        {
            SetError("Item could not be saved.");
            return;
        }

        // checks the boxes
        if (string.IsNullOrWhiteSpace(TitleText) ||
            string.IsNullOrWhiteSpace(Description) ||
            string.IsNullOrWhiteSpace(Category) ||
            string.IsNullOrWhiteSpace(PriceText))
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

        // changes the item
        _item.Title = TitleText;
        _item.Description = Description;
        _item.Category = Category;
        _item.PricePerDay = price;

        // saves the item
        var itemUpdated = await _itemService.UpdateItemAsync(
            _item,
            currentUser.Id);

        // shows an error if the user is not the owner
        if (!itemUpdated)
        {
            SetError("Only the owner can edit this item.");
        }
    }
}