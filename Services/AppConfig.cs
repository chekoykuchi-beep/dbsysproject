namespace PawsAndPulseMedicalCare.Services;

public static class AppConfig
{
    // Keep Supabase configuration in one place. Do not hard-code these values in forms.
    // Use the publishable/anon key for client apps. Never expose the service_role secret key in desktop clients.
    public const string SupabaseUrl = "https://qsgrhiwhorcrmipqocnu.supabase.co";
    public const string SupabaseKey = "sb_publishable_i5ZS7yFkS7JeiIcDjsFFgw_PDWEiFWb";

    public const string AppName = "Paws & Pulse Medical Care";
}