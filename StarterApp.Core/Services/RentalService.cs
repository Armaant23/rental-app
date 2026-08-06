using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;

namespace StarterApp.Services;

public class RentalService : IRentalService
{
    private readonly IRepository<Rental> _rentalRepository;

    // gets the repository
    public RentalService(IRepository<Rental> rentalRepository)
    {
        _rentalRepository = rentalRepository;
    }

    // saves a rental
    public async Task AddRentalRequestAsync(Rental rental)
    {
        await _rentalRepository.AddAsync(rental);
    }

    // checks for another request
    public async Task<bool> HasExistingRequestAsync(int itemId, int borrowerId)
    {
        var rentals = await _rentalRepository.GetAllAsync();

        return rentals.Any(rental =>
            rental.ItemId == itemId &&
            rental.BorrowerId == borrowerId &&
            rental.Status != "Rejected");
    }

    // gets incoming rentals
    public async Task<List<Rental>> GetIncomingRequestsAsync(int ownerId)
    {
        var rentals = await _rentalRepository.GetAllAsync();

        return rentals
            .Where(rental => rental.OwnerId == ownerId)
            .ToList();
    }

    // gets outgoing rentals
    public async Task<List<Rental>> GetOutgoingRequestsAsync(int borrowerId)
    {
        var rentals = await _rentalRepository.GetAllAsync();

        return rentals
            .Where(rental => rental.BorrowerId == borrowerId)
            .ToList();
    }

    // approves a rental
    public async Task<bool> ApproveRentalAsync(int rentalId, int userId)
    {
        // gets the rental
        var rental = await _rentalRepository.GetByIdAsync(rentalId);

        // stops if the rental is missing
        if (rental == null)
        {
            return false;
        }

        // checks the owner
        if (rental.OwnerId != userId)
        {
            return false;
        }

        rental.Status = "Approved";

        await _rentalRepository.UpdateAsync(rental);

        return true;
    }

    // rejects a rental
    public async Task<bool> RejectRentalAsync(int rentalId, int userId)
    {
        // gets the rental
        var rental = await _rentalRepository.GetByIdAsync(rentalId);

        // stops if the rental is missing
        if (rental == null)
        {
            return false;
        }

        // checks the owner
        if (rental.OwnerId != userId)
        {
            return false;
        }

        rental.Status = "Rejected";

        await _rentalRepository.UpdateAsync(rental);

        return true;
    }
}