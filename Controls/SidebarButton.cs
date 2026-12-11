using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Dark-sidebar navigation button with icon, active highlight bar and hover state.
/// Set IconGlyph to a Segoe MDL2 Assets glyph, or assign Image instead.
/// </summary>
public class SidebarButton : Control
{
    private const int RowHeight = 46;

    private bool _hovered;
    private bool _pressed;
    private bool _isActive;
    private int _cornerRadius = 8;
    private string _iconGlyph = string.Empty;
    private Image? _image;
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 13f, FontStyle.Regular, GraphicsUnit.Point);

    public SidebarButton()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.Selectable,
            true);
        SetStyle(ControlStyles.SupportsTransparentBackColor, false);

        AccessibleRole = AccessibleRole.PushButton;
        TabStop = true;
        Cursor = Cursors.Hand;
        Font = Theme.CreateFont(10f);
        ForeColor = Theme.SidebarText;
        BackColor = Theme.PrimaryDeep;
        Size = new Size(Theme.Scale(this, 200), Theme.Scale(this, RowHeight));
        MinimumSize = new Size(0, Theme.Scale(this, RowHeight));
    }

    [DefaultValue(false)]
    public bool IsActive
    {
        get => _isActive;
        set
        {
            if (_isActive == value) return;
            _isActive = value;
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

    [DefaultValue(null)]
    public Image? Image
    {
        get => _image;
        set
        {
            if (ReferenceEquals(_image, value)) return;
            _image = value;
            Invalidate();
        }
    }

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalBackColor { get; set; } = Theme.PrimaryDeep;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveBackColor { get; set; } = Color.FromArgb(0x0F, 0x76, 0x6E);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverBackColor { get; set; } = Color.FromArgb(0x11, 0x5E, 0x59);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color PressedBackColor { get; set; } = Color.FromArgb(0x11, 0x5E, 0x59);

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveAccentColor { get; set; } = Theme.SidebarAccent;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveTextColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color HoverTextColor { get; set; } = Color.White;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalTextColor { get; set; } = Theme.SidebarText;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color NormalIconColor { get; set; } = Theme.SidebarMuted;

    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Color ActiveIconColor { get; set; } = Color.White;

    public override Size GetPreferredSize(Size proposedSize)
    {
        int width = proposedSize.Width > 0
            ? proposedSize.Width
            : Width > 0
                ? Width
                : Theme.Scale(this, 200);

        return new Size(width, Theme.Scale(this, RowHeight));
    }

    public void PerformClick()
    {
        if (!Enabled) return;
        OnClick(EventArgs.Empty);
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;
        e.Graphics.Clear(NormalBackColor);

        int sideInset = Theme.Scale(this, 8);
        Rectangle background = new(
            sideInset,
            Theme.Scale(this, 3),
            Math.Max(0, Width - sideInset * 2),
            Math.Max(0, Height - Theme.Scale(this, 6)));

        Color backgroundColour = _isActive
            ? ActiveBackColor
            : _pressed
                ? PressedBackColor
                : _hovered
                    ? HoverBackColor
                    : NormalBackColor;

        if (background.Width > 0 && background.Height > 0)
        {
            Theme.FillRounded(e.Graphics, background, CornerRadius, backgroundColour);
        }

        if (_isActive)
        {
            int barWidth = Theme.Scale(this, 4);
            int barHeight = Theme.Scale(this, 24);
            Rectangle bar = new(
                0,
                (Height - barHeight) / 2,
                barWidth,
                barHeight);
            Theme.FillRounded(e.Graphics, bar, Theme.Scale(this, 2), ActiveAccentColor);
        }

        Color textColour = !Enabled
            ? Theme.SidebarMuted
            : _isActive
                ? ActiveTextColor
                : _hovered
                    ? HoverTextColor
                    : NormalTextColor;

        Color iconColour = !Enabled
            ? Theme.SidebarMuted
            : _isActive
                ? ActiveIconColor
                : _hovered
                    ? HoverTextColor
                    : NormalIconColor;

        int left = Theme.Scale(this, 20);
        int iconSize = Theme.Scale(this, 20);
        int gap = Theme.Scale(this, 10);
        Rectangle iconBounds = new(left, (Height - iconSize) / 2, iconSize, iconSize);

        if (!string.IsNullOrWhiteSpace(IconGlyph))
        {
            TextRenderer.DrawText(
                e.Graphics,
                IconGlyph,
                _iconFont,
                iconBounds,
                iconColour,
                TextFormatFlags.HorizontalCenter |
                TextFormatFlags.VerticalCenter |
                TextFormatFlags.NoPrefix);
        }
        else if (Image is not null)
        {
            e.Graphics.DrawImage(Image, iconBounds);
        }

        int textLeft = string.IsNullOrWhiteSpace(IconGlyph) && Image is null
            ? left
            : iconBounds.Right + gap;

        Rectangle textBounds = new(
            textLeft,
            0,
            Math.Max(0, Width - textLeft - Theme.Scale(this, 12)),
            Height);

        TextRenderer.DrawText(
            e.Graphics,
            Text,
            Font,
            textBounds,
            textColour,
            TextFormatFlags.Left |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);

        if (Focused && ShowFocusCues)
        {
            Rectangle focus = Rectangle.Inflate(background, -Theme.Scale(this, 2), -Theme.Scale(this, 2));
            ControlPaint.DrawFocusRectangle(e.Graphics, focus, textColour, Color.Transparent);
        }
    }

    protected override void OnPaintBackground(PaintEventArgs pevent)
    {
        pevent.Graphics.Clear(NormalBackColor);
    }

    protected override void OnHandleCreated(EventArgs e)
    {
        base.OnHandleCreated(e);
        MinimumSize = new Size(0, Theme.Scale(this, RowHeight));

        if (Dock == DockStyle.None && Height < MinimumSize.Height)
        {
            Height = MinimumSize.Height;
        }
    }

    protected override void OnDpiChangedAfterParent(EventArgs e)
    {
        base.OnDpiChangedAfterParent(e);
        MinimumSize = new Size(0, Theme.Scale(this, RowHeight));

        if (Dock == DockStyle.None)
        {
            Height = Theme.Scale(this, RowHeight);
        }

        Invalidate();
    }

    protected override bool IsInputKey(Keys keyData) => keyData switch
    {
        Keys.Space or Keys.Enter => true,
        _ => base.IsInputKey(keyData)
    };

    protected override void OnKeyDown(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Enter)
        {
            PerformClick();
            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        if (e.KeyCode == Keys.Space)
        {
            _pressed = true;
            Invalidate();
            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        base.OnKeyDown(e);
    }

    protected override void OnKeyUp(KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Space)
        {
            if (_pressed)
            {
                _pressed = false;
                Invalidate();
                PerformClick();
            }

            e.Handled = true;
            e.SuppressKeyPress = true;
            return;
        }

        base.OnKeyUp(e);
    }

    protected override void OnGotFocus(EventArgs e)
    {
        Invalidate();
        base.OnGotFocus(e);
    }

    protected override void OnLostFocus(EventArgs e)
    {
        _pressed = false;
        Invalidate();
        base.OnLostFocus(e);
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
            Focus();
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

    protected override void OnEnabledChanged(EventArgs e)
    {
        Invalidate();
        base.OnEnabledChanged(e);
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
