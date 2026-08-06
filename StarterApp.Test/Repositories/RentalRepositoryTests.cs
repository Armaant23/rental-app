using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Data;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Test.Repositories;

public class RentalRepositoryTests
{
    [Fact]
    public async Task AddAsync_AddsRentalToDatabase()
    {
        // arrange
        await using var context = CreateContext();
        await AddRentalSetup(context);

        var repository = new RentalRepository(context);

        var rental = new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = 1,
            BorrowerId = 2,
            Status = "Requested",
            TotalPrice = 20
        };

        // act
        await repository.AddAsync(rental);

        // assert
        Assert.Equal(1, await context.Rentals.CountAsync());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsRentalsWithRelatedData()
    {
        // arrange
        await using var context = CreateContext();
        await AddRentalSetup(context);

        context.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = 1,
            BorrowerId = 2,
            Status = "Requested",
            TotalPrice = 20
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new RentalRepository(context);

        // act
        var result = await repository.GetAllAsync();

        // assert
        Assert.Single(result);
        Assert.NotNull(result[0].Item);
        Assert.NotNull(result[0].Owner);
        Assert.NotNull(result[0].Borrower);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectRental()
    {
        // arrange
        await using var context = CreateContext();
        await AddRentalSetup(context);

        context.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = 1,
            BorrowerId = 2,
            Status = "Requested",
            TotalPrice = 20
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new RentalRepository(context);

        // act
        var result = await repository.GetByIdAsync(1);

        // assert
        Assert.NotNull(result);
        Assert.Equal("Requested", result.Status);
        Assert.NotNull(result.Item);
        Assert.NotNull(result.Owner);
        Assert.NotNull(result.Borrower);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesRentalStatus()
    {
        // arrange
        await using var context = CreateContext();
        await AddRentalSetup(context);

        var rental = new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = 1,
            BorrowerId = 2,
            Status = "Requested",
            TotalPrice = 20
        };

        context.Rentals.Add(rental);
        await context.SaveChangesAsync();

        var repository = new RentalRepository(context);

        rental.Status = "Approved";

        // act
        await repository.UpdateAsync(rental);

        context.ChangeTracker.Clear();

        var savedRental = await context.Rentals.FindAsync(1);

        // assert
        Assert.NotNull(savedRental);
        Assert.Equal("Approved", savedRental.Status);
    }

    [Fact]
    public async Task DeleteAsync_ExistingRental_RemovesRental()
    {
        // arrange
        await using var context = CreateContext();
        await AddRentalSetup(context);

        context.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = 1,
            BorrowerId = 2,
            Status = "Requested",
            TotalPrice = 20
        });

        await context.SaveChangesAsync();

        var repository = new RentalRepository(context);

        // act
        await repository.DeleteAsync(1);

        // assert
        Assert.Empty(await context.Rentals.ToListAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingRental_DoesNotChangeDatabase()
    {
        // arrange
        await using var context = CreateContext();
        var repository = new RentalRepository(context);

        // act
        await repository.DeleteAsync(99);

        // assert
        Assert.Empty(await context.Rentals.ToListAsync());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task AddRentalSetup(AppDbContext context)
    {
        var owner = CreateUser(1, "owner@test.com");
        var borrower = CreateUser(2, "borrower@test.com");

        context.Users.AddRange(owner, borrower);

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
    }

    private static User CreateUser(int id, string email)
    {
        return new User
        {
            Id = id,
            FirstName = "Test",
            LastName = "User",
            Email = email,
            PasswordHash = "test",
            PasswordSalt = "test",
            IsActive = true
        };
    }
}