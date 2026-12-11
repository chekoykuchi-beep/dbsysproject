using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Rounded paw brand mark. Used on the login cover and inside the login card.
/// </summary>
public class BrandMark : Control
{
    private Color _markColor = Theme.Primary;
    private Color _glyphColor = Color.White;
    private int _cornerRadius = 16;

    public BrandMark()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        Size = new Size(56, 56);
        MinimumSize = new Size(32, 32);
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color MarkColor
    {
        get => _markColor;
        set
        {
            if (_markColor == value) return;
            _markColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color GlyphColor
    {
        get => _glyphColor;
        set
        {
            if (_glyphColor == value) return;
            _glyphColor = value;
            Invalidate();
        }
    }

    [DefaultValue(16)]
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

        Rectangle bounds = new(0, 0, Width - 1, Height - 1);
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Theme.FillRounded(e.Graphics, bounds, CornerRadius, MarkColor);

        float size = Math.Min(bounds.Width, bounds.Height);
        float left = (bounds.Width - size) / 2f;
        float top = (bounds.Height - size) / 2f;

        using SolidBrush brush = new(GlyphColor);

        RectangleF pad = new(
            left + size * 0.33f,
            top + size * 0.47f,
            size * 0.34f,
            size * 0.30f);
        e.Graphics.FillEllipse(brush, pad);

        float toe = size * 0.16f;
        e.Graphics.FillEllipse(brush, new RectangleF(
            left + size * 0.17f, top + size * 0.34f, toe, toe * 0.92f));
        e.Graphics.FillEllipse(brush, new RectangleF(
            left + size * 0.33f, top + size * 0.24f, toe, toe * 0.92f));
        e.Graphics.FillEllipse(brush, new RectangleF(
            left + size * 0.50f, top + size * 0.24f, toe, toe * 0.92f));
        e.Graphics.FillEllipse(brush, new RectangleF(
            left + size * 0.66f, top + size * 0.34f, toe, toe * 0.92f));
    }
}
