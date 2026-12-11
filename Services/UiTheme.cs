namespace PawsAndPulseMedicalCare.Services;

public static class UiTheme
{
    public static readonly Color Teal = Color.FromArgb(15, 118, 110);
    public static readonly Color DarkTeal = Color.FromArgb(17, 94, 89);
    public static readonly Color SoftBg = Color.FromArgb(245, 247, 250);

    public static readonly Color Pending = Color.FromArgb(245, 158, 11);
    public static readonly Color Approved = Color.FromArgb(34, 197, 94);
    public static readonly Color Rejected = Color.FromArgb(239, 68, 68);
    public static readonly Color Completed = Color.FromArgb(59, 130, 246);

    public static Color StatusColor(string? status)
    {
        return (status ?? string.Empty).Trim().ToLowerInvariant() switch
        {
            "pending" => Pending,
            "confirmed" or "approved" => Approved,
            "rejected" or "cancelled" => Rejected,
            "completed" => Completed,
            _ => Color.FromArgb(107, 114, 128)
        };
    }

    public static void ApplyStatusLabel(Label label, string? status)
    {
        label.Text = status ?? "-";
        label.ForeColor = Color.White;
        label.BackColor = StatusColor(status);
        label.AutoSize = false;
        label.TextAlign = ContentAlignment.MiddleCenter;
        label.Padding = new Padding(6, 2, 6, 2);
    }
}