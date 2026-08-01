using StarterApp.Database.Models;

namespace StarterApp.Services;

public interface IItemService
{
    // gets all items
    Task<List<Item>> GetItemsAsync();

    // gets one item
    Task<Item?> GetItemByIdAsync(int id);

    // saves an item
    Task AddItemAsync(Item item);

    // deletes an item
    Task<bool> DeleteItemAsync(int id, int userId);

    // updates an item
    Task<bool> UpdateItemAsync(Item item, int userId);
}