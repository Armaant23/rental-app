using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public partial class ItemDetailViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly IRentalService _rentalService;
    private readonly IAuthenticationService _authenticationService;

    private Item? _itemData;

    public Item? ItemData
    {
        get => _itemData;
        set => SetProperty(ref _itemData, value);
    }

    // gets the services
    public ItemDetailViewModel(
        IItemService itemService,
        IRentalService rentalService,
        IAuthenticationService authenticationService)
    {
        _itemService = itemService;
        _rentalService = rentalService;
        _authenticationService = authenticationService;

        Title = "Item Details";
    }

    // loads the item
    public async Task LoadItem(int itemId)
    {
        ClearError();

        ItemData = await _itemService.GetItemByIdAsync(itemId);

        if (ItemData == null)
        {
            SetError("Item not found.");
        }
    }

    // requests the item
    [RelayCommand]
    public async Task RequestRental()
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // checks the user and item
        if (currentUser == null || ItemData == null)
        {
            SetError("Rental could not be requested.");
            return;
        }

        // stops the owner renting their own item
        if (ItemData.OwnerId == currentUser.Id)
        {
            SetError("You cannot rent your own item.");
            return;
        }

        // checks for another request
        var alreadyRequested = await _rentalService.HasExistingRequestAsync(
            ItemData.Id,
            currentUser.Id);

        if (alreadyRequested)
        {
            SetError("You already requested this item.");
            return;
        }

        // makes a one day rental
        var startDate = DateTime.UtcNow;
        var endDate = startDate.AddDays(1);

        // makes the rental
        var rental = new Rental
        {
            ItemId = ItemData.Id,
            OwnerId = ItemData.OwnerId,
            BorrowerId = currentUser.Id,
            StartDate = startDate,
            EndDate = endDate,
            TotalPrice = ItemData.PricePerDay,
            Status = "Requested"
        };

        // saves the rental
        await _rentalService.AddRentalRequestAsync(rental);
    }

    // deletes the item
    [RelayCommand]
    public async Task DeleteItem()
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // checks the user and item
        if (currentUser == null || ItemData == null)
        {
            SetError("Item could not be deleted.");
            return;
        }

        // deletes the item
        var itemDeleted = await _itemService.DeleteItemAsync(
            ItemData.Id,
            currentUser.Id);

        // shows an error if the user is not the owner
        if (!itemDeleted)
        {
            SetError("Only the owner can delete this item.");
        }
    }
}