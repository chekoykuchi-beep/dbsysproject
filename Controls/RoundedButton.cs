using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Base flat rounded button with hover/pressed colours and no default border.
/// </summary>
public class RoundedButton : Button
{
    private bool _hovered;
    private bool _pressed;
    private int _cornerRadius = 8;
    private int _borderWidth;
    private Color _borderColor = Color.Transparent;
    private Color _normalBackColor = Theme.Primary;
    private Color _hoverBackColor = Theme.PrimaryDark;
    private Color _pressedBackColor = Theme.PrimaryDeep;
    private Color _disabledBackColor = ColorTranslator.FromHtml("#CBD5E1");
    private Color _disabledForeColor = Color.White;

    public RoundedButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        FlatStyle = FlatStyle.Flat;
        FlatAppearance.BorderSize = 0;
        Cursor = Cursors.Hand;
        UseMnemonic = false;
        Font = Theme.ButtonFont;
        ForeColor = Color.White;
        BackColor = Color.Transparent;
        MinimumSize = new Size(0, Theme.Scale(this, 38));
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

    [DefaultValue(0)]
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

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalBackColor
    {
        get => _normalBackColor;
        set
        {
            if (_normalBackColor == value) return;
            _normalBackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverBackColor
    {
        get => _hoverBackColor;
        set
        {
            if (_hoverBackColor == value) return;
            _hoverBackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PressedBackColor
    {
        get => _pressedBackColor;
        set
        {
            if (_pressedBackColor == value) return;
            _pressedBackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DisabledBackColor
    {
        get => _disabledBackColor;
        set
        {
            if (_disabledBackColor == value) return;
            _disabledBackColor = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color DisabledForeColor
    {
        get => _disabledForeColor;
        set
        {
            if (_disabledForeColor == value) return;
            _disabledForeColor = value;
            Invalidate();
        }
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Color background = !Enabled
            ? DisabledBackColor
            : _pressed
                ? PressedBackColor
                : _hovered
                    ? HoverBackColor
                    : NormalBackColor;

        Color foreground = Enabled ? ForeColor : DisabledForeColor;

        using System.Drawing.Drawing2D.GraphicsPath path = Theme.RoundedRect(bounds, CornerRadius);
        using SolidBrush brush = new(background);
        e.Graphics.FillPath(brush, path);

        if (BorderWidth > 0 && BorderColor.A > 0)
        {
            using Pen pen = new(BorderColor, BorderWidth);
            e.Graphics.DrawPath(pen, path);
        }

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            bounds,
            foreground,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);

        if (Focused && ShowFocusCues)
        {
            Rectangle focus = Rectangle.Inflate(bounds, -Theme.Scale(this, 4), -Theme.Scale(this, 4));
            ControlPaint.DrawFocusRectangle(e.Graphics, focus, foreground, background);
        }
    }

    protected override void OnMouseEnter(EventArgs e)
    {
        _hovered = true;
        Invalidate();
        base.OnMouseEnter(e);
    }

    protected override void OnMouseLeave(EventArgs e)
    {
        _hovered = false;
        _pressed = false;
        Invalidate();
        base.OnMouseLeave(e);
    }

    protected override void OnMouseDown(MouseEventArgs mevent)
    {
        if (mevent.Button == MouseButtons.Left)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnMouseDown(mevent);
    }

    protected override void OnMouseUp(MouseEventArgs mevent)
    {
        _pressed = false;
        Invalidate();
        base.OnMouseUp(mevent);
    }

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            _pressed = true;
            Invalidate();
        }
        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            _pressed = false;
            Invalidate();
        }
        base.OnKeyUp(e);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnForeColorChanged(EventArgs e)
    {
        Invalidate();
        base.OnForeColorChanged(e);
    }

    protected override void OnTextChanged(EventArgs e)
    {
        Invalidate();
        base.OnTextChanged(e);
    }
}
