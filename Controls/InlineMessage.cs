using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

public enum InlineMessageKind
{
    Info,
    Success,
    Warning,
    Error
}

/// <summary>
/// Inline success/error banner for forms. Call ShowMessage(...) and Clear().
/// </summary>
public class InlineMessage : Control
{
    private InlineMessageKind _kind = InlineMessageKind.Info;
    private int _cornerRadius = 8;
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 12f, FontStyle.Regular, GraphicsUnit.Point);

    public InlineMessage()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        Font = Theme.BodyFont;
        Height = Theme.Scale(this, 40);
        Visible = false;
    }

    [DefaultValue(InlineMessageKind.Info)]
    public InlineMessageKind Kind
    {
        get => _kind;
        set
        {
            if (_kind == value) return;
            _kind = value;
            Invalidate();
        }
    }

    [DefaultValue(8)]
    public int CornerRadius
    {
        get => _cornerRadius;
        set
        {
            int radius = Math.Max(0, value);
            if (_cornerRadius == radius) return;
            _cornerRadius = radius;
            Invalidate();
        }
    }

    public void ShowMessage(string message, InlineMessageKind kind)
    {
        Kind = kind;
        Text = message ?? string.Empty;
        Visible = true;
        Invalidate();
    }

    public void Clear()
    {
        Text = string.Empty;
        Visible = false;
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Theme.StatusPalette palette = _kind switch
        {
            InlineMessageKind.Success => new(Theme.SuccessBackground, Theme.Success, Theme.SuccessBorder),
            InlineMessageKind.Warning => new(Theme.PendingBackground, Theme.Pending, Theme.PendingBorder),
            InlineMessageKind.Error => new(Theme.DangerBackground, Theme.Danger, Theme.DangerBorder),
            _ => new(Theme.InfoBackground, Theme.Info, Theme.InfoBorder)
        };

        Theme.DrawRounded(e.Graphics, bounds, CornerRadius, palette.Background, palette.Border);

        string glyph = _kind switch
        {
            InlineMessageKind.Success => "\uE73E",
            InlineMessageKind.Warning => "\uE7BA",
            InlineMessageKind.Error => "\uE783",
            _ => "\uE946"
        };

        int iconSize = Theme.Scale(this, 18);
        Rectangle iconBounds = new(
            Theme.Scale(this, 12),
            (Height - iconSize) / 2,
            iconSize,
            iconSize);

        TextRenderer.DrawText(
            e.Graphics,
            glyph,
            _iconFont,
            iconBounds,
            palette.Foreground,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix);

        Rectangle textBounds = new(
            iconBounds.Right + Theme.Scale(this, 8),
            0,
            Math.Max(0, Width - iconBounds.Right - Theme.Scale(this, 20)),
            Height);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            textBounds,
            palette.Foreground,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        Invalidate();
        base.OnTextChanged(e);
    }

    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            _iconFont.Dispose();
        }
        base.Dispose(disposing);
    }
}
