using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;
using ClientRequest = PawsAndPulseMedicalCare.Models.Request;

namespace PawsAndPulseMedicalCare.Controls.Client;

public partial class SendRequestControl : UserControl
{
    private List<Pet> _pets = new();

    public SendRequestControl()
    {
        InitializeComponent();
    }

    private async void SendRequestControl_Load(object? sender, EventArgs e)
    {
        cmbType.Items.AddRange(new object[] { "Appointment Schedule", "Medical Record", "Vaccination Schedule", "Medical Certificate", "Other" });
        await LoadPetsAsync();
    }

    private async Task LoadPetsAsync()
    {
        try
        {
            SetBusy(true);
            var ownerId = Session.OwnerId;
            if (ownerId == null) { MessageBox.Show("Client session not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
            var res = await SupabaseService.Instance.Client.From<Pet>().Where(p => p.OwnerId == ownerId.Value).Get();
            _pets = res.Models.OrderBy(p => p.Name).ToList();
            var list = _pets.Select(p => new { p.PetId, p.Name }).ToList();
            cmbPet.DataSource = list; cmbPet.DisplayMember = "Name"; cmbPet.ValueMember = "PetId"; cmbPet.SelectedIndex = -1;
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to load pets: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private async void btnSubmit_Click(object? sender, EventArgs e)
    {
        var ownerId = Session.OwnerId;
        if (ownerId == null) { MessageBox.Show("Client session not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (cmbType.SelectedItem is not string type) { MessageBox.Show("Select a request type.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (cmbPet.SelectedValue is not long petId) { MessageBox.Show("Select a pet.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (string.IsNullOrWhiteSpace(txtDetails.Text)) { MessageBox.Show("Details are required.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            SetBusy(true);
            var req = new ClientRequest
            {
                OwnerId = ownerId.Value,
                PetId = petId,
                RequestType = type,
                Details = txtDetails.Text.Trim(),
                Status = "Pending",
                AdminResponse = null,
                RespondedAt = null,
                RespondedBy = null
            };
            await SupabaseService.Instance.Client.From<ClientRequest>().Insert(req);
            MessageBox.Show("Request submitted. Status: Pending.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
            btnClear_Click(null, EventArgs.Empty);
        }
        catch (Exception ex)
        {
            MessageBox.Show($"Failed to submit request: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void btnClear_Click(object? sender, EventArgs e)
    {
        cmbType.SelectedIndex = -1; cmbPet.SelectedIndex = -1; txtDetails.Clear();
    }

    private void SetBusy(bool busy) { Cursor = busy ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !busy; }
}