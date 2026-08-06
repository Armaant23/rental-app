using StarterApp.Database.Models;

namespace StarterApp.Services;

public interface IRentalService
{
    // saves a rental
    Task AddRentalRequestAsync(Rental rental);

    // checks for another request
    Task<bool> HasExistingRequestAsync(int itemId, int borrowerId);

    // gets incoming rentals
    Task<List<Rental>> GetIncomingRequestsAsync(int ownerId);

    // gets outgoing rentals
    Task<List<Rental>> GetOutgoingRequestsAsync(int borrowerId);

    // approves a rental
    Task<bool> ApproveRentalAsync(int rentalId, int userId);

    // rejects a rental
    Task<bool> RejectRentalAsync(int rentalId, int userId);
}