using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

using Supabase.Postgrest;

namespace PawsAndPulseMedicalCare.Controls;

public partial class OwnersControl : UserControl
{
    private List<Owner> _all = new();
    private long? _selectedId;

    public OwnersControl()
    {
        InitializeComponent();
    }

    private async void OwnersControl_Load(object? sender, EventArgs e)
    {
        ApplyRolePermissions();
        await LoadDataAsync();
    }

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
            var response = await SupabaseService.Instance.Client.From<Owner>().Get();
            _all = response.Models.OrderBy(o => o.LastName).ThenBy(o => o.FirstName).ToList();
            ApplyFilter();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load owners: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim().ToLowerInvariant();
        var filtered = string.IsNullOrWhiteSpace(q)
            ? _all
            : _all.Where(o =>
                o.FirstName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.LastName.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Email.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Phone.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                o.Address.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(o => new
        {
            o.OwnerId,
            o.FirstName,
            o.LastName,
            o.Phone,
            o.Email,
            o.Address
        }).ToList();

        if (dgv.Columns["OwnerId"] is { } cId) cId.HeaderText = "ID";
        if (dgv.Columns["FirstName"] is { } cFn) cFn.HeaderText = "First Name";
        if (dgv.Columns["LastName"] is { } cLn) cLn.HeaderText = "Last Name";
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private void dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["OwnerId"].Value is long id)
        {
            var owner = _all.FirstOrDefault(o => o.OwnerId == id);
            if (owner == null) return;
            _selectedId = owner.OwnerId;
            txtFirstName.Text = owner.FirstName;
            txtLastName.Text = owner.LastName;
            txtPhone.Text = owner.Phone;
            txtEmail.Text = owner.Email;
            txtAddress.Text = owner.Address;
        }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        _selectedId = null;
        txtFirstName.Clear();
        txtLastName.Clear();
        txtPhone.Clear();
        txtEmail.Clear();
        txtAddress.Clear();
        dgv.ClearSelection();
        txtFirstName.Focus();
    }

    private bool ValidateInputs(out string message)
    {
        if (string.IsNullOrWhiteSpace(txtFirstName.Text)) { message = "First name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtLastName.Text)) { message = "Last name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtPhone.Text)) { message = "Phone is required."; return false; }
        var email = txtEmail.Text.Trim();
        if (string.IsNullOrWhiteSpace(email) || !email.Contains('@') || !email.Contains('.')) { message = "A valid email is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtAddress.Text)) { message = "Address is required."; return false; }
        message = string.Empty;
        return true;
    }

    private async void btnAdd_Click(object? sender, EventArgs e)
    {
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true);
            var owner = new Owner
            {
                FirstName = txtFirstName.Text.Trim(),
                LastName = txtLastName.Text.Trim(),
                Phone = txtPhone.Text.Trim(),
                Email = txtEmail.Text.Trim(),
                Address = txtAddress.Text.Trim()
            };
            await SupabaseService.Instance.Client.From<Owner>().Insert(owner);
            await LoadDataAsync();
            ClearForm();
            MessageBox.Show("Owner added successfully.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to add owner: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private async void btnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select an owner to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true);
            var owner = _all.First(o => o.OwnerId == _selectedId.Value);
            owner.FirstName = txtFirstName.Text.Trim();
            owner.LastName = txtLastName.Text.Trim();
            owner.Phone = txtPhone.Text.Trim();
            owner.Email = txtEmail.Text.Trim();
            owner.Address = txtAddress.Text.Trim();
            await SupabaseService.Instance.Client.From<Owner>().Update(owner);
            await LoadDataAsync();
            MessageBox.Show("Owner updated successfully.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to update owner: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private async void btnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select an owner to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        var confirm = MessageBox.Show("Delete the selected owner? Related pets may block deletion.", AppConfig.AppName,
            MessageBoxButtons.YesNo, MessageBoxIcon.Question);
        if (confirm != DialogResult.Yes) return;
        try
        {
            SetBusy(true);
            var owner = _all.First(o => o.OwnerId == _selectedId.Value);
            await SupabaseService.Instance.Client.From<Owner>().Delete(owner);
            await LoadDataAsync();
            ClearForm();
            MessageBox.Show("Owner deleted successfully.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to delete owner: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        pnlForm.Enabled = !busy;
        dgv.Enabled = !busy;
        txtSearch.Enabled = !busy;
    }
}