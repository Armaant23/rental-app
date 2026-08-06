using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;

namespace StarterApp.ViewModels;

public partial class RentalsViewModel : BaseViewModel
{
    private readonly IRentalService _rentalService;
    private readonly IAuthenticationService _authenticationService;

    [ObservableProperty]
    private ObservableCollection<Rental> incomingRentals = new();

    [ObservableProperty]
    private ObservableCollection<Rental> outgoingRentals = new();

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

        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        // gets the correct rentals
        var incoming =
            await _rentalService.GetIncomingRequestsAsync(currentUser.Id);

        var outgoing =
            await _rentalService.GetOutgoingRequestsAsync(currentUser.Id);

        // replaces the lists so the page refreshes
        IncomingRentals =
            new ObservableCollection<Rental>(incoming);

        OutgoingRentals =
            new ObservableCollection<Rental>(outgoing);
    }

    // approves a rental
    [RelayCommand]
    public async Task ApproveRental(int rentalId)
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        var rentalApproved =
            await _rentalService.ApproveRentalAsync(
                rentalId,
                currentUser.Id);

        if (!rentalApproved)
        {
            SetError("Only the owner can approve this rental.");
            return;
        }

        await LoadRentals();
    }

    // rejects a rental
    [RelayCommand]
    public async Task RejectRental(int rentalId)
    {
        ClearError();

        // gets the logged in user
        var currentUser = _authenticationService.CurrentUser;

        if (currentUser == null)
        {
            SetError("You need to log in.");
            return;
        }

        var rentalRejected =
            await _rentalService.RejectRentalAsync(
                rentalId,
                currentUser.Id);

        if (!rentalRejected)
        {
            SetError("Only the owner can reject this rental.");
            return;
        }

        await LoadRentals();
    }
}