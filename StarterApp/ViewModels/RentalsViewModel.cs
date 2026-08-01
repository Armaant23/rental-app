using System.Collections.ObjectModel;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public class RentalsViewModel : BaseViewModel
{
    private readonly IRentalService _rentalService;
    private readonly IAuthenticationService _authenticationService;

    public ObservableCollection<Rental> IncomingRentals { get; set; } = new();

    public ObservableCollection<Rental> OutgoingRentals { get; set; } = new();

    // gets the services
    public RentalsViewModel(
        IRentalService rentalService,
        IAuthenticationService authenticationService)
    {
        _rentalService = rentalService;
        _authenticationService = authenticationService;

        Title = "Rentals";
    }

    // loads the rentals
    public async Task LoadRentals()
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // stops if there is no user
        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        IncomingRentals.Clear();
        OutgoingRentals.Clear();

        // gets the correct rentals
        var incoming = await _rentalService.GetIncomingRequestsAsync(currentUser.Id);
        var outgoing = await _rentalService.GetOutgoingRequestsAsync(currentUser.Id);

        foreach (var rental in incoming)
        {
            IncomingRentals.Add(rental);
        }

        foreach (var rental in outgoing)
        {
            OutgoingRentals.Add(rental);
        }
    }

    // approves a rental
    public async Task ApproveRental(int rentalId)
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // stops if there is no user
        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        var rentalApproved = await _rentalService.ApproveRentalAsync(
            rentalId,
            currentUser.Id);

        // shows an error if the user is not the owner
        if (!rentalApproved)
        {
            SetError("Only the owner can approve this rental.");
            return;
        }

        await LoadRentals();
    }

    // rejects a rental
    public async Task RejectRental(int rentalId)
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        // stops if there is no user
        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        var rentalRejected = await _rentalService.RejectRentalAsync(
            rentalId,
            currentUser.Id);

        // shows an error if the user is not the owner
        if (!rentalRejected)
        {
            SetError("Only the owner can reject this rental.");
            return;
        }

        await LoadRentals();
    }
}