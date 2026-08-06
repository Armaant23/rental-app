using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Data;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Test.Repositories;

public class ItemRepositoryTests
{
    [Fact]
    public async Task AddAsync_AddsItemToDatabase()
    {
        // arrange
        await using var context = CreateContext();

        var owner = CreateUser(1, "owner1@test.com");
        context.Users.Add(owner);
        await context.SaveChangesAsync();

        var repository = new ItemRepository(context);

        var item = new Item
        {
            Id = 1,
            OwnerId = owner.Id,
            Title = "Drill",
            Description = "Electric drill",
            Category = "Tools",
            LocationName = "Edinburgh",
            PricePerDay = 10
        };

        // act
        await repository.AddAsync(item);

        // assert
        Assert.Equal(1, await context.Items.CountAsync());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsAllItemsWithOwners()
    {
        // arrange
        await using var context = CreateContext();

        var owner = CreateUser(1, "owner2@test.com");
        context.Users.Add(owner);

        context.Items.AddRange(
            new Item
            {
                Id = 1,
                OwnerId = owner.Id,
                Title = "Drill",
                Description = "Electric drill",
                Category = "Tools",
                LocationName = "Edinburgh",
                PricePerDay = 10
            },
            new Item
            {
                Id = 2,
                OwnerId = owner.Id,
                Title = "Tent",
                Description = "Two-person tent",
                Category = "Camping",
                LocationName = "Livingston",
                PricePerDay = 15
            });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new ItemRepository(context);

        // act
        var result = await repository.GetAllAsync();

        // assert
        Assert.Equal(2, result.Count);
        Assert.All(result, item => Assert.NotNull(item.Owner));
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectItemWithOwner()
    {
        // arrange
        await using var context = CreateContext();

        var owner = CreateUser(1, "owner3@test.com");
        context.Users.Add(owner);

        context.Items.Add(new Item
        {
            Id = 1,
            OwnerId = owner.Id,
            Title = "Camera",
            Description = "Digital camera",
            Category = "Electronics",
            LocationName = "Edinburgh",
            PricePerDay = 20
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new ItemRepository(context);

        // act
        var result = await repository.GetByIdAsync(1);

        // assert
        Assert.NotNull(result);
        Assert.Equal("Camera", result.Title);
        Assert.NotNull(result.Owner);
        Assert.Equal("owner3@test.com", result.Owner.Email);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesItemInDatabase()
    {
        // arrange
        await using var context = CreateContext();

        var owner = CreateUser(1, "owner4@test.com");
        context.Users.Add(owner);

        var item = new Item
        {
            Id = 1,
            OwnerId = owner.Id,
            Title = "Old Drill",
            Description = "Old description",
            Category = "Tools",
            LocationName = "Edinburgh",
            PricePerDay = 5
        };

        context.Items.Add(item);
        await context.SaveChangesAsync();

        var repository = new ItemRepository(context);

        item.Title = "Updated Drill";
        item.PricePerDay = 12;

        // act
        await repository.UpdateAsync(item);

        context.ChangeTracker.Clear();

        var savedItem = await context.Items.FindAsync(1);

        // assert
        Assert.NotNull(savedItem);
        Assert.Equal("Updated Drill", savedItem.Title);
        Assert.Equal(12, savedItem.PricePerDay);
    }

    [Fact]
    public async Task DeleteAsync_ExistingItem_RemovesItem()
    {
        // arrange
        await using var context = CreateContext();

        var owner = CreateUser(1, "owner5@test.com");
        context.Users.Add(owner);

        context.Items.Add(new Item
        {
            Id = 1,
            OwnerId = owner.Id,
            Title = "Drill",
            Description = "Electric drill",
            Category = "Tools",
            LocationName = "Edinburgh",
            PricePerDay = 10
        });

        await context.SaveChangesAsync();

        var repository = new ItemRepository(context);

        // act
        await repository.DeleteAsync(1);

        // assert
        Assert.Empty(await context.Items.ToListAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingItem_DoesNotChangeDatabase()
    {
        // arrange
        await using var context = CreateContext();
        var repository = new ItemRepository(context);

        // act
        await repository.DeleteAsync(99);

        // assert
        Assert.Empty(await context.Items.ToListAsync());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static User CreateUser(int id, string email)
    {
        return new User
        {
            Id = id,
            FirstName = "Test",
            LastName = "Owner",
            Email = email,
            PasswordHash = "test",
            PasswordSalt = "test",
            IsActive = true
        };
    }
}