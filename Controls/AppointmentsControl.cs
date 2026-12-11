using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class AppointmentsControl : UserControl
{
    private List<Appointment> _all = new();
    private List<Pet> _pets = new(); private List<Veterinarian> _vets = new(); private List<Service> _services = new();
    private long? _selectedId;
    public AppointmentsControl() { InitializeComponent(); }
    private async void AppointmentsControl_Load(object? s, EventArgs e)
    {
        ApplyRolePermissions();
        await LoadDataAsync();
    }

    private void ApplyRolePermissions()
    {
        var isAdmin = Session.IsAdmin;
        var isVet = Session.IsVeterinarian;

        btnAdd.Visible = isAdmin;
        btnDelete.Visible = isAdmin;
        btnEdit.Visible = isAdmin || isVet;

        cmbPet.Enabled = isAdmin;
        cmbVet.Enabled = isAdmin;
        cmbService.Enabled = isAdmin;
        dtpDate.Enabled = isAdmin;
        txtReason.ReadOnly = !isAdmin;
        cmbStatus.Enabled = isAdmin || isVet;
    }

    private async Task LoadLookupsAsync(IReadOnlyList<Appointment> visibleAppointments)
    {
        var pets = await SupabaseService.Instance.Client.From<Pet>().Get();
        var vets = await SupabaseService.Instance.Client.From<Veterinarian>().Get();
        var svcs = await SupabaseService.Instance.Client.From<Service>().Get();

        var petModels = pets.Models;
        var vetModels = vets.Models;

        if (Session.IsVeterinarian)
        {
            var petIds = visibleAppointments.Select(a => a.PetId).ToHashSet();
            petModels = petModels.Where(p => petIds.Contains(p.PetId)).ToList();
            vetModels = vetModels.Where(v => v.VetId == Session.VeterinarianId).ToList();
        }

        _pets = petModels.OrderBy(x => x.Name).ToList();
        _vets = vetModels.OrderBy(x => x.LastName).ToList();
        _services = svcs.Models.OrderBy(x => x.ServiceName).ToList();
        cmbPet.DataSource = _pets.Select(x => new { Id = x.PetId, Name = x.Name }).ToList(); cmbPet.DisplayMember = "Name"; cmbPet.ValueMember = "Id"; cmbPet.SelectedIndex = -1;
        cmbVet.DataSource = _vets.Select(x => new { Id = x.VetId, Name = x.FullName }).ToList(); cmbVet.DisplayMember = "Name"; cmbVet.ValueMember = "Id"; cmbVet.SelectedIndex = -1;
        cmbService.DataSource = _services.Select(x => new { Id = x.ServiceId, Name = x.ServiceName }).ToList(); cmbService.DisplayMember = "Name"; cmbService.ValueMember = "Id"; cmbService.SelectedIndex = -1;
    }

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            var res = await SupabaseService.Instance.Client.From<Appointment>().Get();
            var visible = Session.IsVeterinarian
                ? res.Models.Where(a => a.VetId == Session.VeterinarianId)
                : res.Models;
            _all = visible.OrderByDescending(x => x.AppointmentDate).ToList();
            await LoadLookupsAsync(_all);
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load appointments: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private string PetName(long id) => _pets.FirstOrDefault(x => x.PetId == id)?.Name ?? id.ToString();
    private string VetName(long? id) => id.HasValue ? _vets.FirstOrDefault(x => x.VetId == id.Value)?.FullName ?? id.Value.ToString() : "Unassigned";
    private string SvcName(long id) => _services.FirstOrDefault(x => x.ServiceId == id)?.ServiceName ?? id.ToString();
    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(a => PetName(a.PetId).Contains(q, StringComparison.OrdinalIgnoreCase) || VetName(a.VetId).Contains(q, StringComparison.OrdinalIgnoreCase) || SvcName(a.ServiceId).Contains(q, StringComparison.OrdinalIgnoreCase) || a.Status.Contains(q, StringComparison.OrdinalIgnoreCase) || a.Reason.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(a => new { a.AppointmentId, Pet = PetName(a.PetId), Veterinarian = VetName(a.VetId), Service = SvcName(a.ServiceId), Date = a.AppointmentDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), a.Status, a.Reason }).ToList();
        if (dgv.Columns["AppointmentId"] is { } c) c.HeaderText = "ID";
    }
    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["AppointmentId"].Value is long id)
        {
            var a = _all.FirstOrDefault(x => x.AppointmentId == id); if (a == null) return;
            _selectedId = a.AppointmentId; cmbPet.SelectedValue = a.PetId; cmbVet.SelectedValue = a.VetId ?? -1L; cmbService.SelectedValue = a.ServiceId;
            dtpDate.Value = a.AppointmentDate == default ? DateTime.Now : a.AppointmentDate.ToLocalTime(); cmbStatus.SelectedItem = a.Status; txtReason.Text = a.Reason;
        }
    }
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; cmbPet.SelectedIndex = -1; cmbVet.SelectedIndex = -1; cmbService.SelectedIndex = -1; dtpDate.Value = DateTime.Now; cmbStatus.SelectedIndex = -1; txtReason.Clear(); dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (cmbPet.SelectedValue is not long) { msg = "Select a pet."; return false; }
        // Vet is optional for pending bookings in client flow; admin can assign later.
        if (cmbService.SelectedValue is not long) { msg = "Select a service."; return false; }
        if (cmbStatus.SelectedItem is not string) { msg = "Select a status."; return false; }
        if (string.IsNullOrWhiteSpace(txtReason.Text)) { msg = "Reason is required."; return false; }
        msg = ""; return true;
    }
    private Appointment Build() => new() { PetId = (long)cmbPet.SelectedValue!, VetId = Session.IsVeterinarian ? Session.VeterinarianId : (cmbVet.SelectedValue is long v && v > 0 ? v : null), ServiceId = (long)cmbService.SelectedValue!, AppointmentDate = DateTime.SpecifyKind(dtpDate.Value, DateTimeKind.Local).ToUniversalTime(), Status = cmbStatus.SelectedItem!.ToString()!, Reason = txtReason.Text.Trim() };
    private async void btnAdd_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can add appointments.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Appointment>().Insert(Build()); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Appointment added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to add appointment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private async void btnEdit_Click(object? s, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select an appointment to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try
        {
            SetBusy(true);
            var a = _all.FirstOrDefault(x => x.AppointmentId == _selectedId.Value);
            if (a == null) { MessageBox.Show("Selected appointment was not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

            if (Session.IsVeterinarian)
            {
                if (a.VetId != Session.VeterinarianId)
                {
                    MessageBox.Show("You can only update your own appointments.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                a.Status = cmbStatus.SelectedItem!.ToString()!;
            }
            else
            {
                var b = Build();
                a.PetId = b.PetId;
                a.VetId = b.VetId;
                a.ServiceId = b.ServiceId;
                a.AppointmentDate = b.AppointmentDate;
                a.Status = b.Status;
                a.Reason = b.Reason;
            }

            await SupabaseService.Instance.Client.From<Appointment>().Update(a);
            await LoadDataAsync();
            MessageBox.Show("Appointment updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to update appointment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private async void btnDelete_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete records.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select an appointment to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete selected appointment? Related records/payments may be affected.", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Appointment>().Delete(_all.First(x => x.AppointmentId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Appointment deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to delete appointment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); }
    }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}