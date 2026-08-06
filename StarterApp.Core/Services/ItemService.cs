using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Services;

public class ItemService : IItemService
{
    private readonly IRepository<Item> _itemRepository;

    // gets the repository
    public ItemService(IRepository<Item> itemRepository)
    {
        _itemRepository = itemRepository;
    }

    // gets all items
    public async Task<List<Item>> GetItemsAsync()
    {
        return await _itemRepository.GetAllAsync();
    }

    // gets one item
    public async Task<Item?> GetItemByIdAsync(int id)
    {
        return await _itemRepository.GetByIdAsync(id);
    }

    // saves an item
    public async Task AddItemAsync(Item item)
    {
        await _itemRepository.AddAsync(item);
    }

    // deletes an item
    public async Task<bool> DeleteItemAsync(int id, int userId)
    {
        // gets the saved item
        var item = await _itemRepository.GetByIdAsync(id);

        // stops if the item is missing
        if (item == null)
        {
            return false;
        }

        // checks the owner
        if (item.OwnerId != userId)
        {
            return false;
        }

        await _itemRepository.DeleteAsync(id);

        return true;
    }

    // updates an item
    public async Task<bool> UpdateItemAsync(Item item, int userId)
    {
        // gets the saved item
        var savedItem = await _itemRepository.GetByIdAsync(item.Id);

        // stops if the item is missing
        if (savedItem == null)
        {
            return false;
        }

        // checks the owner
        if (savedItem.OwnerId != userId)
        {
            return false;
        }

        // changes the item details
        savedItem.Title = item.Title;
        savedItem.Description = item.Description;
        savedItem.Category = item.Category;
        savedItem.PricePerDay = item.PricePerDay;

        await _itemRepository.UpdateAsync(savedItem);

        return true;
    }
}