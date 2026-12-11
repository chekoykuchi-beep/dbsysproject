using System.Drawing.Drawing2D;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Central visual theme for Paws &amp; Pulse. UI-only: no data/business logic lives here.
/// </summary>
public static class Theme
{
    // Core brand colours
    public static readonly Color Primary = ColorTranslator.FromHtml("#0F766E");
    public static readonly Color PrimaryDark = ColorTranslator.FromHtml("#115E59");
    public static readonly Color PrimaryDeep = ColorTranslator.FromHtml("#0B4F4A");
    public static readonly Color PageBackground = ColorTranslator.FromHtml("#F4F7F7");
    public static readonly Color CardBackground = ColorTranslator.FromHtml("#FFFFFF");
    public static readonly Color Border = ColorTranslator.FromHtml("#E2E8F0");
    public static readonly Color Text = ColorTranslator.FromHtml("#1F2937");
    public static readonly Color MutedText = ColorTranslator.FromHtml("#475569");
    public static readonly Color HeaderBackground = ColorTranslator.FromHtml("#F1F5F9");
    public static readonly Color AlternateRow = ColorTranslator.FromHtml("#F8FAFB");
    public static readonly Color HoverRow = ColorTranslator.FromHtml("#E6F4F1");
    public static readonly Color TealTint = Color.FromArgb(20, Primary);
    public static readonly Color TealTintStrong = Color.FromArgb(36, Primary);
    public static readonly Color SidebarText = ColorTranslator.FromHtml("#CBD5E1");
    public static readonly Color SidebarMuted = ColorTranslator.FromHtml("#94A3B8");
    public static readonly Color SidebarHover = Color.FromArgb(28, 255, 255, 255);
    public static readonly Color SidebarActive = Color.FromArgb(42, 255, 255, 255);
    public static readonly Color SidebarAccent = ColorTranslator.FromHtml("#5EEAD4");

    // Status colours (light background + dark text of the same hue)
    public static readonly Color Pending = ColorTranslator.FromHtml("#B45309");
    public static readonly Color PendingBackground = ColorTranslator.FromHtml("#FEF3C7");
    public static readonly Color PendingBorder = ColorTranslator.FromHtml("#FDE68A");

    public static readonly Color Success = ColorTranslator.FromHtml("#15803D");
    public static readonly Color SuccessBackground = ColorTranslator.FromHtml("#DCFCE7");
    public static readonly Color SuccessBorder = ColorTranslator.FromHtml("#BBF7D0");

    public static readonly Color Danger = ColorTranslator.FromHtml("#B91C1C");
    public static readonly Color DangerBackground = ColorTranslator.FromHtml("#FEE2E2");
    public static readonly Color DangerBorder = ColorTranslator.FromHtml("#FECACA");

    public static readonly Color Info = ColorTranslator.FromHtml("#1D4ED8");
    public static readonly Color InfoBackground = ColorTranslator.FromHtml("#DBEAFE");
    public static readonly Color InfoBorder = ColorTranslator.FromHtml("#BFDBFE");

    public static readonly Color Neutral = ColorTranslator.FromHtml("#475569");
    public static readonly Color NeutralBackground = ColorTranslator.FromHtml("#F1F5F9");
    public static readonly Color NeutralBorder = ColorTranslator.FromHtml("#E2E8F0");

    // Fonts
    public static readonly Font PageTitleFont = CreateFont(22f, FontStyle.Bold);
    public static readonly Font SectionTitleFont = CreateFont(16f, FontStyle.Bold);
    public static readonly Font BodyFont = CreateFont(10f);
    public static readonly Font BodyStrongFont = CreateFont(10f, FontStyle.Bold);
    public static readonly Font CaptionFont = CreateFont(9f);
    public static readonly Font FieldLabelFont = CreateFont(9.5f, FontStyle.Bold);
    public static readonly Font ButtonFont = CreateFont(10f, FontStyle.Bold);
    public static readonly Font ChipFont = CreateFont(9f, FontStyle.Bold);
    public static readonly Font TableHeaderFont = CreateFont(9.5f, FontStyle.Bold);
    public static readonly Font StatValueFont = CreateFont(26f, FontStyle.Bold);
    public static readonly Font StatLabelFont = CreateFont(10f);

    public static Font CreateFont(float size, FontStyle style = FontStyle.Regular) =>
        new("Segoe UI", size, style, GraphicsUnit.Point);

    public static int Scale(Control control, int pixels) =>
        (int)Math.Round(pixels * control.DeviceDpi / 96f);

    public static float ScaleF(Control control, float pixels) =>
        pixels * control.DeviceDpi / 96f;

    public static void ApplyForm(Form form)
    {
        form.AutoScaleMode = AutoScaleMode.Dpi;
        form.AutoScaleDimensions = new SizeF(96f, 96f);
        form.BackColor = PageBackground;
        form.Font = BodyFont;
        ApplyMnemonics(form);
    }

    /// <summary>
    /// Labels and buttons use "&amp;" as a mnemonic marker by default. This disables that
    /// behaviour recursively so names like "Paws &amp; Pulse" render correctly.
    /// </summary>
    public static void ApplyMnemonics(Control root)
    {
        if (root is Label label)
        {
            label.UseMnemonic = false;
        }
        else if (root is ButtonBase button)
        {
            button.UseMnemonic = false;
        }

        foreach (Control child in root.Controls)
        {
            ApplyMnemonics(child);
        }
    }

    public static StatusPalette GetStatusPalette(string? status)
    {
        string value = (status ?? string.Empty).Trim().ToLowerInvariant();

        return value switch
        {
            "pending" or "awaiting" => new(PendingBackground, Pending, PendingBorder),
            "confirmed" or "approved" or "paid" or "scheduled" or "active" or "vaccinated"
                => new(SuccessBackground, Success, SuccessBorder),
            "rejected" or "cancelled" or "canceled" or "unpaid" or "overdue" or "failed" or "no-show"
                => new(DangerBackground, Danger, DangerBorder),
            "completed" or "done" or "in progress"
                => new(InfoBackground, Info, InfoBorder),
            "new" or "open"
                => new(TealTintStrong, Primary, ColorTranslator.FromHtml("#99F6E4")),
            _ => new(NeutralBackground, Neutral, NeutralBorder)
        };
    }

    public static Color StatusColor(string? status) => GetStatusPalette(status).Foreground;

    public static void FillRounded(Graphics graphics, Rectangle bounds, int radius, Color fill)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using GraphicsPath path = RoundedRect(bounds, radius);
        using SolidBrush brush = new(fill);
        graphics.FillPath(brush, path);
    }

    public static void DrawRounded(
        Graphics graphics,
        Rectangle bounds,
        int radius,
        Color fill,
        Color? border = null,
        float borderWidth = 1f)
    {
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        using GraphicsPath path = RoundedRect(bounds, radius);
        using SolidBrush brush = new(fill);
        graphics.FillPath(brush, path);

        if (border is not null && borderWidth > 0f)
        {
            using Pen pen = new(border.Value, borderWidth);
            graphics.DrawPath(pen, path);
        }
    }

    public static GraphicsPath RoundedRect(Rectangle bounds, int radius)
    {
        GraphicsPath path = new();

        if (bounds.Width <= 1 || bounds.Height <= 1)
        {
            path.AddRectangle(bounds);
            return path;
        }

        int diameter = Math.Max(0, Math.Min(radius * 2, Math.Min(bounds.Width, bounds.Height)));
        if (diameter <= 1)
        {
            path.AddRectangle(bounds);
            return path;
        }

        Rectangle arc = new(bounds.Location, new Size(diameter, diameter));
        path.AddArc(arc, 180, 90);

        arc.X = bounds.Right - diameter;
        path.AddArc(arc, 270, 90);

        arc.Y = bounds.Bottom - diameter;
        path.AddArc(arc, 0, 90);

        arc.X = bounds.Left;
        path.AddArc(arc, 90, 90);

        path.CloseFigure();
        return path;
    }

    public readonly record struct StatusPalette(Color Background, Color Foreground, Color Border);
}
