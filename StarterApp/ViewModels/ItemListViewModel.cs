using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;
using StarterApp.Views;

namespace StarterApp.ViewModels;

public partial class ItemListViewModel : BaseViewModel
{
    private readonly IItemService _itemService;
    private readonly INavigationService _navigationService;

    // stores the items
    public ObservableCollection<Item> Items { get; set; } = new();

    // gets the services
    public ItemListViewModel(
        IItemService itemService,
        INavigationService navigationService)
    {
        _itemService = itemService;
        _navigationService = navigationService;

        Title = "Items";
    }

    // loads the items
    public async Task LoadItems()
    {
        ClearError();
        Items.Clear();

        var itemList = await _itemService.GetItemsAsync();

        foreach (var item in itemList)
        {
            Items.Add(item);
        }
    }

    // opens the selected item
    [RelayCommand]
    public async Task OpenItem(Item item)
    {
        if (item == null)
        {
            SetError("Item could not be opened.");
            return;
        }

        var details = new Dictionary<string, object>
        {
            { "itemId", item.Id }
        };

        await _navigationService.NavigateToAsync(
            nameof(ItemDetailPage),
            details);
    }
}