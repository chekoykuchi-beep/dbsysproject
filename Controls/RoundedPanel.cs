using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// White card panel with a soft rounded border. Use Padding for inner spacing.
/// </summary>
public class RoundedPanel : Panel
{
    private int _cornerRadius = 12;
    private Color _borderColor = Theme.Border;
    private int _borderWidth = 1;

    public RoundedPanel()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Theme.CardBackground;
        Padding = new Padding(16);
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
            UpdateRegion();
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color BorderColor
    {
        get => _borderColor;
        set
        {
            if (_borderColor == value) return;
            _borderColor = value;
            Invalidate();
        }
    }

    [DefaultValue(1)]
    public int BorderWidth
    {
        get => _borderWidth;
        set
        {
            int width = Math.Max(0, value);
            if (_borderWidth == width) return;
            _borderWidth = width;
            Invalidate();
        }
    }

    protected override void OnResize(EventArgs eventargs)
    {
        base.OnResize(eventargs);
        UpdateRegion();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        base.OnPaint(e);

        if (BorderWidth <= 0 || ClientRectangle.Width <= 1 || ClientRectangle.Height <= 1)
            return;

        Rectangle rect = ClientRectangle;
        rect.Width -= 1;
        rect.Height -= 1;

        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        using System.Drawing.Drawing2D.GraphicsPath path = Theme.RoundedRect(rect, CornerRadius);
        using Pen pen = new(BorderColor, BorderWidth);
        e.Graphics.DrawPath(pen, path);
    }

    private void UpdateRegion()
    {
        if (Width <= 1 || Height <= 1 || CornerRadius <= 0)
        {
            Region? old = Region;
            Region = null;
            old?.Dispose();
            return;
        }

        using System.Drawing.Drawing2D.GraphicsPath path =
            Theme.RoundedRect(new Rectangle(0, 0, Width, Height), CornerRadius);

        Region? previous = Region;
        Region = new Region(path);
        previous?.Dispose();
    }
}
