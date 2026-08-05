using System.Net.Http.Headers;
using System.Net.Http.Json;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;
using StarterApp.Database.Data;
using StarterApp.Database.Models;

namespace StarterApp.Services;

public class ApiAuthenticationService : IAuthenticationService
{
    private readonly HttpClient _httpClient;
    private readonly IServiceScopeFactory _scopeFactory;

    private User? _currentUser;
    private readonly List<string> _roles = new();

    public event EventHandler<bool>? AuthenticationStateChanged;

    public bool IsAuthenticated => _currentUser != null;

    public User? CurrentUser => _currentUser;

    public List<string> CurrentUserRoles => _roles;

    // gets the API and database services
    public ApiAuthenticationService(
        HttpClient httpClient,
        IServiceScopeFactory scopeFactory)
    {
        _httpClient = httpClient;
        _scopeFactory = scopeFactory;
    }

    // logs the user in
    public async Task<AuthenticationResult> LoginAsync(
        string email,
        string password)
    {
        try
        {
            var cleanEmail = email.Trim().ToLower();

            var loginRequest = new
            {
                email = cleanEmail,
                password
            };

            var response = await _httpClient.PostAsJsonAsync(
                "auth/token",
                loginRequest);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthenticationResult(
                    false,
                    "Invalid email or password");
            }

            var tokenResponse =
                await response.Content.ReadFromJsonAsync<TokenResponse>();

            if (tokenResponse == null ||
                string.IsNullOrWhiteSpace(tokenResponse.Token))
            {
                return new AuthenticationResult(
                    false,
                    "Token was not returned by the API");
            }

            // saves the token
            await SecureStorage.SetAsync(
                "jwt_token",
                tokenResponse.Token);

            await SecureStorage.SetAsync(
                "jwt_expires_at",
                tokenResponse.ExpiresAt.ToString("O"));

            // adds the token to API requests
            _httpClient.DefaultRequestHeaders.Authorization =
                new AuthenticationHeaderValue(
                    "Bearer",
                    tokenResponse.Token);

            // opens a database scope
            using var scope = _scopeFactory.CreateScope();

            var database =
                scope.ServiceProvider.GetRequiredService<AppDbContext>();

            // finds the API user in the local database
            var localUser = await database.Users
                .FirstOrDefaultAsync(user =>
                    user.Email.ToLower() == cleanEmail);

            // creates a local user if one does not exist
            if (localUser == null)
            {
                localUser = new User
                {
                    FirstName = "API",
                    LastName = "User",
                    Email = cleanEmail,
                    PasswordHash = "API_AUTH",
                    PasswordSalt = "API_AUTH",
                    IsActive = true
                };

                database.Users.Add(localUser);

                await database.SaveChangesAsync();
            }

            // uses the local database user ID
            _currentUser = new User
            {
                Id = localUser.Id,
                FirstName = localUser.FirstName,
                LastName = localUser.LastName,
                Email = localUser.Email,
                IsActive = localUser.IsActive
            };

            _roles.Clear();

            AuthenticationStateChanged?.Invoke(this, true);

            return new AuthenticationResult(
                true,
                "Login successful");
        }
        catch (Exception ex)
        {
            return new AuthenticationResult(
                false,
                $"Login failed: {ex.Message}");
        }
    }

    // registers a user through the API
    public async Task<AuthenticationResult> RegisterAsync(
        string firstName,
        string lastName,
        string email,
        string password)
    {
        try
        {
            var registerRequest = new
            {
                firstName,
                lastName,
                email,
                password
            };

            var response = await _httpClient.PostAsJsonAsync(
                "auth/register",
                registerRequest);

            if (!response.IsSuccessStatusCode)
            {
                return new AuthenticationResult(
                    false,
                    "Registration failed. Check password rules or email.");
            }

            return new AuthenticationResult(
                true,
                "Registration successful");
        }
        catch (Exception ex)
        {
            return new AuthenticationResult(
                false,
                $"Registration failed: {ex.Message}");
        }
    }

    // adds the saved token to API requests
    public async Task<bool> AddTokenToRequestAsync()
    {
        var token = await SecureStorage.GetAsync("jwt_token");

        var expiryText =
            await SecureStorage.GetAsync("jwt_expires_at");

        if (string.IsNullOrWhiteSpace(token) ||
            string.IsNullOrWhiteSpace(expiryText))
        {
            return false;
        }

        if (DateTime.TryParse(expiryText, out var expiryDate) &&
            DateTime.UtcNow >= expiryDate)
        {
            await LogoutAsync();

            return false;
        }

        _httpClient.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", token);

        return true;
    }

    // tests an authenticated API request
    public async Task<bool> TestAuthenticatedRequestAsync()
    {
        var tokenReady = await AddTokenToRequestAsync();

        if (!tokenReady)
        {
            return false;
        }

        var response = await _httpClient.GetAsync("users/me");

        return response.IsSuccessStatusCode;
    }

    // logs the user out
    public async Task LogoutAsync()
    {
        SecureStorage.Remove("jwt_token");
        SecureStorage.Remove("jwt_expires_at");

        _httpClient.DefaultRequestHeaders.Authorization = null;

        _currentUser = null;
        _roles.Clear();

        AuthenticationStateChanged?.Invoke(this, false);

        await Task.CompletedTask;
    }

    public bool HasRole(string roleName)
    {
        return _roles.Contains(
            roleName,
            StringComparer.OrdinalIgnoreCase);
    }

    public bool HasAnyRole(params string[] roleNames)
    {
        return roleNames.Any(role => HasRole(role));
    }

    public bool HasAllRoles(params string[] roleNames)
    {
        return roleNames.All(role => HasRole(role));
    }

    public Task<bool> ChangePasswordAsync(
        string currentPassword,
        string newPassword)
    {
        return Task.FromResult(false);
    }

    private class TokenResponse
    {
        public string Token { get; set; } = "";

        public DateTime ExpiresAt { get; set; }

        public int UserId { get; set; }
    }
}