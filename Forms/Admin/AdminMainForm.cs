using PawsAndPulseMedicalCare.Controls;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Forms.Admin;

public partial class AdminMainForm : Form
{
    private readonly Dictionary<string, UserControl> _controls = new();
    private SidebarButton? _activeButton;

    public AdminMainForm() { InitializeComponent(); }

    private void AdminMainForm_Load(object? sender, EventArgs e)
    {
        bool isVet = Session.IsVeterinarian;
        string roleLabel = isVet ? "Veterinarian" : "Admin";

        lblClinicName.Text = AppConfig.AppName;
        lblWelcome.Text = $"Welcome, {Session.DisplayName} ({roleLabel})";
        lblSidebarTag.Text = isVet ? "Vet Portal" : "Admin Console";
        Text = $"{AppConfig.AppName} - {roleLabel}";

        if (isVet)
            ConfigureVetNavigation();

        LoadBannerImage();
        ShowModule("Dashboard", btnDashboard);

        if (isVet && Session.CurrentVeterinarian == null)
        {
            MessageBox.Show(
                "Your account is not linked to a veterinarian record yet. Please ask an administrator to link it in Manage Accounts.",
                AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }
    }

    private void ConfigureVetNavigation()
    {
        SidebarButton[] visibleButtons =
        {
            btnDashboard,
            btnAppointments,
            btnMedicalRecords,
            btnVaccinations
        };

        navLayout.SuspendLayout();
        navLayout.Controls.Clear();
        navLayout.RowStyles.Clear();
        navLayout.RowCount = visibleButtons.Length;

        for (int i = 0; i < visibleButtons.Length; i++)
        {
            navLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            navLayout.Controls.Add(visibleButtons[i], 0, i);
        }

        navLayout.ResumeLayout(true);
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
        "Dashboard" => new DashboardControl(),
        "Requests" => new RequestsControl(),
        "Owners" => new OwnersControl(),
        "Pets" => new PetsControl(),
        "Veterinarians" => new VeterinariansControl(),
        "Services" => new ServicesControl(),
        "Appointments" => new AppointmentsControl(),
        "Medical Records" => new MedicalRecordsControl(),
        "Vaccinations" => new VaccinationsControl(),
        "Payments" => new PaymentsControl(),
        "Manage Accounts" => new ManageAccountsControl(),
        _ => new DashboardControl()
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

    private void btnDashboard_Click(object? s, EventArgs e) => ShowModule("Dashboard", btnDashboard);
    private void btnRequests_Click(object? s, EventArgs e) => ShowModule("Requests", btnRequests);
    private void btnOwners_Click(object? s, EventArgs e) => ShowModule("Owners", btnOwners);
    private void btnPets_Click(object? s, EventArgs e) => ShowModule("Pets", btnPets);
    private void btnVeterinarians_Click(object? s, EventArgs e) => ShowModule("Veterinarians", btnVeterinarians);
    private void btnServices_Click(object? s, EventArgs e) => ShowModule("Services", btnServices);
    private void btnAppointments_Click(object? s, EventArgs e) => ShowModule("Appointments", btnAppointments);
    private void btnMedicalRecords_Click(object? s, EventArgs e) => ShowModule("Medical Records", btnMedicalRecords);
    private void btnVaccinations_Click(object? s, EventArgs e) => ShowModule("Vaccinations", btnVaccinations);
    private void btnPayments_Click(object? s, EventArgs e) => ShowModule("Payments", btnPayments);
    private void btnManageAccounts_Click(object? s, EventArgs e) => ShowModule("Manage Accounts", btnManageAccounts);

    private async void btnLogout_Click(object? sender, EventArgs e)
    {
        try { await SupabaseService.Instance.Client.Auth.SignOut(); } catch { }
        Close();
    }
}