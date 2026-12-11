using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Rounded status pill. Set Text (or Status) to Pending, Approved, Completed, etc.
/// </summary>
public class StatusChip : Control
{
    private bool _autoFit = true;
    private int _cornerRadius = 14;

    public StatusChip()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        Font = Theme.ChipFont;
        Text = "Pending";
        Size = GetPreferredSize(Size.Empty);
    }

    [DefaultValue("Pending")]
    public string Status
    {
        get => Text;
        set => Text = value;
    }

    [DefaultValue(true)]
    public bool AutoFit
    {
        get => _autoFit;
        set
        {
            _autoFit = value;
            if (_autoFit)
            {
                Size = GetPreferredSize(Size.Empty);
                Invalidate();
            }
        }
    }

    [DefaultValue(14)]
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

    public override Size GetPreferredSize(Size proposedSize)
    {
        string text = string.IsNullOrWhiteSpace(Text) ? "Status" : Text;
        Size measured = TextRenderer.MeasureText(
            text,
            Font,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        int width = measured.Width + Theme.Scale(this, 26);
        int height = Math.Max(Theme.Scale(this, 28), measured.Height + Theme.Scale(this, 10));
        return new Size(width, height);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Theme.StatusPalette palette = Theme.GetStatusPalette(Text);
        int radius = Math.Min(CornerRadius, bounds.Height / 2);

        Theme.DrawRounded(e.Graphics, bounds, radius, palette.Background, palette.Border);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            bounds,
            palette.Foreground,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        base.OnTextChanged(e);

        if (_autoFit)
        {
            Size = GetPreferredSize(Size.Empty);
        }

        Invalidate();
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);

        if (_autoFit)
        {
            Size = GetPreferredSize(Size.Empty);
        }

        Invalidate();
    }
}
