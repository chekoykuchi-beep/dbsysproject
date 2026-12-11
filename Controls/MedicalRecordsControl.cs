using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class MedicalRecordsControl : UserControl
{
    private List<MedicalRecord> _all = new();
    private List<Appointment> _appointments = new(); private List<Pet> _pets = new();
    private long? _selectedId;
    public MedicalRecordsControl() { InitializeComponent(); }
    private async void MedicalRecordsControl_Load(object? s, EventArgs e)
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

        var apptModels = Session.IsVeterinarian
            ? appts.Models.Where(a => a.VetId == Session.VeterinarianId).ToList()
            : appts.Models;

        _appointments = apptModels.OrderByDescending(a => a.AppointmentDate).ToList();
        var petIds = _appointments.Select(a => a.PetId).ToHashSet();
        _pets = Session.IsVeterinarian
            ? pets.Models.Where(p => petIds.Contains(p.PetId)).ToList()
            : pets.Models.ToList();

        cmbAppointment.DataSource = _appointments.Select(a => new { Id = a.AppointmentId, Name = $"#{a.AppointmentId} - {PetName(a.PetId)} ({a.AppointmentDate.ToLocalTime():yyyy-MM-dd HH:mm})" }).ToList();
        cmbAppointment.DisplayMember = "Name"; cmbAppointment.ValueMember = "Id"; cmbAppointment.SelectedIndex = -1;
    }
    private string PetName(long petId) => _pets.FirstOrDefault(p => p.PetId == petId)?.Name ?? $"Pet {petId}";
    private string ApptLabel(long apptId) { var a = _appointments.FirstOrDefault(x => x.AppointmentId == apptId); return a == null ? apptId.ToString() : $"#{a.AppointmentId} - {PetName(a.PetId)}"; }
    private bool IsOwnAppointment(long apptId) =>
        !Session.IsVeterinarian ||
        _appointments.Any(a => a.AppointmentId == apptId && a.VetId == Session.VeterinarianId);

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            await LoadLookupsAsync();
            var res = await SupabaseService.Instance.Client.From<MedicalRecord>().Get();
            var appointmentIds = _appointments.Select(a => a.AppointmentId).ToHashSet();
            var visible = Session.IsVeterinarian
                ? res.Models.Where(r => appointmentIds.Contains(r.AppointmentId))
                : res.Models;
            _all = visible.OrderByDescending(x => x.RecordId).ToList();
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load medical records: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(r => ApptLabel(r.AppointmentId).Contains(q, StringComparison.OrdinalIgnoreCase) || r.Diagnosis.Contains(q, StringComparison.OrdinalIgnoreCase) || r.Treatment.Contains(q, StringComparison.OrdinalIgnoreCase) || (r.Prescription ?? "").Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(r => new { r.RecordId, Appointment = ApptLabel(r.AppointmentId), r.Diagnosis, r.Treatment, r.Prescription, r.Notes }).ToList();
        if (dgv.Columns["RecordId"] is { } c) c.HeaderText = "ID";
    }
    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["RecordId"].Value is long id)
        {
            var r = _all.FirstOrDefault(x => x.RecordId == id); if (r == null) return;
            _selectedId = r.RecordId; cmbAppointment.SelectedValue = r.AppointmentId; txtDiagnosis.Text = r.Diagnosis; txtTreatment.Text = r.Treatment; txtPrescription.Text = r.Prescription ?? ""; txtNotes.Text = r.Notes ?? "";
        }
    }
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; cmbAppointment.SelectedIndex = -1; txtDiagnosis.Clear(); txtTreatment.Clear(); txtPrescription.Clear(); txtNotes.Clear(); dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (cmbAppointment.SelectedValue is not long appointmentId) { msg = "Select an appointment."; return false; }
        if (Session.IsVeterinarian && !IsOwnAppointment(appointmentId)) { msg = "You can only write records for your own appointments."; return false; }
        if (string.IsNullOrWhiteSpace(txtDiagnosis.Text)) { msg = "Diagnosis is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtTreatment.Text)) { msg = "Treatment is required."; return false; }
        msg = ""; return true;
    }
    private MedicalRecord Build() => new() { AppointmentId = (long)cmbAppointment.SelectedValue!, Diagnosis = txtDiagnosis.Text.Trim(), Treatment = txtTreatment.Text.Trim(), Prescription = string.IsNullOrWhiteSpace(txtPrescription.Text) ? null : txtPrescription.Text.Trim(), Notes = string.IsNullOrWhiteSpace(txtNotes.Text) ? null : txtNotes.Text.Trim() };
    private async void btnAdd_Click(object? s, EventArgs e)
    {
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); await SupabaseService.Instance.Client.From<MedicalRecord>().Insert(Build()); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Medical record added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to add medical record: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private async void btnEdit_Click(object? s, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select a medical record to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true);
            var r = _all.FirstOrDefault(x => x.RecordId == _selectedId.Value);
            if (r == null) { MessageBox.Show("Selected medical record was not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            if (Session.IsVeterinarian && !IsOwnAppointment(r.AppointmentId))
            {
                MessageBox.Show("You can only update records for your own appointments.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var b = Build();
            r.AppointmentId = b.AppointmentId;
            r.Diagnosis = b.Diagnosis;
            r.Treatment = b.Treatment;
            r.Prescription = b.Prescription;
            r.Notes = b.Notes;
            await SupabaseService.Instance.Client.From<MedicalRecord>().Update(r);
            await LoadDataAsync();
            MessageBox.Show("Medical record updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to update medical record: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private async void btnDelete_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete records.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a medical record to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete selected medical record?", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { SetBusy(true); await SupabaseService.Instance.Client.From<MedicalRecord>().Delete(_all.First(x => x.RecordId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Medical record deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to delete medical record: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}