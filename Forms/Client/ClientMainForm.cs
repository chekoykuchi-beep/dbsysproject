using PawsAndPulseMedicalCare.Controls;
using PawsAndPulseMedicalCare.Controls.Client;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Forms.Client;

public partial class ClientMainForm : Form
{
    private readonly Dictionary<string, UserControl> _controls = new();
    private SidebarButton? _activeButton;

    public ClientMainForm() { InitializeComponent(); }

    private void ClientMainForm_Load(object? sender, EventArgs e)
    {
        lblClinicName.Text = AppConfig.AppName;
        lblWelcome.Text = $"Welcome, {Session.DisplayName} (Client)";
        LoadBannerImage();
        ShowModule("Dashboard", btnDashboard);
    }

    private void LoadBannerImage()
    {
        try
        {
            var candidates = new[] {
                Path.Combine(AppContext.BaseDirectory, "Assets", "banner-cover.jpg"),
                Path.Combine(AppContext.BaseDirectory, "Assets", "banner-cover.png"),
                Path.Combine(AppContext.BaseDirectory, "photos", "cover-banner.png")
            };
            var path = candidates.FirstOrDefault(File.Exists);
            if (path != null) { picBanner.Image = Image.FromFile(path); }
        }
        catch { }
    }

    private void ShowModule(string key, SidebarButton? navButton = null)
    {
        if (!_controls.TryGetValue(key, out var control))
        {
            control = CreateModuleControl(key);
            control.Dock = DockStyle.Fill;
            _controls[key] = control;
        }
        pnlContent.SuspendLayout();
        pnlContent.Controls.Clear();
        pnlContent.Controls.Add(control);
        pnlContent.ResumeLayout();
        SetActiveButton(navButton);
    }

    private UserControl CreateModuleControl(string key) => key switch
    {
        "Dashboard" => new ClientDashboardControl(),
        "My Pets" => new MyPetsControl(),
        "Book Appointment" => new BookAppointmentControl(),
        "My Appointments" => new MyAppointmentsControl(),
        "Send Request" => new SendRequestControl(),
        "My Requests" => new ClientRecordsControl(ClientRecordsMode.Requests),
        "Medical History" => new ClientRecordsControl(ClientRecordsMode.MedicalHistory),
        "Vaccinations" => new ClientRecordsControl(ClientRecordsMode.Vaccinations),
        "Payments" => new ClientRecordsControl(ClientRecordsMode.Payments),
        "My Profile" => new ClientProfileControl(),
        _ => new ClientDashboardControl()
    };

    private void SetActiveButton(SidebarButton? button)
    {
        if (_activeButton != null)
        {
            _activeButton.IsActive = false;
        }

        _activeButton = button;

        if (_activeButton != null)
        {
            _activeButton.IsActive = true;
        }
    }

    private void btnDashboard_Click(object? sender, EventArgs e) => ShowModule("Dashboard", btnDashboard);
    private void btnMyPets_Click(object? sender, EventArgs e) => ShowModule("My Pets", btnMyPets);
    private void btnBookAppointment_Click(object? sender, EventArgs e) => ShowModule("Book Appointment", btnBookAppointment);
    private void btnMyAppointments_Click(object? sender, EventArgs e) => ShowModule("My Appointments", btnMyAppointments);
    private void btnSendRequest_Click(object? sender, EventArgs e) => ShowModule("Send Request", btnSendRequest);
    private void btnMyRequests_Click(object? sender, EventArgs e) => ShowModule("My Requests", btnMyRequests);
    private void btnMedicalHistory_Click(object? sender, EventArgs e) => ShowModule("Medical History", btnMedicalHistory);
    private void btnVaccinations_Click(object? sender, EventArgs e) => ShowModule("Vaccinations", btnVaccinations);
    private void btnPayments_Click(object? sender, EventArgs e) => ShowModule("Payments", btnPayments);
    private void btnMyProfile_Click(object? sender, EventArgs e) => ShowModule("My Profile", btnMyProfile);

    private async void btnLogout_Click(object? sender, EventArgs e)
    {
        try { await SupabaseService.Instance.Client.Auth.SignOut(); } catch { }
        Close();
    }
}