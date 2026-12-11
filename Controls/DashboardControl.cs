using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls;

public partial class DashboardControl : UserControl
{
    public DashboardControl()
    {
        InitializeComponent();
        dgvToday.EnableStatusChips("Status");
        dgvUnpaid.EnableStatusChips("Status");

        dgvUnpaid.ColumnHeadersHeight = Theme.Scale(this, 36);
        dgvUnpaid.RowTemplate.Height = Theme.Scale(this, 34);
        dgvOwners.ColumnHeadersHeight = Theme.Scale(this, 36);
        dgvOwners.RowTemplate.Height = Theme.Scale(this, 34);
    }

    private async void DashboardControl_Load(object? sender, EventArgs e)
    {
        ConfigureForRole();
        await LoadTotalsAsync();
    }

    private void ConfigureForRole()
    {
        if (!Session.IsVeterinarian) return;

        lblTitle.Text = "Veterinarian Dashboard";
        lblSubtitle.Text = "Your appointments and patient overview.";
        lblTodayTitle.Text = "Today's schedule";
        lblTodayEmpty.Text = "No appointments are scheduled for today.";

        statOwners.Title = "My patients";
        statOwners.IconGlyph = "\uE8FD";
        statOwners.AccentColor = Theme.Info;

        statPets.Title = "My appointments";
        statPets.IconGlyph = "\uE8A5";
        statPets.AccentColor = Theme.Primary;

        statToday.Title = "Today's schedule";
        statToday.AccentColor = Theme.Pending;

        statUnpaid.Title = "Pending";
        statUnpaid.IconGlyph = "\uE823";
        statUnpaid.AccentColor = Theme.Danger;

        cardUnpaid.Visible = false;
        cardOwners.Visible = false;
        rightColumn.Visible = false;
        mainLayout.ColumnStyles[0].Width = 100F;
        mainLayout.ColumnStyles[1].Width = 0F;
        cardToday.Margin = new Padding(0);
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadTotalsAsync();
    }

    private async Task LoadTotalsAsync()
    {
        if (Session.IsVeterinarian)
        {
            await LoadVeterinarianTotalsAsync();
            return;
        }

        SetBusy(true);
        lblSubtitle.Text = "Refreshing clinic overview...";
        lblSubtitle.ForeColor = Theme.MutedText;

        try
        {
            var ownersTask = SupabaseService.Instance.Client.From<Owner>().Get();
            var petsTask = SupabaseService.Instance.Client.From<Pet>().Get();
            var appointmentsTask = SupabaseService.Instance.Client.From<Appointment>().Get();
            var paymentsTask = SupabaseService.Instance.Client.From<Payment>().Get();

            await Task.WhenAll(ownersTask, petsTask, appointmentsTask, paymentsTask);

            var owners = (await ownersTask).Models;
            var pets = (await petsTask).Models;
            var appointments = (await appointmentsTask).Models;
            var payments = (await paymentsTask).Models;

            BindDashboard(owners, pets, appointments, payments);

            lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · Overview of clinic activity and key totals.";
            lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch (Exception ex)
        {
            lblSubtitle.Text = "Failed to load dashboard.";
            lblSubtitle.ForeColor = Theme.Danger;
            MessageBox.Show($"Failed to load dashboard totals: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task LoadVeterinarianTotalsAsync()
    {
        SetBusy(true);
        lblSubtitle.Text = "Refreshing your schedule...";
        lblSubtitle.ForeColor = Theme.MutedText;

        try
        {
            if (!Session.VeterinarianId.HasValue)
            {
                BindVeterinarianDashboard(Array.Empty<Appointment>(), Array.Empty<Pet>());
                lblSubtitle.Text = "Your account is not linked to a veterinarian record.";
                lblSubtitle.ForeColor = Theme.Danger;
                return;
            }

            var petsTask = SupabaseService.Instance.Client.From<Pet>().Get();
            var appointmentsTask = SupabaseService.Instance.Client.From<Appointment>().Get();

            await Task.WhenAll(petsTask, appointmentsTask);

            BindVeterinarianDashboard(
                (await appointmentsTask).Models,
                (await petsTask).Models);

            lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · Your appointments and patient overview.";
            lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch (Exception ex)
        {
            lblSubtitle.Text = "Failed to load dashboard.";
            lblSubtitle.ForeColor = Theme.Danger;
            MessageBox.Show($"Failed to load dashboard totals: {ex.Message}", AppConfig.AppName,
                MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void BindVeterinarianDashboard(
        IReadOnlyList<Appointment> appointments,
        IReadOnlyList<Pet> pets)
    {
        var petsById = pets.ToDictionary(p => p.PetId);
        var mine = Session.VeterinarianId.HasValue
            ? appointments.Where(a => a.VetId == Session.VeterinarianId).ToList()
            : new List<Appointment>();

        var todayLocal = DateTime.Today;
        var todaysAppointments = mine
            .Where(a => a.AppointmentDate.ToLocalTime().Date == todayLocal)
            .OrderBy(a => a.AppointmentDate.ToLocalTime())
            .Select(a => new
            {
                Pet = PetName(a.PetId, petsById),
                Time = a.AppointmentDate.ToLocalTime().ToString("h:mm tt"),
                Status = a.Status
            })
            .ToList();

        statOwners.Value = mine.Select(a => a.PetId).Distinct().Count().ToString();
        statPets.Value = mine.Count.ToString();
        statToday.Value = todaysAppointments.Count.ToString();
        statUnpaid.Value = mine.Count(a =>
            string.Equals(a.Status, "Pending", StringComparison.OrdinalIgnoreCase)).ToString();

        dgvToday.DataSource = null;
        dgvToday.DataSource = todaysAppointments;
        SetEmptyState(dgvToday, lblTodayEmpty, todaysAppointments.Count == 0);
    }

    private void BindDashboard(
        IReadOnlyList<Owner> owners,
        IReadOnlyList<Pet> pets,
        IReadOnlyList<Appointment> appointments,
        IReadOnlyList<Payment> payments)
    {
        var todayLocal = DateTime.Today;
        var petsById = pets.ToDictionary(p => p.PetId);
        var appointmentsById = appointments.ToDictionary(a => a.AppointmentId);

        var todaysAppointments = appointments
            .Where(a => a.AppointmentDate.ToLocalTime().Date == todayLocal)
            .OrderBy(a => a.AppointmentDate.ToLocalTime())
            .Select(a => new
            {
                Pet = PetName(a.PetId, petsById),
                Time = a.AppointmentDate.ToLocalTime().ToString("h:mm tt"),
                Status = a.Status
            })
            .ToList();

        var unpaidPayments = payments
            .Where(p => string.Equals(p.PaymentStatus, "Unpaid", StringComparison.OrdinalIgnoreCase))
            .OrderByDescending(p => p.PaymentId)
            .Take(8)
            .Select(p => new
            {
                Pet = PaymentPetName(p, appointmentsById, petsById),
                Amount = p.Amount.ToString("C"),
                Status = p.PaymentStatus
            })
            .ToList();

        var recentOwners = owners
            .OrderByDescending(o => o.OwnerId)
            .Take(6)
            .Select(o => new
            {
                Name = string.IsNullOrWhiteSpace(o.FullName) ? "Unnamed owner" : o.FullName,
                Phone = string.IsNullOrWhiteSpace(o.Phone) ? "—" : o.Phone
            })
            .ToList();

        statOwners.Value = owners.Count.ToString();
        statPets.Value = pets.Count.ToString();
        statToday.Value = todaysAppointments.Count.ToString();
        statUnpaid.Value = unpaidPayments.Count.ToString();

        dgvToday.DataSource = null;
        dgvToday.DataSource = todaysAppointments;
        SetEmptyState(dgvToday, lblTodayEmpty, todaysAppointments.Count == 0);

        dgvUnpaid.DataSource = null;
        dgvUnpaid.DataSource = unpaidPayments;
        SetEmptyState(dgvUnpaid, lblUnpaidEmpty, unpaidPayments.Count == 0);

        dgvOwners.DataSource = null;
        dgvOwners.DataSource = recentOwners;
        SetEmptyState(dgvOwners, lblOwnersEmpty, recentOwners.Count == 0);
    }

    private static string PetName(long petId, IReadOnlyDictionary<long, Pet> petsById)
    {
        return petsById.TryGetValue(petId, out Pet? pet) && !string.IsNullOrWhiteSpace(pet.Name)
            ? pet.Name
            : $"Pet #{petId}";
    }

    private static string PaymentPetName(
        Payment payment,
        IReadOnlyDictionary<long, Appointment> appointmentsById,
        IReadOnlyDictionary<long, Pet> petsById)
    {
        return appointmentsById.TryGetValue(payment.AppointmentId, out Appointment? appointment)
            ? PetName(appointment.PetId, petsById)
            : $"Appointment #{payment.AppointmentId}";
    }

    private static void SetEmptyState(DataGridView grid, Label emptyLabel, bool isEmpty)
    {
        grid.Visible = !isEmpty;
        emptyLabel.Visible = isEmpty;

        if (isEmpty && emptyLabel.Parent is not null)
        {
            emptyLabel.Bounds = emptyLabel.Parent.ClientRectangle;
            emptyLabel.BringToFront();
        }
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        btnRefresh.Enabled = !busy;
        btnRefresh.Text = busy ? "Loading..." : "Refresh";
    }
}
