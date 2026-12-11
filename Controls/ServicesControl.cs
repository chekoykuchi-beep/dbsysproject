using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class ServicesControl : UserControl
{
    private List<Service> _all = new();
    private long? _selectedId;
    public ServicesControl() { InitializeComponent(); }
    private async void ServicesControl_Load(object? s, EventArgs e)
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
            var res = await SupabaseService.Instance.Client.From<Service>().Get();
            _all = res.Models.OrderBy(x => x.ServiceName).ToList();
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load services: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(x => x.ServiceName.Contains(q, StringComparison.OrdinalIgnoreCase) || x.Description.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(x => new { x.ServiceId, x.ServiceName, x.Description, x.Price }).ToList();
        if (dgv.Columns["ServiceId"] is { } c1) c1.HeaderText = "ID";
        if (dgv.Columns["ServiceName"] is { } c2) c2.HeaderText = "Service";
    }

    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["ServiceId"].Value is long id)
        {
            var x = _all.FirstOrDefault(i => i.ServiceId == id); if (x == null) return;
            _selectedId = x.ServiceId; txtName.Text = x.ServiceName; txtDescription.Text = x.Description; numPrice.Value = x.Price;
        }
    }
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; txtName.Clear(); txtDescription.Clear(); numPrice.Value = 0; dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (string.IsNullOrWhiteSpace(txtName.Text)) { msg = "Service name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtDescription.Text)) { msg = "Description is required."; return false; }
        if (numPrice.Value < 0) { msg = "Price cannot be negative."; return false; }
        msg = ""; return true;
    }
    private async void btnAdd_Click(object? s, EventArgs e)
    {
        if (!CanEditRecords) { MessageBox.Show("Only administrators can modify this module.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Service>().Insert(new Service { ServiceName = txtName.Text.Trim(), Description = txtDescription.Text.Trim(), Price = numPrice.Value }); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Service added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to add service: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnEdit_Click(object? s, EventArgs e)
    {
        if (!CanEditRecords) { MessageBox.Show("Only administrators can modify this module.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a service to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); var x = _all.First(i => i.ServiceId == _selectedId.Value); x.ServiceName = txtName.Text.Trim(); x.Description = txtDescription.Text.Trim(); x.Price = numPrice.Value; await SupabaseService.Instance.Client.From<Service>().Update(x); await LoadDataAsync(); MessageBox.Show("Service updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to update service: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnDelete_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete records.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a service to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete selected service? Related appointments may block deletion.", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Service>().Delete(_all.First(i => i.ServiceId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Service deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to delete service: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}