using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls;

public partial class ManageAccountsControl : UserControl
{
    private List<Profile> _all = new();
    private List<Veterinarian> _vets = new();
    private Guid? _selectedUserId;

    public ManageAccountsControl()
    {
        InitializeComponent();
        cmbRole.SelectedIndexChanged += (_, _) => UpdateVetSelectorState();
        UpdateVetSelectorState();
    }

    private async void ManageAccountsControl_Load(object? sender, EventArgs e)
    {
        if (!Session.IsAdmin)
        {
            MessageBox.Show("Only administrators can access Manage Accounts.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            SetEnabled(false);
            return;
        }

        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            var profilesTask = SupabaseService.Instance.Client.From<Profile>().Get();
            var vetsTask = SupabaseService.Instance.Client.From<Veterinarian>().Get();
            await Task.WhenAll(profilesTask, vetsTask);

            _all = (await profilesTask).Models.OrderBy(p => p.FullName).ThenBy(p => p.Role).ToList();
            _vets = (await vetsTask).Models
                .OrderBy(v => v.LastName)
                .ThenBy(v => v.FirstName)
                .ToList();

            cmbVet.DataSource = _vets
                .Select(v => new { Id = v.VetId, Name = $"{v.FullName} ({v.Specialization})" })
                .ToList();
            cmbVet.DisplayMember = "Name";
            cmbVet.ValueMember = "Id";
            cmbVet.SelectedIndex = -1;

            ApplyFilter();
            UpdateVetSelectorState();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load profiles: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void UpdateVetSelectorState()
    {
        cmbVet.Enabled = cmbRole.SelectedItem is string role &&
            string.Equals(role, "veterinarian", StringComparison.OrdinalIgnoreCase);
    }

    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q)
            ? _all
            : _all.Where(p =>
                p.FullName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Role.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.UserId.ToString().Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        var vetsByUserId = _vets
            .Where(v => v.UserId.HasValue)
            .ToDictionary(v => v.UserId!.Value, v => v.FullName);

        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(p => new
        {
            UserId = p.UserId.ToString(),
            p.FullName,
            Role = p.Role,
            Veterinarian = p.Role == "veterinarian" && vetsByUserId.TryGetValue(p.UserId, out var vetName)
                ? vetName
                : string.Empty
        }).ToList();

        if (dgv.Columns["UserId"] is { } c1) c1.HeaderText = "User ID";
        if (dgv.Columns["FullName"] is { } c2) c2.HeaderText = "Full Name";
        if (dgv.Columns["Role"] is { } c3) c3.HeaderText = "Role";
        if (dgv.Columns["Veterinarian"] is { } c4) c4.HeaderText = "Veterinarian";
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["UserId"].Value is string idText && Guid.TryParse(idText, out var id))
        {
            var profile = _all.FirstOrDefault(p => p.UserId == id);
            if (profile == null) return;
            _selectedUserId = profile.UserId;
            txtFullName.Text = profile.FullName;
            cmbRole.SelectedItem = profile.Role;
            cmbVet.SelectedValue = _vets.FirstOrDefault(v => v.UserId == profile.UserId)?.VetId ?? -1L;
            UpdateVetSelectorState();
            lblSelectedUser.Text = $"Selected: {profile.UserId}";
        }
    }

    private async void btnUpdateRole_Click(object? sender, EventArgs e)
    {
        if (!Session.IsAdmin)
        {
            MessageBox.Show("Only administrators can update roles.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (_selectedUserId == null)
        {
            MessageBox.Show("Select a profile to update.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbRole.SelectedItem is not string role ||
            (role != "admin" && role != "user" && role != "veterinarian"))
        {
            MessageBox.Show("Select a valid role.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        var profile = _all.FirstOrDefault(p => p.UserId == _selectedUserId.Value);
        if (profile == null)
        {
            MessageBox.Show("Selected profile was not found. Refresh and try again.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        long? selectedVetId = cmbVet.SelectedValue is long vetId && vetId > 0
            ? vetId
            : null;
        var selectedVet = selectedVetId.HasValue
            ? _vets.FirstOrDefault(v => v.VetId == selectedVetId.Value)
            : null;

        if (role == "veterinarian")
        {
            if (selectedVet == null)
            {
                MessageBox.Show("Select the veterinarian record to link to this account.", AppConfig.AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                cmbVet.Focus();
                return;
            }

            if (selectedVet.UserId.HasValue && selectedVet.UserId.Value != profile.UserId)
            {
                MessageBox.Show("That veterinarian record is already linked to another account.", AppConfig.AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
        }

        if (Session.Current?.UserId == profile.UserId && !string.Equals(role, "admin", StringComparison.OrdinalIgnoreCase))
        {
            var confirmSelf = MessageBox.Show(
                "You are changing your own role away from admin. You may lose access to admin features. Continue?",
                AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
            if (confirmSelf != DialogResult.Yes) return;
        }

        try
        {
            SetBusy(true);

            foreach (var vet in _vets.Where(v =>
                         v.UserId == profile.UserId &&
                         (role != "veterinarian" || v.VetId != selectedVetId)))
            {
                vet.UserId = null;
                await SupabaseService.Instance.Client.From<Veterinarian>().Update(vet);
            }

            if (role == "veterinarian" && selectedVet != null && selectedVet.UserId != profile.UserId)
            {
                selectedVet.UserId = profile.UserId;
                await SupabaseService.Instance.Client.From<Veterinarian>().Update(selectedVet);
            }

            profile.Role = role;
            profile.FullName = txtFullName.Text.Trim();
            await SupabaseService.Instance.Client.From<Profile>().Update(profile);

            if (Session.Current?.UserId == profile.UserId)
            {
                Session.SetSession(profile, Session.CurrentOwner,
                    role == "veterinarian" ? selectedVet : null);
            }

            await LoadDataAsync();
            MessageBox.Show("Profile updated successfully.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update profile: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        pnlForm.Enabled = !busy && Session.IsAdmin;
        dgv.Enabled = !busy;
        txtSearch.Enabled = !busy;
        btnRefresh.Enabled = !busy;
    }

    private void SetEnabled(bool enabled)
    {
        pnlForm.Enabled = enabled;
        dgv.Enabled = enabled;
        txtSearch.Enabled = enabled;
        btnRefresh.Enabled = enabled;
    }
}