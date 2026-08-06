using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.Test.Services;

public class RentalServiceTests
{
    [Fact]
    public async Task AddRentalRequestAsync_AddsRentalToRepository()
    {
        // arrange
        var repository = new FakeRentalRepository();
        var service = new RentalService(repository);

        var rental = new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        };

        // act
        await service.AddRentalRequestAsync(rental);

        // assert
        Assert.Single(repository.Rentals);
        Assert.Equal("Requested", repository.Rentals[0].Status);
    }

    [Fact]
    public async Task HasExistingRequestAsync_ActiveRequestExists_ReturnsTrue()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.HasExistingRequestAsync(10, 30);

        // assert
        Assert.True(result);
    }

    [Fact]
    public async Task HasExistingRequestAsync_RejectedRequestExists_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Rejected"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.HasExistingRequestAsync(10, 30);

        // assert
        Assert.False(result);
    }

    [Fact]
    public async Task HasExistingRequestAsync_DifferentBorrower_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.HasExistingRequestAsync(10, 40);

        // assert
        Assert.False(result);
    }

    [Fact]
    public async Task GetIncomingRequestsAsync_ReturnsOwnersRentals()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        repository.Rentals.Add(new Rental
        {
            Id = 2,
            ItemId = 11,
            OwnerId = 40,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.GetIncomingRequestsAsync(20);

        // assert
        Assert.Single(result);
        Assert.Equal(20, result[0].OwnerId);
    }

    [Fact]
    public async Task GetOutgoingRequestsAsync_ReturnsBorrowersRentals()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        repository.Rentals.Add(new Rental
        {
            Id = 2,
            ItemId = 11,
            OwnerId = 20,
            BorrowerId = 40,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.GetOutgoingRequestsAsync(30);

        // assert
        Assert.Single(result);
        Assert.Equal(30, result[0].BorrowerId);
    }

    [Fact]
    public async Task ApproveRentalAsync_OwnerApprovesRental_ReturnsTrue()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.ApproveRentalAsync(1, 20);

        // assert
        Assert.True(result);
        Assert.Equal("Approved", repository.Rentals[0].Status);
    }

    [Fact]
    public async Task ApproveRentalAsync_NonOwnerCannotApprove_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.ApproveRentalAsync(1, 40);

        // assert
        Assert.False(result);
        Assert.Equal("Requested", repository.Rentals[0].Status);
    }

    [Fact]
    public async Task ApproveRentalAsync_MissingRental_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();
        var service = new RentalService(repository);

        // act
        var result = await service.ApproveRentalAsync(99, 20);

        // assert
        Assert.False(result);
    }

    [Fact]
    public async Task RejectRentalAsync_OwnerRejectsRental_ReturnsTrue()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.RejectRentalAsync(1, 20);

        // assert
        Assert.True(result);
        Assert.Equal("Rejected", repository.Rentals[0].Status);
    }

    [Fact]
    public async Task RejectRentalAsync_NonOwnerCannotReject_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();

        repository.Rentals.Add(new Rental
        {
            Id = 1,
            ItemId = 10,
            OwnerId = 20,
            BorrowerId = 30,
            Status = "Requested"
        });

        var service = new RentalService(repository);

        // act
        var result = await service.RejectRentalAsync(1, 40);

        // assert
        Assert.False(result);
        Assert.Equal("Requested", repository.Rentals[0].Status);
    }

    [Fact]
    public async Task RejectRentalAsync_MissingRental_ReturnsFalse()
    {
        // arrange
        var repository = new FakeRentalRepository();
        var service = new RentalService(repository);

        // act
        var result = await service.RejectRentalAsync(99, 20);

        // assert
        Assert.False(result);
    }

    private class FakeRentalRepository : IRepository<Rental>
    {
        public List<Rental> Rentals { get; } = new();

        public Task<List<Rental>> GetAllAsync()
        {
            return Task.FromResult(Rentals.ToList());
        }

        public Task<Rental?> GetByIdAsync(int id)
        {
            var rental = Rentals.FirstOrDefault(rental => rental.Id == id);
            return Task.FromResult(rental);
        }

        public Task AddAsync(Rental rental)
        {
            Rentals.Add(rental);
            return Task.CompletedTask;
        }

        public Task UpdateAsync(Rental rental)
        {
            var index = Rentals.FindIndex(
                savedRental => savedRental.Id == rental.Id);

            if (index >= 0)
            {
                Rentals[index] = rental;
            }

            return Task.CompletedTask;
        }

        public Task DeleteAsync(int id)
        {
            var rental = Rentals.FirstOrDefault(
                rental => rental.Id == id);

            if (rental != null)
            {
                Rentals.Remove(rental);
            }

            return Task.CompletedTask;
        }
    }
}