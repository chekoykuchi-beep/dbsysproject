using PawsAndPulseMedicalCare.Models;
using Supabase;

namespace PawsAndPulseMedicalCare.Services;

public sealed class SupabaseService
{
    private static readonly Lazy<SupabaseService> _instance = new(() => new SupabaseService());
    public static SupabaseService Instance => _instance.Value;

    public Client Client { get; }
    public bool IsInitialized { get; private set; }

    private SupabaseService()
    {
        var options = new SupabaseOptions
        {
            AutoConnectRealtime = false,
            AutoRefreshToken = true
        };

        Client = new Client(AppConfig.SupabaseUrl, AppConfig.SupabaseKey, options);
    }

    public async Task InitializeAsync()
    {
        if (IsInitialized) return;
        await Client.InitializeAsync();
        IsInitialized = true;
    }

    public Guid GetCurrentUserId()
    {
        var user = Client.Auth.CurrentUser ?? throw new InvalidOperationException("No authenticated user.");
        if (!Guid.TryParse(user.Id, out var userId))
            throw new InvalidOperationException("Invalid authenticated user id.");
        return userId;
    }

    public async Task<Profile> GetCurrentProfileAsync()
    {
        var userId = GetCurrentUserId();
        var response = await Client.From<Profile>().Where(p => p.UserId == userId).Get();
        var profile = response.Models.FirstOrDefault();
        if (profile != null) return profile;

        // The auth trigger normally creates the profile. Fall back gracefully for
        // accounts created before the trigger existed.
        var fallback = new Profile
        {
            UserId = userId,
            FullName = Client.Auth.CurrentUser?.Email ?? string.Empty,
            Role = "user"
        };

        try
        {
            var inserted = await Client.From<Profile>().Insert(fallback);
            return inserted.Models.FirstOrDefault() ?? fallback;
        }
        catch
        {
            var retry = await Client.From<Profile>().Where(p => p.UserId == userId).Get();
            return retry.Models.FirstOrDefault() ?? fallback;
        }
    }

    public async Task<Owner?> GetCurrentOwnerAsync()
    {
        var userId = GetCurrentUserId();
        var response = await Client.From<Owner>().Where(o => o.UserId == userId).Get();
        return response.Models.FirstOrDefault();
    }

    public async Task<Veterinarian?> GetCurrentVeterinarianAsync()
    {
        var userId = GetCurrentUserId();
        var response = await Client.From<Veterinarian>().Where(v => v.UserId == userId).Get();
        return response.Models.FirstOrDefault();
    }

    /// <summary>
    /// Guarantees the signed-in client has an owner row linked to their auth user so
    /// they can create pets and book appointments.
    /// </summary>
    private async Task<Owner?> EnsureOwnerAsync(Profile profile)
    {
        var existing = await GetCurrentOwnerAsync();
        if (existing != null) return existing;

        var userId = profile.UserId;
        var email = Client.Auth.CurrentUser?.Email ?? string.Empty;

        // Try to attach an existing owner that was seeded/created with the same email.
        if (!string.IsNullOrWhiteSpace(email))
        {
            var byEmail = await Client.From<Owner>().Where(o => o.Email == email).Get();
            var match = byEmail.Models.FirstOrDefault();
            if (match != null)
            {
                match.UserId = userId;
                var attached = await Client.From<Owner>().Update(match);
                return attached.Models.FirstOrDefault() ?? match;
            }
        }

        var (firstName, lastName) = SplitName(profile.FullName, email);
        var owner = new Owner
        {
            UserId = userId,
            FirstName = firstName,
            LastName = lastName,
            Phone = string.Empty,
            Email = email,
            Address = string.Empty
        };

        try
        {
            var inserted = await Client.From<Owner>().Insert(owner);
            return inserted.Models.FirstOrDefault() ?? owner;
        }
        catch
        {
            // Another request may have created it concurrently; re-read instead of failing.
            return await GetCurrentOwnerAsync();
        }
    }

    private static (string firstName, string lastName) SplitName(string? fullName, string? email)
    {
        var name = (fullName ?? string.Empty).Trim();
        if (name.Length == 0 || name.Contains('@'))
            name = (email ?? string.Empty).Trim();

        if (name.Length == 0) return ("Client", "User");

        var space = name.IndexOf(' ');
        if (space <= 0) return (name, string.Empty);
        return (name[..space], name[(space + 1)..].Trim());
    }

    public async Task<(Profile profile, Owner? owner)> LoadCurrentSessionAsync()
    {
        var profile = await GetCurrentProfileAsync();
        Owner? owner = null;
        Veterinarian? veterinarian = null;

        if (Session.IsVeterinarianRole(profile.Role))
            veterinarian = await GetCurrentVeterinarianAsync();
        else if (Session.IsClientRole(profile.Role))
            owner = await EnsureOwnerAsync(profile);

        Session.SetSession(profile, owner, veterinarian);
        return (profile, owner);
    }
}
