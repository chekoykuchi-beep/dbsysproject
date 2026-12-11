using PawsAndPulseMedicalCare.Models;

namespace PawsAndPulseMedicalCare.Services;

public static class Session
{
    public static Profile? Current { get; private set; }
    public static Owner? CurrentOwner { get; private set; }
    public static Veterinarian? CurrentVeterinarian { get; private set; }

    public static bool IsAdmin =>
        string.Equals(Current?.Role, "admin", StringComparison.OrdinalIgnoreCase);

    public static bool IsVeterinarian =>
        IsVeterinarianRole(Current?.Role);

    public static bool IsVeterinarianRole(string? role) =>
        string.Equals(role, "veterinarian", StringComparison.OrdinalIgnoreCase);

    public static bool IsClientRole(string? role) =>
        string.Equals(role, "client", StringComparison.OrdinalIgnoreCase) ||
        string.Equals(role, "user", StringComparison.OrdinalIgnoreCase);

    public static bool IsClient => IsClientRole(Current?.Role);

    public static long? OwnerId => CurrentOwner?.OwnerId;
    public static long? VeterinarianId => CurrentVeterinarian?.VetId;

    public static string DisplayName
    {
        get
        {
            if (!string.IsNullOrWhiteSpace(Current?.FullName))
                return Current!.FullName;
            if (CurrentVeterinarian != null && !string.IsNullOrWhiteSpace(CurrentVeterinarian.FullName))
                return CurrentVeterinarian.FullName;
            if (CurrentOwner != null && !string.IsNullOrWhiteSpace(CurrentOwner.FullName))
                return CurrentOwner.FullName;
            return Current?.UserId.ToString() ?? "Unknown User";
        }
    }

    public static void SetSession(Profile profile, Owner? owner, Veterinarian? veterinarian = null)
    {
        Current = profile;
        CurrentOwner = owner;
        CurrentVeterinarian = veterinarian;
    }

    public static void Clear()
    {
        Current = null;
        CurrentOwner = null;
        CurrentVeterinarian = null;
    }
}