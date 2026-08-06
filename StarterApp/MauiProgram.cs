using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Logging;
using StarterApp.Database.Data;
using StarterApp.Database.Data.Repositories;
using StarterApp.Database.Models;
using StarterApp.Services;
using StarterApp.ViewModels;
using StarterApp.Views;

namespace StarterApp;

public static class MauiProgram
{
    public static MauiApp CreateMauiApp()
    {
        var builder = MauiApp.CreateBuilder();

        builder
            .UseMauiApp<App>()
            .ConfigureFonts(fonts =>
            {
                fonts.AddFont(
                    "OpenSans-Regular.ttf",
                    "OpenSansRegular");

                fonts.AddFont(
                    "OpenSans-Semibold.ttf",
                    "OpenSansSemibold");
            });

        // database
        builder.Services.AddDbContext<AppDbContext>();

        // repositories
        builder.Services.AddTransient<IRepository<Item>, ItemRepository>();
        builder.Services.AddTransient<IRepository<Rental>, RentalRepository>();
        builder.Services.AddTransient<IRepository<Review>, ReviewRepository>();

        // switches between local auth and api auth
        var useApiAuth = true;

        if (useApiAuth)
        {
            builder.Services.AddSingleton<IAuthenticationService>(
                serviceProvider =>
                {
                    var httpClient = new HttpClient
                    {
                        BaseAddress = new Uri(
                            "https://set09102-api.b-davison.workers.dev/")
                    };

                    var scopeFactory =
                        serviceProvider.GetRequiredService<IServiceScopeFactory>();

                    return new ApiAuthenticationService(
                        httpClient,
                        scopeFactory);
                });
        }
        else
        {
            builder.Services.AddSingleton<
                IAuthenticationService,
                AuthenticationService>();
        }

        // services
        builder.Services.AddSingleton<
            INavigationService,
            NavigationService>();

        builder.Services.AddTransient<
            IItemService,
            ItemService>();

        builder.Services.AddTransient<
            IRentalService,
            RentalService>();

        // item list
        builder.Services.AddTransient<ItemListViewModel>();
        builder.Services.AddTransient<ItemListPage>();

        // item details
        builder.Services.AddTransient<ItemDetailViewModel>();
        builder.Services.AddTransient<ItemDetailPage>();

        // edit item
        builder.Services.AddTransient<EditItemViewModel>();
        builder.Services.AddTransient<EditItemPage>();

        // rentals
        builder.Services.AddTransient<RentalsViewModel>();
        builder.Services.AddTransient<RentalsPage>();

        // add item
        builder.Services.AddTransient<AddItemViewModel>();
        builder.Services.AddTransient<AddItemPage>();

        // main app
        builder.Services.AddSingleton<AppShellViewModel>();
        builder.Services.AddSingleton<AppShell>();
        builder.Services.AddSingleton<App>();

        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<MainPage>();

        // login and register
        builder.Services.AddSingleton<LoginViewModel>();
        builder.Services.AddTransient<LoginPage>();

        builder.Services.AddSingleton<RegisterViewModel>();
        builder.Services.AddTransient<RegisterPage>();

        // users
        builder.Services.AddTransient<UserListViewModel>();
        builder.Services.AddTransient<UserListPage>();

        builder.Services.AddTransient<UserDetailViewModel>();
        builder.Services.AddTransient<UserDetailPage>();

        // temporary page
        builder.Services.AddSingleton<TempViewModel>();
        builder.Services.AddTransient<TempPage>();

#if DEBUG
        builder.Logging.AddDebug();
#endif

        return builder.Build();
    }
}