using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Compact dashboard statistic card: icon, large value, and caption.
/// </summary>
public class StatCard : Control
{
    private string _value = "0";
    private string _title = "Metric";
    private string _iconGlyph = string.Empty;
    private Color _accentColor = Theme.Primary;
    private int _cornerRadius = 12;
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 17f, FontStyle.Regular, GraphicsUnit.Point);

    public StatCard()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw,
            true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, false);

        BackColor = Theme.PageBackground;
        Size = new Size(Theme.Scale(this, 220), Theme.Scale(this, 116));
        MinimumSize = new Size(Theme.Scale(this, 160), Theme.Scale(this, 96));
    }

    [DefaultValue("0")]
    public string Value
    {
        get => _value;
        set
        {
            _value = value ?? string.Empty;
            Invalidate();
        }
    }

    [DefaultValue("Metric")]
    public string Title
    {
        get => _title;
        set
        {
            _title = value ?? string.Empty;
            Invalidate();
        }
    }

    [DefaultValue("")]
    public string IconGlyph
    {
        get => _iconGlyph;
        set
        {
            _iconGlyph = value ?? string.Empty;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color AccentColor
    {
        get => _accentColor;
        set
        {
            if (_accentColor == value) return;
            _accentColor = value;
            Invalidate();
        }
    }

    [DefaultValue(12)]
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

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.Clear(BackColor);

        Rectangle card = ClientRectangle;
        card.Width -= 1;
        card.Height -= 1;
        if (card.Width <= 0 || card.Height <= 0) return;

        Theme.DrawRounded(e.Graphics, card, CornerRadius, Theme.CardBackground, Theme.Border);

        int padding = Theme.Scale(this, 16);
        int iconSize = Theme.Scale(this, 44);
        int textLeft = padding;

        if (!string.IsNullOrWhiteSpace(IconGlyph))
        {
            Rectangle iconCircle = new(
                padding,
                (Height - iconSize) / 2,
                iconSize,
                iconSize);

            using SolidBrush iconBackground = new(Color.FromArgb(30, AccentColor));
            e.Graphics.FillEllipse(iconBackground, iconCircle);

            TextRenderer.DrawText(
                e.Graphics,
                IconGlyph,
                _iconFont,
                iconCircle,
                AccentColor,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix);

            textLeft = iconCircle.Right + Theme.Scale(this, 14);
        }

        int textWidth = Math.Max(0, Width - textLeft - padding);

        Size valueSize = TextRenderer.MeasureText(
            e.Graphics,
            string.IsNullOrEmpty(Value) ? "0" : Value,
            Theme.StatValueFont,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.SingleLine);

        int valueHeight = Math.Max(Theme.Scale(this, 44), valueSize.Height + Theme.Scale(this, 4));
        int titleHeight = Math.Max(Theme.Scale(this, 22), TextRenderer.MeasureText("Ag", Theme.StatLabelFont).Height + 2);
        int totalTextHeight = valueHeight + titleHeight;
        int textTop = Math.Max(padding, (Height - totalTextHeight) / 2);

        Rectangle valueBounds = new(textLeft, textTop, textWidth, valueHeight);
        Rectangle titleBounds = new(textLeft, valueBounds.Bottom, textWidth, titleHeight);

        TextRenderer.DrawText(
            e.Graphics,
            Value,
            Theme.StatValueFont,
            valueBounds,
            Theme.Text,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix |
            TextFormatFlags.NoPadding |
            TextFormatFlags.SingleLine);

        TextRenderer.DrawText(
            e.Graphics,
            Title,
            Theme.StatLabelFont,
            titleBounds,
            Theme.MutedText,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        pevent.Graphics.Clear(BackColor);
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        MinimumSize = new Size(Theme.Scale(this, 160), Theme.Scale(this, 96));

        if (Dock == DockStyle.None && Height < MinimumSize.Height)
        {
            Height = MinimumSize.Height;
        }

        Invalidate();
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
