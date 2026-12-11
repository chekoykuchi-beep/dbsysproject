using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls.Client;

public partial class MyAppointmentsControl : UserControl
{
    private List<Appointment> _all = new();
    private List<Pet> _pets = new();
    private List<Service> _services = new();
    private List<Veterinarian> _vets = new();
    private long? _selectedId;
    private bool _canCancel;

    public MyAppointmentsControl() { InitializeComponent(); }
    private async void MyAppointmentsControl_Load(object? s, EventArgs e) => await LoadDataAsync();

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            var ownerId = Session.OwnerId;
            if (ownerId == null) return;
            var petsRes = await SupabaseService.Instance.Client.From<Pet>().Where(p => p.OwnerId == ownerId.Value).Get();
            _pets = petsRes.Models;
            var petIds = _pets.Select(p => p.PetId).ToHashSet();

            var apptRes = await SupabaseService.Instance.Client.From<Appointment>().Get();
            _all = apptRes.Models.Where(a => petIds.Contains(a.PetId)).OrderByDescending(a => a.AppointmentDate).ToList();
            var svcRes = await SupabaseService.Instance.Client.From<Service>().Get();
            var vetRes = await SupabaseService.Instance.Client.From<Veterinarian>().Get();
            _services = svcRes.Models; _vets = vetRes.Models;
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load appointments: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private string PetName(long id) => _pets.FirstOrDefault(p => p.PetId == id)?.Name ?? id.ToString();
    private string SvcName(long id) => _services.FirstOrDefault(s => s.ServiceId == id)?.ServiceName ?? id.ToString();
    private string VetName(long? id) => id.HasValue ? _vets.FirstOrDefault(v => v.VetId == id.Value)?.FullName ?? "Assigned" : "Unassigned";

    private void ApplyFilter()
    {
        _selectedId = null;
        _canCancel = false;
        UiTheme.ApplyStatusLabel(lblStatusValue, null);
        txtAdminNotes.Clear();
        btnCancel.Enabled = false;
        dgv.DataSource = null;
        dgv.DataSource = _all.Select(a => new { a.AppointmentId, Pet = PetName(a.PetId), Service = SvcName(a.ServiceId), Veterinarian = VetName(a.VetId), Date = a.AppointmentDate.ToLocalTime().ToString("yyyy-MM-dd HH:mm"), a.Status, a.Reason, AdminNotes = a.AdminNotes ?? "" }).ToList();
        if (dgv.Columns["AppointmentId"] is { } c) c.HeaderText = "ID";
    }

    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["AppointmentId"].Value is long id)
        {
            var a = _all.FirstOrDefault(x => x.AppointmentId == id); if (a == null) return;
            _selectedId = id;
            UiTheme.ApplyStatusLabel(lblStatusValue, a.Status);
            txtAdminNotes.Text = a.AdminNotes ?? "";
            _canCancel = string.Equals(a.Status, "Pending", StringComparison.OrdinalIgnoreCase);
            btnCancel.Enabled = _canCancel;
        }
    }

    private async void btnCancel_Click(object? s, EventArgs e)
    {
        if (_selectedId == null) return;
        var appt = _all.FirstOrDefault(a => a.AppointmentId == _selectedId.Value);
        if (appt == null || !string.Equals(appt.Status, "Pending", StringComparison.OrdinalIgnoreCase)) { MessageBox.Show("Only pending appointments can be cancelled.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Cancel this pending appointment?", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try
        {
            SetBusy(true);
            appt.Status = "Cancelled";
            await SupabaseService.Instance.Client.From<Appointment>().Update(appt);
            await LoadDataAsync();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to cancel appointment: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private async void btnRefresh_Click(object? s, EventArgs e) => await LoadDataAsync();
    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        dgv.Enabled = !busy;
        txtAdminNotes.Enabled = !busy;
        btnCancel.Enabled = !busy && _canCancel && _selectedId != null;
        btnRefresh.Enabled = !busy;
    }
}