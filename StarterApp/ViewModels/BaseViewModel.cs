using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace StarterApp.ViewModels;

public partial class BaseViewModel : ObservableObject
{
    // shows if the page is busy
    [ObservableProperty]
    private bool isBusy;

    // holds the page title
    [ObservableProperty]
    private string title = string.Empty;

    // holds the error message
    [ObservableProperty]
    private string errorMessage = string.Empty;

    // shows if there is an error
    [ObservableProperty]
    private bool hasError;

    // sets the error
    protected void SetError(string message)
    {
        ErrorMessage = message;
        HasError = !string.IsNullOrEmpty(message);
    }

    // clears the error
    protected void ClearError()
    {
        ErrorMessage = string.Empty;
        HasError = false;
    }

    // clears the error button
    [RelayCommand]
    private void ClearErrorCommand()
    {
        ClearError();
    }
}