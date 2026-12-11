using System.ComponentModel;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// Label above input plus optional helper/error text. Place inside a form layout.
/// </summary>
public class FormField : UserControl
{
    private readonly Label _label = new();
    private readonly RoundedPanel _host = new();
    private readonly Label _helper = new();
    private readonly TableLayoutPanel _layout = new();
    private Control? _field;
    private string _helperText = string.Empty;
    private string _errorText = string.Empty;
    private bool _hasError;

    public FormField()
    {
        SetStyle(
            ControlStyles.UserPaint |
            ControlStyles.AllPaintingInWmPaint |
            ControlStyles.OptimizedDoubleBuffer |
            ControlStyles.ResizeRedraw |
            ControlStyles.SupportsTransparentBackColor,
            true);

        BackColor = Color.Transparent;
        AutoSize = true;
        AutoSizeMode = AutoSizeMode.GrowAndShrink;
        Margin = new Padding(0, 0, 0, 12);

        _label.UseMnemonic = false;
        _label.AutoSize = true;
        _label.Font = Theme.FieldLabelFont;
        _label.ForeColor = Theme.Text;
        _label.Margin = new Padding(0, 0, 0, 6);

        _host.BackColor = Theme.CardBackground;
        _host.BorderColor = Theme.Border;
        _host.BorderWidth = 1;
        _host.CornerRadius = 8;
        _host.Padding = new Padding(
            Theme.Scale(this, 12),
            Theme.Scale(this, 8),
            Theme.Scale(this, 12),
            Theme.Scale(this, 8));
        _host.Height = Theme.Scale(this, 42);
        _host.Margin = new Padding(0, 0, 0, 4);
        _host.Dock = DockStyle.Top;

        _helper.UseMnemonic = false;
        _helper.AutoSize = true;
        _helper.Font = Theme.CaptionFont;
        _helper.ForeColor = Theme.MutedText;
        _helper.Visible = false;
        _helper.Margin = new Padding(0);

        _layout.Dock = DockStyle.Top;
        _layout.AutoSize = true;
        _layout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _layout.ColumnCount = 1;
        _layout.RowCount = 3;
        _layout.Margin = new Padding(0);
        _layout.Padding = new Padding(0);
        _layout.BackColor = Color.Transparent;
        _layout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100f));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _layout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        _layout.Controls.Add(_label, 0, 0);
        _layout.Controls.Add(_host, 0, 1);
        _layout.Controls.Add(_helper, 0, 2);
        Controls.Add(_layout);
    }

    [DefaultValue("")]
    public string LabelText
    {
        get => _label.Text;
        set
        {
            _label.Text = value ?? string.Empty;
            Invalidate();
        }
    }

    [Browsable(false)]
    [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
    public Control? Field
    {
        get => _field;
        set
        {
            if (ReferenceEquals(_field, value)) return;

            if (_field is not null)
            {
                _host.Controls.Remove(_field);
                _field.Dispose();
            }

            _field = value;

            if (_field is not null)
            {
                if (_field is TextBox textBox)
                {
                    textBox.BorderStyle = BorderStyle.None;
                    textBox.BackColor = Theme.CardBackground;
                    textBox.ForeColor = Theme.Text;
                    textBox.Font = Theme.BodyFont;
                }

                _field.Dock = DockStyle.Fill;
                _field.Margin = new Padding(0);
                _host.Controls.Add(_field);
            }
        }
    }

    [DefaultValue(40)]
    public int FieldHeight
    {
        get => _host.Height;
        set => _host.Height = Math.Max(0, value);
    }

    [DefaultValue("")]
    public string HelperText
    {
        get => _helperText;
        set
        {
            _helperText = value ?? string.Empty;
            UpdateHelper();
        }
    }

    [Browsable(false)]
    public bool HasError => _hasError;

    public void SetError(string? error)
    {
        _errorText = error ?? string.Empty;
        _hasError = !string.IsNullOrWhiteSpace(_errorText);
        UpdateHelper();
    }

    public void ClearError()
    {
        _hasError = false;
        _errorText = string.Empty;
        UpdateHelper();
    }

    private void UpdateHelper()
    {
        string text = _hasError ? _errorText : _helperText;
        _helper.Text = text;
        _helper.ForeColor = _hasError ? Theme.Danger : Theme.MutedText;
        _helper.Visible = !string.IsNullOrWhiteSpace(text);
        _host.BorderColor = _hasError ? Theme.Danger : Theme.Border;
    }
}
