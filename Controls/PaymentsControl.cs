using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class PaymentsControl : UserControl
{
    private List<Payment> _all = new(); private List<Appointment> _appointments = new(); private List<Pet> _pets = new();
    private long? _selectedId;
    public PaymentsControl() { InitializeComponent(); }
    private async void PaymentsControl_Load(object? s, EventArgs e)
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
    private async Task LoadLookupsAsync()
    {
        var appts = await SupabaseService.Instance.Client.From<Appointment>().Get();
        var pets = await SupabaseService.Instance.Client.From<Pet>().Get();
        _appointments = appts.Models.OrderByDescending(a => a.AppointmentDate).ToList(); _pets = pets.Models.ToList();
        cmbAppointment.DataSource = _appointments.Select(a => new { Id = a.AppointmentId, Name = $"#{a.AppointmentId} - {PetName(a.PetId)} ({a.AppointmentDate.ToLocalTime():yyyy-MM-dd})" }).ToList();
        cmbAppointment.DisplayMember = "Name"; cmbAppointment.ValueMember = "Id"; cmbAppointment.SelectedIndex = -1;
    }
    private string PetName(long petId) => _pets.FirstOrDefault(p => p.PetId == petId)?.Name ?? $"Pet {petId}";
    private string ApptLabel(long apptId) { var a = _appointments.FirstOrDefault(x => x.AppointmentId == apptId); return a == null ? apptId.ToString() : $"#{a.AppointmentId} - {PetName(a.PetId)}"; }
    private async Task LoadDataAsync()
    {
        try { SetBusy(true); await LoadLookupsAsync(); var res = await SupabaseService.Instance.Client.From<Payment>().Get(); _all = res.Models.OrderByDescending(x => x.PaymentId).ToList(); ApplyFilter(); }
        catch (Exception ex) { MessageBox.Show($"Failed to load payments: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(p => ApptLabel(p.AppointmentId).Contains(q, StringComparison.OrdinalIgnoreCase) || p.PaymentMethod.Contains(q, StringComparison.OrdinalIgnoreCase) || p.PaymentStatus.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(p => new { p.PaymentId, Appointment = ApptLabel(p.AppointmentId), p.Amount, Method = p.PaymentMethod, Status = p.PaymentStatus, Date = p.PaymentDate?.ToLocalTime().ToString("yyyy-MM-dd HH:mm") }).ToList();
        if (dgv.Columns["PaymentId"] is { } c) c.HeaderText = "ID";
    }
    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["PaymentId"].Value is long id)
        {
            var p = _all.FirstOrDefault(x => x.PaymentId == id); if (p == null) return;
            _selectedId = p.PaymentId; cmbAppointment.SelectedValue = p.AppointmentId; numAmount.Value = p.Amount; cmbMethod.SelectedItem = p.PaymentMethod; cmbStatus.SelectedItem = p.PaymentStatus;
            chkDate.Checked = p.PaymentDate.HasValue; dtpDate.Value = p.PaymentDate?.ToLocalTime() ?? DateTime.Now;
        }
    }
    private void chkDate_CheckedChanged(object? s, EventArgs e) => dtpDate.Enabled = chkDate.Checked;
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; cmbAppointment.SelectedIndex = -1; numAmount.Value = 0; cmbMethod.SelectedIndex = -1; cmbStatus.SelectedIndex = -1; chkDate.Checked = false; dtpDate.Value = DateTime.Now; dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (cmbAppointment.SelectedValue is not long) { msg = "Select an appointment."; return false; }
        if (numAmount.Value < 0) { msg = "Amount cannot be negative."; return false; }
        if (cmbMethod.SelectedItem is not string) { msg = "Select a payment method."; return false; }
        if (cmbStatus.SelectedItem is not string) { msg = "Select a payment status."; return false; }
        msg = ""; return true;
    }
    private Payment Build() => new() { AppointmentId = (long)cmbAppointment.SelectedValue!, Amount = numAmount.Value, PaymentMethod = cmbMethod.SelectedItem!.ToString()!, PaymentStatus = cmbStatus.SelectedItem!.ToString()!, PaymentDate = chkDate.Checked ? DateTime.SpecifyKind(dtpDate.Value, DateTimeKind.Local).ToUniversalTime() : null };
    private async void btnAdd_Click(object? s, EventArgs e) { if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } try { SetBusy(true); await SupabaseService.Instance.Client.From<Payment>().Insert(Build()); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Payment added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to add payment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private async void btnEdit_Click(object? s, EventArgs e) { if (_selectedId == null) { MessageBox.Show("Select a payment to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } try { SetBusy(true); var p = _all.First(x => x.PaymentId == _selectedId.Value); var b = Build(); p.AppointmentId = b.AppointmentId; p.Amount = b.Amount; p.PaymentMethod = b.PaymentMethod; p.PaymentStatus = b.PaymentStatus; p.PaymentDate = b.PaymentDate; await SupabaseService.Instance.Client.From<Payment>().Update(p); await LoadDataAsync(); MessageBox.Show("Payment updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to update payment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private async void btnDelete_Click(object? s, EventArgs e) { if (_selectedId == null) { MessageBox.Show("Select a payment to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (MessageBox.Show("Delete selected payment?", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return; try { SetBusy(true); await SupabaseService.Instance.Client.From<Payment>().Delete(_all.First(x => x.PaymentId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Payment deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to delete payment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}