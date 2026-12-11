using System.ComponentModel;
using System.Diagnostics.CodeAnalysis;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Rounded search field with magnifier glyph and placeholder text.
/// </summary>
public class SearchBox : UserControl
{
    private readonly TextBox _textBox = new();
    private readonly Font _iconFont = new("Segoe MDL2 Assets", 11f, FontStyle.Regular, GraphicsUnit.Point);
    private bool _focused;

    public SearchBox()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        TabStop = false;
        Height = Theme.Scale(this, 38);
        MinimumSize = new Size(Theme.Scale(this, 160), Theme.Scale(this, 36));

        _textBox.BorderStyle = BorderStyle.None;
        _textBox.Font = Theme.BodyFont;
        _textBox.ForeColor = Theme.Text;
        _textBox.BackColor = Theme.CardBackground;
        _textBox.PlaceholderText = "Search...";
        _textBox.TextChanged += TextBox_TextChanged;
        _textBox.Enter += TextBox_Enter;
        _textBox.Leave += TextBox_Leave;
        Controls.Add(_textBox);
    }

    [Browsable(true)]
    [DefaultValue("Search...")]
    public string PlaceholderText
    {
        get => _textBox.PlaceholderText;
        set
        {
            _textBox.PlaceholderText = value ?? string.Empty;
            Invalidate();
        }
    }

    [Browsable(true)]
    [AllowNull]
    public override string Text
    {
        get => _textBox.Text;
        set => _textBox.Text = value ?? string.Empty;
    }

    [Browsable(false)]
    public TextBox Input => _textBox;

    [DefaultValue(false)]
    public bool ReadOnly
    {
        get => _textBox.ReadOnly;
        set => _textBox.ReadOnly = value;
    }

    [DefaultValue(32767)]
    public int MaxLength
    {
        get => _textBox.MaxLength;
        set => _textBox.MaxLength = value;
    }

    public new bool Focus() => _textBox.Focus();

    public void SelectAll() => _textBox.SelectAll();

    protected override void OnResize(EventArgs e)
    {
        base.OnResize(e);
        LayoutTextBox();
        Invalidate();
    }

    protected override void OnPaint(PaintEventArgs e)
    {
        e.Graphics.SmoothingMode = System.Drawing.Drawing2D.SmoothingMode.AntiAlias;

        Rectangle bounds = ClientRectangle;
        bounds.Width -= 1;
        bounds.Height -= 1;
        if (bounds.Width <= 0 || bounds.Height <= 0) return;

        Color borderColor = _focused ? Theme.Primary : Theme.Border;
        Theme.DrawRounded(
            e.Graphics,
            bounds,
            Theme.Scale(this, 8),
            Theme.CardBackground,
            borderColor,
            _focused ? 1.5f : 1f);

        int iconSize = Theme.Scale(this, 18);
        Rectangle iconBounds = new(
            Theme.Scale(this, 12),
            (Height - iconSize) / 2,
            iconSize,
            iconSize);

        TextRenderer.DrawText(
            e.Graphics,
            "\uE721",
            _iconFont,
            iconBounds,
            _focused ? Theme.Primary : Theme.MutedText,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.NoPrefix);
    }

    protected override void OnEnabledChanged(EventArgs e)
    {
        _textBox.Enabled = Enabled;
        Invalidate();
        base.OnEnabledChanged(e);
    }

    protected override void OnFontChanged(EventArgs e)
    {
        base.OnFontChanged(e);
        if (_textBox.Font != Font)
        {
            _textBox.Font = Font;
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

    private void LayoutTextBox()
    {
        int left = Theme.Scale(this, 38);
        int right = Theme.Scale(this, 12);
        int width = Math.Max(0, Width - left - right);
        int top = (Height - _textBox.PreferredHeight) / 2;
        _textBox.SetBounds(left, top, width, _textBox.PreferredHeight);
    }

    private void TextBox_TextChanged(object? sender, EventArgs e)
    {
        OnTextChanged(EventArgs.Empty);
    }

    private void TextBox_Enter(object? sender, EventArgs e)
    {
        _focused = true;
        Invalidate();
    }

    private void TextBox_Leave(object? sender, EventArgs e)
    {
        _focused = false;
        Invalidate();
    }
}
