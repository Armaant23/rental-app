using Microsoft.EntityFrameworkCore;
using StarterApp.Database.Data;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Test.Repositories;

public class ReviewRepositoryTests
{
    [Fact]
    public async Task AddAsync_AddsReviewToDatabase()
    {
        // arrange
        await using var context = CreateContext();
        await AddReviewSetup(context);

        var repository = new ReviewRepository(context);

        var review = new Review
        {
            Id = 1,
            RentalId = 1,
            ReviewerId = 2,
            Rating = 5,
            Comment = "Great item"
        };

        // act
        await repository.AddAsync(review);

        // assert
        Assert.Equal(1, await context.Reviews.CountAsync());
    }

    [Fact]
    public async Task GetAllAsync_ReturnsReviewsWithRelatedData()
    {
        // arrange
        await using var context = CreateContext();
        await AddReviewSetup(context);

        context.Reviews.Add(new Review
        {
            Id = 1,
            RentalId = 1,
            ReviewerId = 2,
            Rating = 5,
            Comment = "Great item"
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new ReviewRepository(context);

        // act
        var result = await repository.GetAllAsync();

        // assert
        Assert.Single(result);
        Assert.NotNull(result[0].Rental);
        Assert.NotNull(result[0].Reviewer);
    }

    [Fact]
    public async Task GetByIdAsync_ReturnsCorrectReview()
    {
        // arrange
        await using var context = CreateContext();
        await AddReviewSetup(context);

        context.Reviews.Add(new Review
        {
            Id = 1,
            RentalId = 1,
            ReviewerId = 2,
            Rating = 4,
            Comment = "Good item"
        });

        await context.SaveChangesAsync();
        context.ChangeTracker.Clear();

        var repository = new ReviewRepository(context);

        // act
        var result = await repository.GetByIdAsync(1);

        // assert
        Assert.NotNull(result);
        Assert.Equal(4, result.Rating);
        Assert.Equal("Good item", result.Comment);
        Assert.NotNull(result.Rental);
        Assert.NotNull(result.Reviewer);
    }

    [Fact]
    public async Task UpdateAsync_UpdatesReview()
    {
        // arrange
        await using var context = CreateContext();
        await AddReviewSetup(context);

        var review = new Review
        {
            Id = 1,
            RentalId = 1,
            ReviewerId = 2,
            Rating = 3,
            Comment = "Okay item"
        };

        context.Reviews.Add(review);
        await context.SaveChangesAsync();

        var repository = new ReviewRepository(context);

        review.Rating = 5;
        review.Comment = "Excellent item";

        // act
        await repository.UpdateAsync(review);

        context.ChangeTracker.Clear();

        var savedReview = await context.Reviews.FindAsync(1);

        // assert
        Assert.NotNull(savedReview);
        Assert.Equal(5, savedReview.Rating);
        Assert.Equal("Excellent item", savedReview.Comment);
    }

    [Fact]
    public async Task DeleteAsync_ExistingReview_RemovesReview()
    {
        // arrange
        await using var context = CreateContext();
        await AddReviewSetup(context);

        context.Reviews.Add(new Review
        {
            Id = 1,
            RentalId = 1,
            ReviewerId = 2,
            Rating = 5,
            Comment = "Great item"
        });

        await context.SaveChangesAsync();

        var repository = new ReviewRepository(context);

        // act
        await repository.DeleteAsync(1);

        // assert
        Assert.Empty(await context.Reviews.ToListAsync());
    }

    [Fact]
    public async Task DeleteAsync_MissingReview_DoesNotChangeDatabase()
    {
        // arrange
        await using var context = CreateContext();
        var repository = new ReviewRepository(context);

        // act
        await repository.DeleteAsync(99);

        // assert
        Assert.Empty(await context.Reviews.ToListAsync());
    }

    private static AppDbContext CreateContext()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString())
            .Options;

        return new AppDbContext(options);
    }

    private static async Task AddReviewSetup(AppDbContext context)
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

        context.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 1,
            OwnerId = owner.Id,
            BorrowerId = borrower.Id,
            Status = "Completed",
            TotalPrice = 20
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