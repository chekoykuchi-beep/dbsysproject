using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls.Client;

public partial class ClientDashboardControl : UserControl
{
    private List<Pet> _pets = new();
    private List<Appointment> _appointments = new();
    private List<Service> _services = new();
    private List<Request> _requests = new();

    public ClientDashboardControl()
    {
        InitializeComponent();
        dgvUpcoming.EnableStatusChips("Status");
        dgvRequests.EnableStatusChips("Status");
    }

    private async void ClientDashboardControl_Load(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private async void btnRefresh_Click(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private async Task LoadDataAsync()
    {
        if (Session.OwnerId is not long ownerId)
        {
            lblSubtitle.Text = "Client profile not found. Please sign in again.";
            lblSubtitle.ForeColor = Theme.Danger;
            return;
        }

        SetBusy(true, "Refreshing dashboard...");

        try
        {
            var petsRes = await SupabaseService.Instance.Client
                .From<Pet>()
                .Where(p => p.OwnerId == ownerId)
                .Get();
            _pets = petsRes.Models.OrderBy(p => p.Name).ToList();

            var petIds = _pets.Select(p => p.PetId).ToHashSet();

            var appointmentsRes = await SupabaseService.Instance.Client
                .From<Appointment>()
                .Get();
            _appointments = appointmentsRes.Models
                .Where(a => petIds.Contains(a.PetId))
                .ToList();

            var servicesRes = await SupabaseService.Instance.Client
                .From<Service>()
                .Get();
            _services = servicesRes.Models;

            var requestsRes = await SupabaseService.Instance.Client
                .From<Request>()
                .Where(r => r.OwnerId == ownerId)
                .Get();
            _requests = requestsRes.Models;

            BindDashboard();

            lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · A quick look at your pets, visits, and requests.";
            lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch (Exception ex)
        {
            lblSubtitle.Text = "Unable to load the dashboard. Use Refresh to try again.";
            lblSubtitle.ForeColor = Theme.Danger;
            MessageBox.Show(
                $"Failed to load the dashboard: {ex.Message}",
                AppConfig.AppName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void BindDashboard()
    {
        List<Appointment> upcoming = _appointments
            .Where(IsUpcoming)
            .OrderBy(a => a.AppointmentDate.ToLocalTime())
            .ToList();

        int completed = _appointments.Count(a =>
            string.Equals(a.Status, "Completed", StringComparison.OrdinalIgnoreCase));
        int pendingRequests = _requests.Count(r =>
            string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase));

        statPets.Value = _pets.Count.ToString();
        statUpcoming.Value = upcoming.Count.ToString();
        statRequests.Value = pendingRequests.ToString();
        statCompleted.Value = completed.ToString();

        var upcomingRows = upcoming.Take(8).Select(a => new
        {
            Pet = PetName(a.PetId),
            Service = ServiceName(a.ServiceId),
            When = a.AppointmentDate.ToLocalTime().ToString("MMM d, h:mm tt"),
            a.Status
        }).ToList();

        dgvUpcoming.DataSource = null;
        dgvUpcoming.DataSource = upcomingRows;
        lblUpcomingEmpty.Visible = upcomingRows.Count == 0;
        dgvUpcoming.Visible = !lblUpcomingEmpty.Visible;

        var petRows = _pets.Select(p => new
        {
            p.Name,
            p.Species,
            Breed = string.IsNullOrWhiteSpace(p.Breed) ? "—" : p.Breed
        }).ToList();

        dgvPets.DataSource = null;
        dgvPets.DataSource = petRows;
        lblPetsEmpty.Visible = petRows.Count == 0;
        dgvPets.Visible = !lblPetsEmpty.Visible;

        var requestRows = _requests
            .OrderByDescending(r => r.CreatedAt)
            .Take(5)
            .Select(r => new
            {
                Type = r.RequestType,
                r.Status
            })
            .ToList();

        dgvRequests.DataSource = null;
        dgvRequests.DataSource = requestRows;
        lblRequestsEmpty.Visible = requestRows.Count == 0;
        dgvRequests.Visible = !lblRequestsEmpty.Visible;
    }

    private static bool IsUpcoming(Appointment appointment)
    {
        if (appointment.AppointmentDate.ToLocalTime() < DateTime.Now)
            return false;

        return appointment.Status.Trim().ToLowerInvariant() is not
            ("completed" or "cancelled" or "canceled" or "rejected" or "no-show");
    }

    private string PetName(long petId) =>
        _pets.FirstOrDefault(p => p.PetId == petId)?.Name ?? $"Pet #{petId}";

    private string ServiceName(long serviceId) =>
        _services.FirstOrDefault(s => s.ServiceId == serviceId)?.ServiceName ?? $"Service #{serviceId}";

    private void SetBusy(bool busy, string? message = null)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnRefresh.Enabled = !busy;
        btnRefresh.Text = busy ? "Loading..." : "Refresh";
        dgvUpcoming.Enabled = !busy;
        dgvPets.Enabled = !busy;
        dgvRequests.Enabled = !busy;

        if (!string.IsNullOrWhiteSpace(message))
        {
            lblSubtitle.Text = message;
            lblSubtitle.ForeColor = Theme.MutedText;
        }
    }
}
