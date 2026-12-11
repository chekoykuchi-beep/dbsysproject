using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls.Client;

public partial class BookAppointmentControl : UserControl
{
    private List<Pet> _pets = new();
    private List<Service> _services = new();

    public BookAppointmentControl()
    {
        InitializeComponent();
    }

    private async void BookAppointmentControl_Load(object? sender, EventArgs e)
    {
        cmbStatus.SelectedIndex = 0;
        await LoadLookupsAsync();
    }

    private async Task LoadLookupsAsync()
    {
        try
        {
            SetBusy(true);
            var ownerId = Session.OwnerId;
            if (ownerId == null)
            {
                MessageBox.Show("Client owner profile not found. Please sign in again.", AppConfig.AppName,
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            var petsTask = SupabaseService.Instance.Client.From<Pet>().Where(p => p.OwnerId == ownerId.Value).Get();
            var servicesTask = SupabaseService.Instance.Client.From<Service>().Get();
            await Task.WhenAll(petsTask, servicesTask);

            _pets = (await petsTask).Models.OrderBy(p => p.Name).ToList();
            _services = (await servicesTask).Models.OrderBy(s => s.ServiceName).ToList();

            cmbPet.DataSource = _pets.Select(p => new { p.PetId, p.Name }).ToList();
            cmbPet.DisplayMember = "Name"; cmbPet.ValueMember = "PetId"; cmbPet.SelectedIndex = -1;

            cmbService.DataSource = _services.Select(s => new { s.ServiceId, Name = $"{s.ServiceName} - {s.Price:C}" }).ToList();
            cmbService.DisplayMember = "Name"; cmbService.ValueMember = "ServiceId"; cmbService.SelectedIndex = -1;

            lblInfo.Text = _pets.Count == 0 ? "Add a pet first in My Pets before booking." : "Select pet, service, date/time, and reason.";
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load booking data: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async void btnSubmit_Click(object? sender, EventArgs e)
    {
        if (Session.OwnerId == null) { MessageBox.Show("Client session not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (cmbPet.SelectedValue is not long petId) { MessageBox.Show("Select a pet.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (cmbService.SelectedValue is not long serviceId) { MessageBox.Show("Select a service.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (dtpDate.Value < DateTime.Now.AddMinutes(-1)) { MessageBox.Show("Preferred date/time cannot be in the past.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (string.IsNullOrWhiteSpace(txtReason.Text)) { MessageBox.Show("Reason is required.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            SetBusy(true);
            var appt = new Appointment
            {
                PetId = petId,
                VetId = null,
                ServiceId = serviceId,
                AppointmentDate = DateTime.SpecifyKind(dtpDate.Value, DateTimeKind.Local).ToUniversalTime(),
                Status = "Pending",
                Reason = txtReason.Text.Trim(),
                AdminNotes = null
            };

            await SupabaseService.Instance.Client.From<Appointment>().Insert(appt);
            MessageBox.Show("Appointment request submitted. Status: Pending.", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Information);
            ClearForm();
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to submit appointment: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void btnClear_Click(object? sender, EventArgs e) => ClearForm();

    private void ClearForm()
    {
        cmbPet.SelectedIndex = -1;
        cmbService.SelectedIndex = -1;
        dtpDate.Value = DateTime.Now.AddHours(1);
        txtReason.Clear();
        cmbStatus.SelectedIndex = 0;
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        pnlForm.Enabled = !busy;
    }
}