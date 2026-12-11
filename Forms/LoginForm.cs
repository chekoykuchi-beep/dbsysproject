using PawsAndPulseMedicalCare.Controls;
using PawsAndPulseMedicalCare.Forms.Admin;
using PawsAndPulseMedicalCare.Forms.Client;
using PawsAndPulseMedicalCare.Services;
using Supabase.Gotrue.Exceptions;

namespace PawsAndPulseMedicalCare.Forms;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }

    private async void LoginForm_Load(object? sender, EventArgs e)
    {
        LoadCoverImage();
        SetBusy(true, "Connecting...");
        try
        {
            await SupabaseService.Instance.InitializeAsync();
            lblStatus.Text = "Ready. Please sign in.";
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Unable to connect to Supabase.";
            MessageBox.Show($"Connection failed: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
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
                Path.Combine(AppContext.BaseDirectory, "photos", "cover-login.jpg"),
                Path.Combine(AppDomain.CurrentDomain.BaseDirectory, "Assets", "login-cover.png"),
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

    private async void btnLogin_Click(object? sender, EventArgs e)
    {
        var email = txtEmail.Text.Trim();
        var password = txtPassword.Text;

        if (string.IsNullOrWhiteSpace(email))
        {
            MessageBox.Show("Email is required.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        if (!email.Contains('@') || !email.Contains('.'))
        {
            MessageBox.Show("Please enter a valid email address.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtEmail.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(password))
        {
            MessageBox.Show("Password is required.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtPassword.Focus();
            return;
        }

        SetBusy(true, "Signing in...");
        try
        {
            await SupabaseService.Instance.InitializeAsync();
            var session = await SupabaseService.Instance.Client.Auth.SignIn(email, password);

            if (session?.User == null)
            {
                ShowInvalidCredentials();
                return;
            }

            await SupabaseService.Instance.LoadCurrentSessionAsync();

            Hide();
            Form mainForm = Session.IsAdmin || Session.IsVeterinarian
                ? new AdminMainForm()
                : new ClientMainForm();
            using (mainForm)
            {
                mainForm.ShowDialog();
            }

            try { await SupabaseService.Instance.Client.Auth.SignOut(); } catch { /* ignore */ }
            Session.Clear();
            txtPassword.Clear();
            lblStatus.Text = "Signed out.";
            Show();
            txtPassword.Focus();
        }
        catch (Exception ex)
        {
            ShowLoginError(ex);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ShowLoginError(Exception ex)
    {
        if (ex is GotrueException authEx)
        {
            switch (authEx.ErrorCode)
            {
                case "invalid_credentials":
                case "user_not_found":
                    ShowInvalidCredentials();
                    return;
                case "email_not_confirmed":
                    MessageBox.Show(
                        "Your email is not confirmed yet.\r\n\r\nPlease check your inbox and confirm your account, then try again.",
                        AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
                    return;
                case "over_request_rate_limit":
                case "over_email_send_rate_limit":
                    MessageBox.Show(
                        "Too many sign-in attempts. Please wait a moment and try again.",
                        AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                case "user_banned":
                    MessageBox.Show(
                        "This account has been disabled. Please contact the administrator.",
                        AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
            }
        }

        if (ex.Message.Contains("Invalid login credentials", StringComparison.OrdinalIgnoreCase))
        {
            ShowInvalidCredentials();
            return;
        }

        if (ex.Message.Contains("Email not confirmed", StringComparison.OrdinalIgnoreCase))
        {
            MessageBox.Show(
                "Your email is not confirmed yet.\r\n\r\nPlease check your inbox and confirm your account, then try again.",
                AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            return;
        }

        MessageBox.Show(
            "Unable to sign in right now. Please check your connection and try again.",
            AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void ShowInvalidCredentials()
    {
        MessageBox.Show(
            "Incorrect email or password.\r\n\r\nIf you don't have an account yet, click \"Create Account\".",
            AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
    }

    private void lnkCreateAccount_LinkClicked(object? sender, LinkLabelLinkClickedEventArgs e)
    {
        using var register = new RegisterForm();
        var result = register.ShowDialog(this);
        if (result == DialogResult.OK)
        {
            lblStatus.Text = "Account created. Please sign in.";
        }
    }

    private void btnTogglePassword_Click(object? sender, EventArgs e)
    {
        bool showPassword = txtPassword.UseSystemPasswordChar;
        txtPassword.UseSystemPasswordChar = !showPassword;
        btnTogglePassword.ForeColor = showPassword ? Theme.Primary : Theme.MutedText;
        btnTogglePassword.AccessibleName = showPassword ? "Hide password" : "Show password";
        txtPassword.Focus();
        txtPassword.SelectionStart = txtPassword.TextLength;
    }

    private void SetBusy(bool busy, string? status = null)
    {
        txtEmail.Enabled = !busy;
        txtPassword.Enabled = !busy;
        btnLogin.Enabled = !busy;
        btnTogglePassword.Enabled = !busy;
        lnkCreateAccount.Enabled = !busy;
        btnLogin.Text = busy
            ? (string.IsNullOrWhiteSpace(status) ? "Please wait..." : status)
            : "Login";
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        if (!string.IsNullOrWhiteSpace(status))
            lblStatus.Text = status;
        else if (!busy && lblStatus.Text == "Signing in...")
            lblStatus.Text = string.Empty;
    }
}