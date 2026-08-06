using StarterApp.Views;

namespace StarterApp;

public partial class App : Application
{
    private readonly IServiceProvider _serviceProvider;

    // gets the services
    public App(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;

        InitializeComponent();

        // page routes
        Routing.RegisterRoute(nameof(MainPage), typeof(MainPage));
        Routing.RegisterRoute(nameof(LoginPage), typeof(LoginPage));
        Routing.RegisterRoute(nameof(RegisterPage), typeof(RegisterPage));
        Routing.RegisterRoute(nameof(UserListPage), typeof(UserListPage));
        Routing.RegisterRoute(nameof(UserDetailPage), typeof(UserDetailPage));
        Routing.RegisterRoute(nameof(TempPage), typeof(TempPage));

        // item routes
        Routing.RegisterRoute(nameof(ItemListPage), typeof(ItemListPage));
        Routing.RegisterRoute(nameof(ItemDetailPage), typeof(ItemDetailPage));
        Routing.RegisterRoute(nameof(AddItemPage), typeof(AddItemPage));
        Routing.RegisterRoute(nameof(EditItemPage), typeof(EditItemPage));

        // rental route
        Routing.RegisterRoute(nameof(RentalsPage), typeof(RentalsPage));
    }

    protected override Window CreateWindow(
        IActivationState? activationState)
    {
        // gets the app shell
        var shell = _serviceProvider.GetService<AppShell>();

        if (shell == null)
        {
            throw new InvalidOperationException(
                "AppShell could not be loaded.");
        }

        return new Window(shell);
    }
}