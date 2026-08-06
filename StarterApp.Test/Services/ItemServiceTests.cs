using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.Test.Services;

public class ItemServiceTests
{
    [Fact]
    public async Task GetItemsAsync_ReturnsAllItems()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Drill"
        });

        repository.Items.Add(new Item
        {
            Id = 2,
            OwnerId = 20,
            Title = "Tent"
        });

        var service = new ItemService(repository);

        // act
        var result = await service.GetItemsAsync();

        // assert
        Assert.Equal(2, result.Count);
    }

    [Fact]
    public async Task GetItemByIdAsync_ReturnsCorrectItem()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Drill"
        });

        repository.Items.Add(new Item
        {
            Id = 2,
            OwnerId = 20,
            Title = "Tent"
        });

        var service = new ItemService(repository);

        // act
        var result = await service.GetItemByIdAsync(2);

        // assert
        Assert.NotNull(result);
        Assert.Equal("Tent", result.Title);
    }

    [Fact]
    public async Task AddItemAsync_AddsItemToRepository()
    {
        // arrange
        var repository = new FakeItemRepository();
        var service = new ItemService(repository);

        var item = new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Drill"
        };

        // act
        await service.AddItemAsync(item);

        // assert
        Assert.Single(repository.Items);
        Assert.Equal("Drill", repository.Items[0].Title);
    }

    [Fact]
    public async Task DeleteItemAsync_OwnerDeletesItem_ReturnsTrue()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Drill"
        });

        var service = new ItemService(repository);

        // act
        var result = await service.DeleteItemAsync(1, 10);

        // assert
        Assert.True(result);
        Assert.Empty(repository.Items);
    }

    [Fact]
    public async Task DeleteItemAsync_NonOwnerCannotDelete_ReturnsFalse()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Drill"
        });

        var service = new ItemService(repository);

        // act
        var result = await service.DeleteItemAsync(1, 20);

        // assert
        Assert.False(result);
        Assert.Single(repository.Items);
    }

    [Fact]
    public async Task DeleteItemAsync_MissingItem_ReturnsFalse()
    {
        // arrange
        var repository = new FakeItemRepository();
        var service = new ItemService(repository);

        // act
        var result = await service.DeleteItemAsync(99, 10);

        // assert
        Assert.False(result);
    }

    [Fact]
    public async Task UpdateItemAsync_OwnerUpdatesItem_ReturnsTrue()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Old Drill",
            Description = "Old description",
            Category = "Old category",
            PricePerDay = 5
        });

        var service = new ItemService(repository);

        var updatedItem = new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "New Drill",
            Description = "New description",
            Category = "Tools",
            PricePerDay = 15
        };

        // act
        var result = await service.UpdateItemAsync(updatedItem, 10);

        // assert
        Assert.True(result);
        Assert.Equal("New Drill", repository.Items[0].Title);
        Assert.Equal("New description", repository.Items[0].Description);
        Assert.Equal("Tools", repository.Items[0].Category);
        Assert.Equal(15, repository.Items[0].PricePerDay);
    }

    [Fact]
    public async Task UpdateItemAsync_NonOwnerCannotUpdate_ReturnsFalse()
    {
        // arrange
        var repository = new FakeItemRepository();

        repository.Items.Add(new Item
        {
            Id = 1,
            OwnerId = 10,
            Title = "Original Drill",
            Description = "Original description",
            Category = "Tools",
            PricePerDay = 5
        });

        var service = new ItemService(repository);

        var updatedItem = new Item
        {
            Id = 1,
            OwnerId = 20,
            Title = "Changed Drill",
            Description = "Changed description",
            Category = "Other",
            PricePerDay = 20
        };

        // act
        var result = await service.UpdateItemAsync(updatedItem, 20);

        // assert
        Assert.False(result);
        Assert.Equal("Original Drill", repository.Items[0].Title);
        Assert.Equal(5, repository.Items[0].PricePerDay);
    }

    [Fact]
    public async Task UpdateItemAsync_MissingItem_ReturnsFalse()
    {
        // arrange
        var repository = new FakeItemRepository();
        var service = new ItemService(repository);

        var item = new Item
        {
            Id = 99,
            OwnerId = 10,
            Title = "Missing Item"
        };

        // act
        var result = await service.UpdateItemAsync(item, 10);

        // assert
        Assert.False(result);
    }

    private class FakeItemRepository : IRepository<Item>
    {
        public List<Item> Items { get; } = new();

        public Task<List<Item>> GetAllAsync()
        {
            return Task.FromResult(Items.ToList());
        }

        public Task<Item?> GetByIdAsync(int id)
        {
            var item = Items.FirstOrDefault(item => item.Id == id);
            return Task.FromResult(item);
        }

        public Task AddAsync(Item item)
        {
            Items.Add(item);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Item item)
        {
            var index = Items.FindIndex(savedItem => savedItem.Id == item.Id);

            if (index >= 0)
            {
                Items[index] = item;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var item = Items.FirstOrDefault(item => item.Id == id);

            if (item != null)
            {
                Items.Remove(item);
            }

            return Task.CompletedTask;
        }
    }
}