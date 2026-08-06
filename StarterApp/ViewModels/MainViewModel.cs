using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using StarterApp.Database.Models;
using StarterApp.Services;
using StarterApp.Views;

namespace StarterApp.ViewModels;

public partial class MainViewModel : BaseViewModel
{
    private readonly IAuthenticationService _authenticationService;
    private readonly INavigationService _navigationService;

    // logged in user
    [ObservableProperty]
    private User? currentUser;

    // message shown on the dashboard
    [ObservableProperty]
    private string welcomeMessage = string.Empty;

    // shows admin options
    [ObservableProperty]
    private bool isAdmin;

    // gets the services
    public MainViewModel(
        IAuthenticationService authenticationService,
        INavigationService navigationService)
    {
        _authenticationService = authenticationService;
        _navigationService = navigationService;

        Title = "Dashboard";

        LoadUserData();
    }

    // loads the user details
    private void LoadUserData()
    {
        CurrentUser = _authenticationService.CurrentUser;
        IsAdmin = _authenticationService.HasRole("Admin");

        if (CurrentUser == null)
        {
            WelcomeMessage = "Welcome";
            return;
        }

        WelcomeMessage = $"Welcome, {CurrentUser.FullName}";
    }

    // opens the item list
    [RelayCommand]
    private async Task OpenItems()
    {
        await _navigationService.NavigateToAsync(
            nameof(ItemListPage));
    }

    // opens the add item page
    [RelayCommand]
    private async Task OpenAddItem()
    {
        await _navigationService.NavigateToAsync(
            nameof(AddItemPage));
    }

    // opens the rentals page
    [RelayCommand]
    private async Task OpenRentals()
    {
        await _navigationService.NavigateToAsync(
            nameof(RentalsPage));
    }

    // opens the user list
    [RelayCommand]
    private async Task OpenUserList()
    {
        if (!IsAdmin)
        {
            await Shell.Current.DisplayAlert(
                "Access Denied",
                "You do not have permission to view users.",
                "OK");

            return;
        }

        await _navigationService.NavigateToAsync(
            nameof(UserListPage));
    }

    // refreshes the user details
    [RelayCommand]
    private void RefreshData()
    {
        ClearError();
        LoadUserData();
    }

    // logs the user out
    [RelayCommand]
    private async Task Logout()
    {
        var confirmed = await Shell.Current.DisplayAlert(
            "Logout",
            "Are you sure you want to log out?",
            "Yes",
            "No");

        if (!confirmed)
        {
            return;
        }

        await _authenticationService.LogoutAsync();

        await _navigationService.NavigateToAsync(
            nameof(LoginPage));
    }
}