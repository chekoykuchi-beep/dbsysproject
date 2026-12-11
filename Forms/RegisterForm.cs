using PawsAndPulseMedicalCare.Controls;
using PawsAndPulseMedicalCare.Services;
using Supabase.Gotrue;

namespace PawsAndPulseMedicalCare.Forms;

public partial class RegisterForm : Form
{
    private readonly Dictionary<Control, FormField> _fields = new();

    public RegisterForm()
    {
        InitializeComponent();

        _fields[txtFirstName] = fieldFirstName;
        _fields[txtLastName] = fieldLastName;
        _fields[txtPhone] = fieldPhone;
        _fields[txtAddress] = fieldAddress;
        _fields[txtEmail] = fieldEmail;
        _fields[txtPassword] = fieldPassword;
        _fields[txtConfirmPassword] = fieldConfirmPassword;

        WireValidation();
        UpdatePasswordStrength();
    }

    private void RegisterForm_Load(object? sender, EventArgs e)
    {
        LoadCoverImage();
    }

    private void LoadCoverImage()
    {
        try
        {
            var candidates = new[]
            {
                Path.Combine(AppContext.BaseDirectory, "Assets", "login-cover.jpg"),
                Path.Combine(AppContext.BaseDirectory, "Assets", "login-cover.png"),
                Path.Combine(AppContext.BaseDirectory, "photos", "cover-login.png"),
                Path.Combine(AppContext.BaseDirectory, "photos", "cover-login.jpg")
            };
            var coverPath = candidates.FirstOrDefault(File.Exists);
            if (coverPath != null)
            {
                picCover.Image = Image.FromFile(coverPath);
            }
        }
        catch
        {
            // Keep the teal fallback background when no cover image is available.
        }
    }

    private void WireValidation()
    {
        foreach (var pair in _fields)
        {
            Control input = pair.Key;
            if (input == txtPassword) continue;

            input.TextChanged += (_, _) => ValidateField(input, showEmptyError: false);
            input.Leave += (_, _) => ValidateField(input, showEmptyError: true);
        }

        txtPassword.TextChanged += (_, _) =>
        {
            ValidateField(txtPassword, showEmptyError: false);
            if (txtConfirmPassword.TextLength > 0)
            {
                ValidateField(txtConfirmPassword, showEmptyError: false);
            }
            UpdatePasswordStrength();
        };
        txtPassword.Leave += (_, _) => ValidateField(txtPassword, showEmptyError: true);
    }

    private void ValidateField(Control input, bool showEmptyError)
    {
        if (!_fields.TryGetValue(input, out FormField? field)) return;

        string value = input == txtPassword || input == txtConfirmPassword
            ? input.Text
            : input.Text.Trim();
        string? error = null;

        if (string.IsNullOrWhiteSpace(value))
        {
            if (showEmptyError)
            {
                error = input == txtFirstName ? "First name is required."
                    : input == txtLastName ? "Last name is required."
                    : input == txtPhone ? "Phone is required."
                    : input == txtAddress ? "Address is required."
                    : input == txtEmail ? "A valid email is required."
                    : input == txtPassword ? "Password must be at least 8 characters."
                    : input == txtConfirmPassword ? "Please confirm your password."
                    : null;
            }
        }
        else if (input == txtEmail && (!value.Contains('@') || !value.Contains('.')))
        {
            error = "A valid email is required.";
        }
        else if (input == txtPassword && value.Length < 8)
        {
            error = "Password must be at least 8 characters.";
        }
        else if (input == txtConfirmPassword &&
                 !string.Equals(value, txtPassword.Text, StringComparison.Ordinal))
        {
            error = "Passwords do not match.";
        }

        if (string.IsNullOrWhiteSpace(error))
        {
            field.ClearError();
        }
        else
        {
            field.SetError(error);
        }

        if (_fields.Values.All(f => !f.HasError) &&
            !string.IsNullOrWhiteSpace(lblStatus.Text) &&
            lblStatus.ForeColor == Theme.Danger)
        {
            lblStatus.Text = string.Empty;
            lblStatus.ForeColor = Theme.MutedText;
        }
    }

    private void UpdatePasswordStrength()
    {
        string password = txtPassword.Text;

        if (password.Length == 0)
        {
            fieldPassword.HelperText = "Use at least 8 characters.";
            return;
        }

        if (password.Length < 8)
        {
            fieldPassword.HelperText = "Too short — use at least 8 characters.";
            return;
        }

        int score = 0;
        if (password.Length >= 12) score++;
        if (password.Any(char.IsDigit)) score++;
        if (password.Any(ch => !char.IsLetterOrDigit(ch))) score++;
        if (password.Any(char.IsUpper) && password.Any(char.IsLower)) score++;

        fieldPassword.HelperText = score >= 3
            ? "Strong password."
            : score == 2
                ? "Good password."
                : "Add a number, symbol, or uppercase letter.";
    }

    private async void btnRegister_Click(object? sender, EventArgs e)
    {
        ClearErrors();
        lblStatus.Text = string.Empty;
        lblStatus.ForeColor = Theme.MutedText;

        var firstName = txtFirstName.Text.Trim();
        var lastName = txtLastName.Text.Trim();
        var phone = txtPhone.Text.Trim();
        var address = txtAddress.Text.Trim();
        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text;
        var confirm = txtConfirmPassword.Text;

        if (string.IsNullOrWhiteSpace(firstName)) { Warn("First name is required.", txtFirstName); return; }
        if (string.IsNullOrWhiteSpace(lastName)) { Warn("Last name is required.", txtLastName); return; }
        if (string.IsNullOrWhiteSpace(phone)) { Warn("Phone is required.", txtPhone); return; }
        if (string.IsNullOrWhiteSpace(address)) { Warn("Address is required.", txtAddress); return; }
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.')) { Warn("A valid email is required.", txtEmail); return; }
        if (string.IsNullOrWhiteSpace(password) || password.Length < 8) { Warn("Password must be at least 8 characters.", txtPassword); return; }
        if (password != confirm) { Warn("Passwords do not match.", txtConfirmPassword); return; }

        SetBusy(true, "Creating account...");
        try
        {
            await SupabaseService.Instance.InitializeAsync();
            var options = new SignUpOptions
            {
                Data = new Dictionary<string, object>
                {
                    ["first_name"] = firstName,
                    ["last_name"] = lastName,
                    ["phone"] = phone,
                    ["address"] = address,
                    ["full_name"] = $"{firstName} {lastName}".Trim()
                }
            };

#pragma warning disable CS0618
            var session = await SupabaseService.Instance.Client.Auth.SignUp(email, password, options);
#pragma warning restore CS0618
            if (session?.User == null)
            {
                MessageBox.Show("Account was created. Please verify your email if required, then sign in.", AppConfig.AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Account created successfully. You can now sign in.", AppConfig.AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Information);
            }

            DialogResult = DialogResult.OK;
            Close();
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Registration failed.";
            lblStatus.ForeColor = Theme.Danger;
            MessageBox.Show($"Registration failed: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void Warn(string message, Control focus)
    {
        if (_fields.TryGetValue(focus, out FormField? field))
        {
            field.SetError(message);
        }

        lblStatus.Text = message;
        lblStatus.ForeColor = Theme.Danger;
        focus.Focus();
    }

    private void ClearErrors()
    {
        foreach (FormField field in _fields.Values)
        {
            field.ClearError();
        }
    }

    private void lnkBackToLogin_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        DialogResult = DialogResult.Cancel;
        Close();
    }

    private void btnTogglePassword_Click(object? sender, EventArgs e)
    {
        TogglePassword(txtPassword, btnTogglePassword);
    }

    private void btnToggleConfirmPassword_Click(object? sender, EventArgs e)
    {
        TogglePassword(txtConfirmPassword, btnToggleConfirmPassword);
    }

    private static void TogglePassword(TextBox input, Button button)
    {
        bool showPassword = input.UseSystemPasswordChar;
        input.UseSystemPasswordChar = !showPassword;
        button.ForeColor = showPassword ? Theme.Primary : Theme.MutedText;
        button.AccessibleName = showPassword ? "Hide password" : "Show password";
        input.Focus();
        input.SelectionStart = input.TextLength;
    }

    private void RegisterForm_KeyDown(object? sender, KeyEventArgs e)
    {
        if (e.KeyCode == Keys.Escape)
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }
    }

    private void SetBusy(bool busy, string? status = null)
    {
        foreach (Control c in pnlForm.Controls) c.Enabled = !busy;
        btnTogglePassword.Enabled = !busy;
        btnToggleConfirmPassword.Enabled = !busy;
        btnRegister.Text = busy
            ? (string.IsNullOrWhiteSpace(status) ? "Please wait..." : status)
            : "Create account";
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;

        if (!string.IsNullOrWhiteSpace(status))
        {
            lblStatus.Text = status;
            lblStatus.ForeColor = Theme.MutedText;
        }
        else if (!busy && lblStatus.Text == "Creating account...")
        {
            lblStatus.Text = string.Empty;
        }
    }
}
