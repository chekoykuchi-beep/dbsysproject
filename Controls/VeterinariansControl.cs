using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class VeterinariansControl : UserControl
{
    private List<Veterinarian> _all = new();
    private long? _selectedId;
    public VeterinariansControl() { InitializeComponent(); }
    private async void VeterinariansControl_Load(object? s, EventArgs e)
    {
        ApplyRolePermissions();
        await LoadDataAsync();
    }

        private bool CanEditRecords => Session.IsAdmin;

    private void ApplyRolePermissions()
    {
        var isAdmin = Session.IsAdmin;
        btnDelete.Visible = isAdmin;
        btnDelete.Enabled = isAdmin;
    }

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            var res = await SupabaseService.Instance.Client.From<Veterinarian>().Get();
            _all = res.Models.OrderBy(v => v.LastName).ThenBy(v => v.FirstName).ToList();
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load veterinarians: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(v =>
            v.FirstName.Contains(q, StringComparison.OrdinalIgnoreCase) || v.LastName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            v.Specialization.Contains(q, StringComparison.OrdinalIgnoreCase) || v.LicenseNo.Contains(q, StringComparison.OrdinalIgnoreCase) || v.Phone.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(v => new { v.VetId, v.FirstName, v.LastName, v.Specialization, v.LicenseNo, v.Phone }).ToList();
        if (dgv.Columns["VetId"] is { } c) c.HeaderText = "ID";
    }

    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["VetId"].Value is long id)
        {
            var v = _all.FirstOrDefault(x => x.VetId == id); if (v == null) return;
            _selectedId = v.VetId; txtFirstName.Text = v.FirstName; txtLastName.Text = v.LastName;
            txtSpecialization.Text = v.Specialization; txtLicense.Text = v.LicenseNo; txtPhone.Text = v.Phone;
        }
    }
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; txtFirstName.Clear(); txtLastName.Clear(); txtSpecialization.Clear(); txtLicense.Clear(); txtPhone.Clear(); dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (string.IsNullOrWhiteSpace(txtFirstName.Text)) { msg = "First name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtLastName.Text)) { msg = "Last name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtSpecialization.Text)) { msg = "Specialization is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtLicense.Text)) { msg = "License number is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtPhone.Text)) { msg = "Phone is required."; return false; }
        msg = ""; return true;
    }
    private async void btnAdd_Click(object? s, EventArgs e)
    {
        if (!CanEditRecords) { MessageBox.Show("Only administrators can modify this module.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true);
            await SupabaseService.Instance.Client.From<Veterinarian>().Insert(new Veterinarian { FirstName = txtFirstName.Text.Trim(), LastName = txtLastName.Text.Trim(), Specialization = txtSpecialization.Text.Trim(), LicenseNo = txtLicense.Text.Trim(), Phone = txtPhone.Text.Trim() });
            await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty);
            MessageBox.Show("Veterinarian added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to add veterinarian: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnEdit_Click(object? s, EventArgs e)
    {
        if (!CanEditRecords) { MessageBox.Show("Only administrators can modify this module.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a veterinarian to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true); var v = _all.First(x => x.VetId == _selectedId.Value);
            v.FirstName = txtFirstName.Text.Trim(); v.LastName = txtLastName.Text.Trim(); v.Specialization = txtSpecialization.Text.Trim(); v.LicenseNo = txtLicense.Text.Trim(); v.Phone = txtPhone.Text.Trim();
            await SupabaseService.Instance.Client.From<Veterinarian>().Update(v); await LoadDataAsync();
            MessageBox.Show("Veterinarian updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to update veterinarian: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnDelete_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete records.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a veterinarian to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete selected veterinarian? Related records may block deletion.", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Veterinarian>().Delete(_all.First(x => x.VetId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Veterinarian deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to delete veterinarian: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}