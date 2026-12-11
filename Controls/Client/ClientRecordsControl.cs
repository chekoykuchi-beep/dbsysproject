using System.Data;
using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;
using ClientRequest = PawsAndPulseMedicalCare.Models.Request;

namespace PawsAndPulseMedicalCare.Controls.Client;

public enum ClientRecordsMode
{
    Requests,
    MedicalHistory,
    Vaccinations,
    Payments
}

public class ClientRecordsControl : UserControl
{
    private readonly ClientRecordsMode _mode;
    private readonly string _title;
    private readonly string _subtitle;
    private readonly string _emptyText;
    private readonly string _detailsTitle;

    private readonly List<Pet> _pets = new();
    private readonly List<Appointment> _appointments = new();
    private readonly List<Service> _services = new();
    private readonly List<Veterinarian> _vets = new();
    private List<ClientRequest> _requests = new();
    private List<MedicalRecord> _records = new();
    private List<Vaccination> _vaccinations = new();
    private List<Payment> _payments = new();

    private readonly Dictionary<long, string> _petNames = new();
    private readonly Dictionary<long, string> _serviceNames = new();
    private readonly Dictionary<long, string> _vetNames = new();
    private readonly Dictionary<long, Appointment> _appointmentsById = new();

    private DataTable _table = new();
    private DataView _view = new(new DataTable());

    private readonly TableLayoutPanel _root = new();
    private readonly TableLayoutPanel _headerLayout = new();
    private readonly TableLayoutPanel _headerTitle = new();
    private readonly Label _lblTitle = new();
    private readonly Label _lblSubtitle = new();
    private readonly SecondaryButton _btnRefresh = new();
    private readonly TableLayoutPanel _statsLayout = new();
    private readonly StatCard _stat1 = new();
    private readonly StatCard _stat2 = new();
    private readonly StatCard _stat3 = new();
    private readonly StatCard _stat4 = new();
    private readonly TableLayoutPanel _toolbar = new();
    private readonly SearchBox _search = new();
    private readonly ComboBox _cmbFilter = new();
    private readonly TableLayoutPanel _mainLayout = new();
    private readonly RoundedPanel _gridCard = new();
    private readonly TableLayoutPanel _gridLayout = new();
    private readonly Label _lblResults = new();
    private readonly Panel _gridHost = new();
    private readonly StyledDataGridView _grid = new();
    private readonly Label _lblEmpty = new();
    private readonly RoundedPanel _detailsCard = new();
    private readonly TableLayoutPanel _detailsLayout = new();
    private readonly Label _lblDetailsTitle = new();
    private readonly TextBox _txtDetails = new();

    public ClientRecordsControl(ClientRecordsMode mode)
    {
        _mode = mode;

        (_title, _subtitle, _emptyText, _detailsTitle) = mode switch
        {
            ClientRecordsMode.Requests => (
                "My Requests",
                "Track the requests you have sent to the clinic.",
                "No requests yet. Use Send Request to create one.",
                "Request details"),
            ClientRecordsMode.MedicalHistory => (
                "Medical History",
                "Read-only records from your pets' clinic visits.",
                "No medical records yet.",
                "Record details"),
            ClientRecordsMode.Vaccinations => (
                "Vaccinations",
                "Vaccination dates and upcoming due reminders.",
                "No vaccinations recorded yet.",
                "Vaccination details"),
            _ => (
                "Payments",
                "Your clinic billing history and payment status.",
                "No payments recorded yet.",
                "Payment details")
        };

        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        DoubleBuffered = true;
        Font = Theme.BodyFont;

        InitializeUi();
        ConfigureColumns();
        _table = CreateTable();
        _view = new DataView(_table);
        _grid.DataSource = _view;
        ConfigureFilter();
        ConfigureStats();

        Load += ClientRecordsControl_Load;
    }

    private void InitializeUi()
    {
        _root.BackColor = Theme.PageBackground;
        _root.ColumnCount = 1;
        _root.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _root.Controls.Add(_headerLayout, 0, 0);
        _root.Controls.Add(_statsLayout, 0, 1);
        _root.Controls.Add(_toolbar, 0, 2);
        _root.Controls.Add(_mainLayout, 0, 3);
        _root.Dock = DockStyle.Fill;
        _root.Margin = new Padding(0);
        _root.RowCount = 4;
        _root.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        _root.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        _root.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _root.Size = new Size(1050, 620);
        _root.Name = "rootLayout";

        _headerLayout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _headerLayout.AutoSize = true;
        _headerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerLayout.BackColor = Theme.PageBackground;
        _headerLayout.ColumnCount = 2;
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        _headerLayout.Controls.Add(_headerTitle, 0, 0);
        _headerLayout.Controls.Add(_btnRefresh, 1, 0);
        _headerLayout.Margin = new Padding(0, 0, 0, 12);
        _headerLayout.RowCount = 1;
        _headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerLayout.Size = new Size(1050, 62);
        _headerLayout.Name = "headerLayout";

        _headerTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _headerTitle.AutoSize = true;
        _headerTitle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        _headerTitle.BackColor = Theme.PageBackground;
        _headerTitle.ColumnCount = 1;
        _headerTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _headerTitle.Controls.Add(_lblTitle, 0, 0);
        _headerTitle.Controls.Add(_lblSubtitle, 0, 1);
        _headerTitle.Margin = new Padding(0);
        _headerTitle.RowCount = 2;
        _headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _headerTitle.Size = new Size(930, 62);
        _headerTitle.Name = "headerTitle";

        _lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblTitle.AutoSize = true;
        _lblTitle.Font = Theme.PageTitleFont;
        _lblTitle.ForeColor = Theme.Text;
        _lblTitle.Margin = new Padding(0);
        _lblTitle.Text = _title;
        _lblTitle.UseMnemonic = false;
        _lblTitle.Name = "lblTitle";

        _lblSubtitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblSubtitle.AutoSize = true;
        _lblSubtitle.Font = Theme.BodyFont;
        _lblSubtitle.ForeColor = Theme.MutedText;
        _lblSubtitle.Margin = new Padding(0, 2, 0, 0);
        _lblSubtitle.Text = _subtitle;
        _lblSubtitle.UseMnemonic = false;
        _lblSubtitle.Name = "lblSubtitle";

        _btnRefresh.Anchor = AnchorStyles.Right;
        _btnRefresh.Cursor = Cursors.Hand;
        _btnRefresh.FlatAppearance.BorderSize = 0;
        _btnRefresh.FlatStyle = FlatStyle.Flat;
        _btnRefresh.Font = Theme.ButtonFont;
        _btnRefresh.Margin = new Padding(0);
        _btnRefresh.MinimumSize = new Size(0, 38);
        _btnRefresh.Size = new Size(120, 38);
        _btnRefresh.Text = "Refresh";
        _btnRefresh.UseMnemonic = false;
        _btnRefresh.Name = "btnRefresh";
        _btnRefresh.Click += btnRefresh_Click;

        _statsLayout.BackColor = Theme.PageBackground;
        _statsLayout.ColumnCount = 4;
        _statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        _statsLayout.Controls.Add(_stat1, 0, 0);
        _statsLayout.Controls.Add(_stat2, 1, 0);
        _statsLayout.Controls.Add(_stat3, 2, 0);
        _statsLayout.Controls.Add(_stat4, 3, 0);
        _statsLayout.Dock = DockStyle.Fill;
        _statsLayout.Margin = new Padding(0, 0, 0, 12);
        _statsLayout.RowCount = 1;
        _statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _statsLayout.Size = new Size(1050, 96);
        _statsLayout.Name = "statsLayout";

        ConfigureStatCard(_stat1, "—", "Total", Theme.Primary, "\uE8A5", new Padding(0, 0, 8, 0));
        ConfigureStatCard(_stat2, "—", "Metric", Theme.Info, "\uE787", new Padding(0, 0, 8, 0));
        ConfigureStatCard(_stat3, "—", "Metric", Theme.Pending, "\uE7BA", new Padding(0, 0, 8, 0));
        ConfigureStatCard(_stat4, "—", "Metric", Theme.Success, "\uE73E", new Padding(0));

        _toolbar.BackColor = Theme.PageBackground;
        _toolbar.ColumnCount = 2;
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _toolbar.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 170F));
        _toolbar.Controls.Add(_search, 0, 0);
        _toolbar.Controls.Add(_cmbFilter, 1, 0);
        _toolbar.Dock = DockStyle.Fill;
        _toolbar.Margin = new Padding(0, 0, 0, 12);
        _toolbar.RowCount = 1;
        _toolbar.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _toolbar.Size = new Size(1050, 38);
        _toolbar.Name = "toolbarLayout";

        _search.Dock = DockStyle.Fill;
        _search.Margin = new Padding(0, 0, 10, 0);
        _search.PlaceholderText = "Search...";
        _search.TextChanged += search_TextChanged;
        _search.Name = "searchBox";

        _cmbFilter.Dock = DockStyle.Fill;
        _cmbFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbFilter.FlatStyle = FlatStyle.Flat;
        _cmbFilter.Font = Theme.BodyFont;
        _cmbFilter.ForeColor = Theme.Text;
        _cmbFilter.BackColor = Theme.CardBackground;
        _cmbFilter.Margin = new Padding(0);
        _cmbFilter.Name = "cmbFilter";
        _cmbFilter.SelectedIndexChanged += cmbFilter_SelectedIndexChanged;

        _mainLayout.ColumnCount = 2;
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 70F));
        _mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 30F));
        _mainLayout.Controls.Add(_gridCard, 0, 0);
        _mainLayout.Controls.Add(_detailsCard, 1, 0);
        _mainLayout.Dock = DockStyle.Fill;
        _mainLayout.Margin = new Padding(0);
        _mainLayout.RowCount = 1;
        _mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _mainLayout.Size = new Size(1050, 438);
        _mainLayout.Name = "mainLayout";

        _gridCard.BackColor = Theme.CardBackground;
        _gridCard.BorderColor = Theme.Border;
        _gridCard.BorderWidth = 1;
        _gridCard.CornerRadius = 12;
        _gridCard.Controls.Add(_gridLayout);
        _gridCard.Dock = DockStyle.Fill;
        _gridCard.Margin = new Padding(0, 0, 12, 0);
        _gridCard.Padding = new Padding(14);
        _gridCard.Size = new Size(723, 438);
        _gridCard.Name = "cardResults";

        _gridLayout.BackColor = Theme.CardBackground;
        _gridLayout.ColumnCount = 1;
        _gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _gridLayout.Controls.Add(_lblResults, 0, 0);
        _gridLayout.Controls.Add(_gridHost, 0, 1);
        _gridLayout.Dock = DockStyle.Fill;
        _gridLayout.Margin = new Padding(0);
        _gridLayout.RowCount = 2;
        _gridLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _gridLayout.Size = new Size(695, 410);
        _gridLayout.Name = "resultsLayout";

        _lblResults.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblResults.AutoSize = true;
        _lblResults.Font = Theme.BodyStrongFont;
        _lblResults.ForeColor = Theme.Text;
        _lblResults.Margin = new Padding(0, 0, 0, 8);
        _lblResults.Text = "Results";
        _lblResults.UseMnemonic = false;
        _lblResults.Name = "lblResults";

        _gridHost.BackColor = Theme.CardBackground;
        _gridHost.Controls.Add(_grid);
        _gridHost.Controls.Add(_lblEmpty);
        _gridHost.Dock = DockStyle.Fill;
        _gridHost.Margin = new Padding(0);
        _gridHost.Name = "gridHost";

        _grid.AutoGenerateColumns = false;
        _grid.Dock = DockStyle.Fill;
        _grid.Margin = new Padding(0);
        _grid.MultiSelect = false;
        _grid.ReadOnly = true;
        _grid.Name = "dgvResults";
        _grid.SelectionChanged += grid_SelectionChanged;

        _lblEmpty.Dock = DockStyle.Fill;
        _lblEmpty.Font = Theme.BodyFont;
        _lblEmpty.ForeColor = Theme.MutedText;
        _lblEmpty.Text = _emptyText;
        _lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        _lblEmpty.UseMnemonic = false;
        _lblEmpty.Visible = false;
        _lblEmpty.Name = "lblEmpty";

        _detailsCard.BackColor = Theme.CardBackground;
        _detailsCard.BorderColor = Theme.Border;
        _detailsCard.BorderWidth = 1;
        _detailsCard.CornerRadius = 12;
        _detailsCard.Controls.Add(_detailsLayout);
        _detailsCard.Dock = DockStyle.Fill;
        _detailsCard.Margin = new Padding(0);
        _detailsCard.Padding = new Padding(14);
        _detailsCard.Size = new Size(315, 438);
        _detailsCard.Name = "cardDetails";

        _detailsLayout.BackColor = Theme.CardBackground;
        _detailsLayout.ColumnCount = 1;
        _detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        _detailsLayout.Controls.Add(_lblDetailsTitle, 0, 0);
        _detailsLayout.Controls.Add(_txtDetails, 0, 1);
        _detailsLayout.Dock = DockStyle.Fill;
        _detailsLayout.Margin = new Padding(0);
        _detailsLayout.RowCount = 2;
        _detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        _detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        _detailsLayout.Size = new Size(287, 410);
        _detailsLayout.Name = "detailsLayout";

        _lblDetailsTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        _lblDetailsTitle.AutoSize = true;
        _lblDetailsTitle.Font = Theme.SectionTitleFont;
        _lblDetailsTitle.ForeColor = Theme.Text;
        _lblDetailsTitle.Margin = new Padding(0, 0, 0, 8);
        _lblDetailsTitle.Text = _detailsTitle;
        _lblDetailsTitle.UseMnemonic = false;
        _lblDetailsTitle.Name = "lblDetailsTitle";

        _txtDetails.BackColor = Theme.CardBackground;
        _txtDetails.BorderStyle = BorderStyle.None;
        _txtDetails.Dock = DockStyle.Fill;
        _txtDetails.Font = Theme.BodyFont;
        _txtDetails.ForeColor = Theme.MutedText;
        _txtDetails.Margin = new Padding(0);
        _txtDetails.Multiline = true;
        _txtDetails.ReadOnly = true;
        _txtDetails.ScrollBars = ScrollBars.Vertical;
        _txtDetails.TabStop = false;
        _txtDetails.Text = "Select a row to view details.";
        _txtDetails.WordWrap = true;
        _txtDetails.Name = "txtDetails";

        Controls.Add(_root);
    }

    private static void ConfigureStatCard(
        StatCard card,
        string value,
        string title,
        Color accent,
        string glyph,
        Padding margin)
    {
        card.AccentColor = accent;
        card.Dock = DockStyle.Fill;
        card.IconGlyph = glyph;
        card.Margin = margin;
        card.Title = title;
        card.Value = value;
    }

    private void ConfigureFilter()
    {
        _cmbFilter.Items.Clear();
        _cmbFilter.Items.Add(_mode == ClientRecordsMode.MedicalHistory ? "All pets" : "All statuses");

        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                _cmbFilter.Items.AddRange(new object[] { "Pending", "Approved", "Rejected", "Completed", "Cancelled" });
                break;
            case ClientRecordsMode.MedicalHistory:
                foreach (string name in _petNames.Values.OrderBy(x => x))
                    _cmbFilter.Items.Add(name);
                break;
            case ClientRecordsMode.Vaccinations:
                _cmbFilter.Items.AddRange(new object[] { "Due soon", "Overdue", "Up to date", "No due date" });
                break;
            case ClientRecordsMode.Payments:
                _cmbFilter.Items.AddRange(new object[] { "Paid", "Unpaid", "Partial", "Refunded" });
                break;
        }

        _cmbFilter.SelectedIndex = 0;
    }

    private void ConfigureStats()
    {
        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                _stat1.Title = "All requests";
                _stat2.Title = "Pending";
                _stat3.Title = "Approved";
                _stat4.Title = "Completed";
                break;
            case ClientRecordsMode.MedicalHistory:
                _stat1.Title = "Records";
                _stat2.Title = "Pets covered";
                _stat3.Title = "Last record";
                _stat4.Title = "Prescriptions";
                _stat2.AccentColor = Theme.Info;
                _stat3.AccentColor = Theme.Success;
                _stat4.AccentColor = Theme.Pending;
                break;
            case ClientRecordsMode.Vaccinations:
                _stat1.Title = "Vaccinations";
                _stat2.Title = "Due soon";
                _stat3.Title = "Overdue";
                _stat4.Title = "Up to date";
                break;
            case ClientRecordsMode.Payments:
                _stat1.Title = "Total billed";
                _stat2.Title = "Paid";
                _stat3.Title = "Outstanding";
                _stat4.Title = "Payments";
                break;
        }
    }

    private void ConfigureColumns()
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = "Id",
            DataPropertyName = "Id",
            Visible = false
        });

        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                AddTextColumn("Type", 32, "Type");
                AddTextColumn("Pet", 24, "Pet");
                AddTextColumn("Created", 24, "Created");
                AddTextColumn("Status", 20, "Status");
                _grid.EnableStatusChips("Status");
                _search.PlaceholderText = "Search requests...";
                break;
            case ClientRecordsMode.MedicalHistory:
                AddTextColumn("Date", 18, "Date");
                AddTextColumn("Pet", 18, "Pet");
                AddTextColumn("Diagnosis", 26, "Diagnosis");
                AddTextColumn("Treatment", 23, "Treatment");
                AddTextColumn("Prescription", 15, "Prescription");
                _search.PlaceholderText = "Search diagnosis, treatment, or pet...";
                break;
            case ClientRecordsMode.Vaccinations:
                AddTextColumn("Pet", 22, "Pet");
                AddTextColumn("Vaccine", 23, "Vaccine");
                AddTextColumn("Date Given", 19, "Given");
                AddTextColumn("Next Due", 18, "Next due");
                AddTextColumn("Status", 18, "Status");
                _grid.EnableStatusChips("Status");
                _search.PlaceholderText = "Search vaccine or pet...";
                break;
            case ClientRecordsMode.Payments:
                AddTextColumn("Date", 15, "Date");
                AddTextColumn("Pet", 15, "Pet");
                AddTextColumn("Service", 20, "Service");
                AddTextColumn("Amount", 14, "Amount");
                AddTextColumn("Method", 16, "Method");
                AddTextColumn("Status", 14, "Status");
                _grid.EnableStatusChips("Status");
                _search.PlaceholderText = "Search service, method, or status...";
                break;
        }
    }

    private void AddTextColumn(string dataProperty, float fillWeight, string header)
    {
        _grid.Columns.Add(new DataGridViewTextBoxColumn
        {
            Name = dataProperty,
            DataPropertyName = dataProperty,
            HeaderText = header,
            FillWeight = fillWeight,
            ReadOnly = true,
            SortMode = DataGridViewColumnSortMode.NotSortable
        });
    }

    private DataTable CreateTable()
    {
        DataTable table = new();

        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                table.Columns.Add("Id", typeof(long));
                table.Columns.Add("Type", typeof(string));
                table.Columns.Add("Pet", typeof(string));
                table.Columns.Add("Created", typeof(string));
                table.Columns.Add("Status", typeof(string));
                break;
            case ClientRecordsMode.MedicalHistory:
                table.Columns.Add("Id", typeof(long));
                table.Columns.Add("Date", typeof(string));
                table.Columns.Add("Pet", typeof(string));
                table.Columns.Add("Diagnosis", typeof(string));
                table.Columns.Add("Treatment", typeof(string));
                table.Columns.Add("Prescription", typeof(string));
                break;
            case ClientRecordsMode.Vaccinations:
                table.Columns.Add("Id", typeof(long));
                table.Columns.Add("Pet", typeof(string));
                table.Columns.Add("Vaccine", typeof(string));
                table.Columns.Add("Date Given", typeof(string));
                table.Columns.Add("Next Due", typeof(string));
                table.Columns.Add("Status", typeof(string));
                break;
            case ClientRecordsMode.Payments:
                table.Columns.Add("Id", typeof(long));
                table.Columns.Add("Date", typeof(string));
                table.Columns.Add("Pet", typeof(string));
                table.Columns.Add("Service", typeof(string));
                table.Columns.Add("Amount", typeof(string));
                table.Columns.Add("Method", typeof(string));
                table.Columns.Add("Status", typeof(string));
                break;
        }

        return table;
    }

    private async void ClientRecordsControl_Load(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private async void btnRefresh_Click(object? sender, EventArgs e) =>
        await LoadDataAsync();

    private void search_TextChanged(object? sender, EventArgs e) => ApplyFilter();

    private void cmbFilter_SelectedIndexChanged(object? sender, EventArgs e) => ApplyFilter();

    private async Task LoadDataAsync()
    {
        if (Session.OwnerId is not long ownerId)
        {
            _lblSubtitle.Text = "Client profile not found. Please sign in again.";
            _lblSubtitle.ForeColor = Theme.Danger;
            return;
        }

        SetBusy(true, "Refreshing...");

        try
        {
            ClearLookups();

            var petsRes = await SupabaseService.Instance.Client
                .From<Pet>()
                .Where(p => p.OwnerId == ownerId)
                .Get();
            _pets.AddRange(petsRes.Models.OrderBy(p => p.Name));

            foreach (Pet pet in _pets)
                _petNames[pet.PetId] = pet.Name;

            var petIds = _pets.Select(p => p.PetId).ToHashSet();

            switch (_mode)
            {
                case ClientRecordsMode.Requests:
                {
                    var res = await SupabaseService.Instance.Client
                        .From<ClientRequest>()
                        .Where(r => r.OwnerId == ownerId)
                        .Get();
                    _requests = res.Models.OrderByDescending(r => r.CreatedAt).ToList();
                    break;
                }
                case ClientRecordsMode.MedicalHistory:
                {
                    await LoadAppointmentsAsync(petIds);
                    var appointmentIds = _appointmentsById.Keys.ToHashSet();
                    var res = await SupabaseService.Instance.Client.From<MedicalRecord>().Get();
                    _records = res.Models
                        .Where(r => appointmentIds.Contains(r.AppointmentId))
                        .OrderByDescending(r => r.RecordId)
                        .ToList();
                    break;
                }
                case ClientRecordsMode.Vaccinations:
                {
                    var res = await SupabaseService.Instance.Client.From<Vaccination>().Get();
                    _vaccinations = res.Models
                        .Where(v => petIds.Contains(v.PetId))
                        .OrderByDescending(v => v.DateGiven)
                        .ToList();

                    var vetRes = await SupabaseService.Instance.Client.From<Veterinarian>().Get();
                    _vets.AddRange(vetRes.Models.OrderBy(v => v.LastName));
                    foreach (Veterinarian vet in _vets)
                        _vetNames[vet.VetId] = vet.FullName;
                    break;
                }
                case ClientRecordsMode.Payments:
                {
                    await LoadAppointmentsAsync(petIds);
                    var appointmentIds = _appointmentsById.Keys.ToHashSet();
                    var res = await SupabaseService.Instance.Client.From<Payment>().Get();
                    _payments = res.Models
                        .Where(p => appointmentIds.Contains(p.AppointmentId))
                        .OrderByDescending(p => p.PaymentDate ?? DateTime.MinValue)
                        .ToList();

                    var serviceRes = await SupabaseService.Instance.Client.From<Service>().Get();
                    _services.AddRange(serviceRes.Models);
                    foreach (Service service in _services)
                        _serviceNames[service.ServiceId] = service.ServiceName;
                    break;
                }
            }

            BuildTable();
            ConfigureFilter();
            UpdateStats();
            ApplyFilter();

            if (_grid.Rows.Count > 0)
                SelectFirstRow();
            else
                ShowNoSelection();

            _lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · {_subtitle}";
            _lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch (Exception ex)
        {
            _lblSubtitle.Text = "Unable to load records. Use Refresh to try again.";
            _lblSubtitle.ForeColor = Theme.Danger;
            MessageBox.Show(
                $"Failed to load records: {ex.Message}",
                AppConfig.AppName,
                MessageBoxButtons.OK,
                MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private async Task LoadAppointmentsAsync(HashSet<long> petIds)
    {
        var res = await SupabaseService.Instance.Client.From<Appointment>().Get();
        _appointments.AddRange(res.Models.Where(a => petIds.Contains(a.PetId)));

        foreach (Appointment appointment in _appointments)
            _appointmentsById[appointment.AppointmentId] = appointment;
    }

    private void ClearLookups()
    {
        _pets.Clear();
        _appointments.Clear();
        _services.Clear();
        _vets.Clear();
        _requests.Clear();
        _records.Clear();
        _vaccinations.Clear();
        _payments.Clear();
        _petNames.Clear();
        _serviceNames.Clear();
        _vetNames.Clear();
        _appointmentsById.Clear();
    }

    private void BuildTable()
    {
        _table = CreateTable();

        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                foreach (ClientRequest request in _requests)
                {
                    _table.Rows.Add(
                        request.RequestId,
                        request.RequestType,
                        PetName(request.PetId),
                        request.CreatedAt.ToLocalTime().ToString("MMM d, yyyy"),
                        request.Status);
                }
                break;

            case ClientRecordsMode.MedicalHistory:
                foreach (var item in _records
                    .Select(record => new
                    {
                        Record = record,
                        Appointment = _appointmentsById.GetValueOrDefault(record.AppointmentId)
                    })
                    .OrderByDescending(x => x.Appointment?.AppointmentDate ?? DateTime.MinValue))
                {
                    _table.Rows.Add(
                        item.Record.RecordId,
                        item.Appointment?.AppointmentDate.ToLocalTime().ToString("MMM d, yyyy") ?? "—",
                        PetName(item.Appointment?.PetId),
                        item.Record.Diagnosis,
                        item.Record.Treatment,
                        item.Record.Prescription ?? "—");
                }
                break;

            case ClientRecordsMode.Vaccinations:
                foreach (Vaccination vaccination in _vaccinations)
                {
                    _table.Rows.Add(
                        vaccination.VaccinationId,
                        PetName(vaccination.PetId),
                        vaccination.VaccineName,
                        vaccination.DateGiven.ToString("MMM d, yyyy"),
                        vaccination.NextDueDate?.ToString("MMM d, yyyy") ?? "—",
                        VaccineStatus(vaccination));
                }
                break;

            case ClientRecordsMode.Payments:
                foreach (var item in _payments
                    .Select(payment => new
                    {
                        Payment = payment,
                        Appointment = _appointmentsById.GetValueOrDefault(payment.AppointmentId)
                    }))
                {
                    DateTime? date = item.Payment.PaymentDate ?? item.Appointment?.AppointmentDate;
                    _table.Rows.Add(
                        item.Payment.PaymentId,
                        date?.ToLocalTime().ToString("MMM d, yyyy") ?? "—",
                        PetName(item.Appointment?.PetId),
                        ServiceName(item.Appointment?.ServiceId),
                        FormatMoney(item.Payment.Amount),
                        item.Payment.PaymentMethod,
                        item.Payment.PaymentStatus);
                }
                break;
        }

        _view = new DataView(_table);
        _grid.DataSource = _view;
    }

    private void UpdateStats()
    {
        switch (_mode)
        {
            case ClientRecordsMode.Requests:
                _stat1.Value = _requests.Count.ToString();
                _stat2.Value = _requests.Count(r => IsStatus(r.Status, "Pending")).ToString();
                _stat3.Value = _requests.Count(r => IsStatus(r.Status, "Approved")).ToString();
                _stat4.Value = _requests.Count(r => IsStatus(r.Status, "Completed")).ToString();
                break;

            case ClientRecordsMode.MedicalHistory:
                _stat1.Value = _records.Count.ToString();
                _stat2.Value = _records
                    .Select(r => _appointmentsById.GetValueOrDefault(r.AppointmentId)?.PetId)
                    .Where(id => id.HasValue)
                    .Distinct()
                    .Count()
                    .ToString();

                DateTime? lastRecord = _records
                    .Select(r => _appointmentsById.GetValueOrDefault(r.AppointmentId)?.AppointmentDate)
                    .Where(date => date.HasValue)
                    .Max();
                _stat3.Value = lastRecord?.ToLocalTime().ToString("MMM d") ?? "—";
                _stat4.Value = _records.Count(r => !string.IsNullOrWhiteSpace(r.Prescription)).ToString();
                break;

            case ClientRecordsMode.Vaccinations:
                int dueSoon = _vaccinations.Count(v => VaccineStatus(v) == "Due soon");
                int overdue = _vaccinations.Count(v => VaccineStatus(v) == "Overdue");
                _stat1.Value = _vaccinations.Count.ToString();
                _stat2.Value = dueSoon.ToString();
                _stat3.Value = overdue.ToString();
                _stat4.Value = _vaccinations.Count(v => VaccineStatus(v) == "Up to date").ToString();
                break;

            case ClientRecordsMode.Payments:
                decimal total = _payments.Sum(p => p.Amount);
                decimal paid = _payments.Where(p => IsStatus(p.PaymentStatus, "Paid")).Sum(p => p.Amount);
                decimal outstanding = _payments
                    .Where(p => IsStatus(p.PaymentStatus, "Unpaid") || IsStatus(p.PaymentStatus, "Partial"))
                    .Sum(p => p.Amount);
                _stat1.Value = FormatMoneyCompact(total);
                _stat2.Value = FormatMoneyCompact(paid);
                _stat3.Value = FormatMoneyCompact(outstanding);
                _stat4.Value = _payments.Count.ToString();
                break;
        }
    }

    private void ApplyFilter()
    {
        List<string> filters = new();
        string search = _search.Text.Trim().Replace("'", "''");

        if (search.Length > 0)
        {
            var searchParts = _table.Columns
                .Cast<DataColumn>()
                .Where(column => column.ColumnName != "Id")
                .Select(column => $"[{column.ColumnName}] LIKE '%{search}%'");
            filters.Add($"({string.Join(" OR ", searchParts)})");
        }

        if (_cmbFilter.SelectedIndex > 0 && _cmbFilter.SelectedItem is string filterValue)
        {
            string escaped = filterValue.Replace("'", "''");
            filters.Add(_mode == ClientRecordsMode.MedicalHistory
                ? $"[Pet] = '{escaped}'"
                : $"[Status] = '{escaped}'");
        }

        _view.RowFilter = filters.Count == 0 ? string.Empty : string.Join(" AND ", filters);

        int count = _view.Count;
        _lblResults.Text = count == 1 ? "1 result" : $"{count} results";
        _lblEmpty.Visible = count == 0;
        _grid.Visible = count > 0;

        if (count == 0)
            ShowNoSelection();
    }

    private void grid_SelectionChanged(object? sender, EventArgs e)
    {
        if (_grid.CurrentRow?.Cells["Id"].Value is not long id)
        {
            ShowNoSelection();
            return;
        }

        _txtDetails.ForeColor = Theme.Text;
        _txtDetails.Text = _mode switch
        {
            ClientRecordsMode.Requests => BuildRequestDetails(id),
            ClientRecordsMode.MedicalHistory => BuildMedicalRecordDetails(id),
            ClientRecordsMode.Vaccinations => BuildVaccinationDetails(id),
            _ => BuildPaymentDetails(id)
        };
        _txtDetails.SelectionStart = 0;
    }

    private string BuildRequestDetails(long id)
    {
        ClientRequest? request = _requests.FirstOrDefault(r => r.RequestId == id);
        if (request == null) return "Request not found.";

        return Join(
            Field("Request type", request.RequestType),
            Field("Pet", PetName(request.PetId)),
            Field("Status", request.Status),
            Field("Submitted", request.CreatedAt.ToLocalTime().ToString("MMM d, yyyy h:mm tt")),
            Field("Details", request.Details),
            Field("Clinic response", string.IsNullOrWhiteSpace(request.AdminResponse)
                ? "Awaiting clinic response."
                : request.AdminResponse));
    }

    private string BuildMedicalRecordDetails(long id)
    {
        MedicalRecord? record = _records.FirstOrDefault(r => r.RecordId == id);
        if (record == null) return "Medical record not found.";

        Appointment? appointment = _appointmentsById.GetValueOrDefault(record.AppointmentId);

        return Join(
            Field("Visit date", appointment?.AppointmentDate.ToLocalTime().ToString("MMM d, yyyy h:mm tt") ?? "—"),
            Field("Pet", PetName(appointment?.PetId)),
            Field("Diagnosis", record.Diagnosis),
            Field("Treatment", record.Treatment),
            Field("Prescription", record.Prescription),
            Field("Notes", record.Notes));
    }

    private string BuildVaccinationDetails(long id)
    {
        Vaccination? vaccination = _vaccinations.FirstOrDefault(v => v.VaccinationId == id);
        if (vaccination == null) return "Vaccination not found.";

        return Join(
            Field("Pet", PetName(vaccination.PetId)),
            Field("Vaccine", vaccination.VaccineName),
            Field("Veterinarian", VetName(vaccination.VetId)),
            Field("Date given", vaccination.DateGiven.ToString("MMM d, yyyy")),
            Field("Next due", vaccination.NextDueDate?.ToString("MMM d, yyyy") ?? "Not set"),
            Field("Status", VaccineStatus(vaccination)));
    }

    private string BuildPaymentDetails(long id)
    {
        Payment? payment = _payments.FirstOrDefault(p => p.PaymentId == id);
        if (payment == null) return "Payment not found.";

        Appointment? appointment = _appointmentsById.GetValueOrDefault(payment.AppointmentId);

        return Join(
            Field("Pet", PetName(appointment?.PetId)),
            Field("Service", ServiceName(appointment?.ServiceId)),
            Field("Appointment", appointment?.AppointmentDate.ToLocalTime().ToString("MMM d, yyyy h:mm tt") ?? "—"),
            Field("Amount", FormatMoneyExact(payment.Amount)),
            Field("Method", payment.PaymentMethod),
            Field("Status", payment.PaymentStatus),
            Field("Paid on", payment.PaymentDate?.ToLocalTime().ToString("MMM d, yyyy h:mm tt") ?? "—"));
    }

    private static string Join(params string[] values) =>
        string.Join(Environment.NewLine, values).TrimEnd();

    private static string Field(string label, string? value) =>
        $"{label}{Environment.NewLine}{(string.IsNullOrWhiteSpace(value) ? "—" : value.Trim())}{Environment.NewLine}{Environment.NewLine}";

    private static bool IsStatus(string? actual, string expected) =>
        string.Equals(actual?.Trim(), expected, StringComparison.OrdinalIgnoreCase);

    private static string VaccineStatus(Vaccination vaccination)
    {
        if (!vaccination.NextDueDate.HasValue)
            return "No due date";

        DateTime due = vaccination.NextDueDate.Value.Date;
        DateTime today = DateTime.Today;

        if (due < today)
            return "Overdue";
        if (due <= today.AddDays(30))
            return "Due soon";
        return "Up to date";
    }

    private string PetName(long? petId) =>
        petId.HasValue && _petNames.TryGetValue(petId.Value, out string? name) ? name : "—";

    private string ServiceName(long? serviceId) =>
        serviceId.HasValue && _serviceNames.TryGetValue(serviceId.Value, out string? name) ? name : "—";

    private string VetName(long vetId) =>
        _vetNames.TryGetValue(vetId, out string? name) ? name : "—";

    private static string FormatMoney(decimal value) =>
        $"₱{value:N2}";

    private static string FormatMoneyExact(decimal value) =>
        $"₱{value:N2}";

    private static string FormatMoneyCompact(decimal value)
    {
        if (value >= 1_000_000m)
            return $"₱{value / 1_000_000m:0.#}M";
        if (value >= 1_000m)
            return $"₱{value / 1_000m:0.#}k";
        return $"₱{value:0.##}";
    }

    private void SelectFirstRow()
    {
        if (_grid.Rows.Count == 0 || _grid.Columns.Count < 2)
            return;

        _grid.ClearSelection();
        _grid.CurrentCell = _grid.Rows[0].Cells[1];
        _grid.Rows[0].Selected = true;
    }

    private void ShowNoSelection()
    {
        _txtDetails.ForeColor = Theme.MutedText;
        _txtDetails.Text = "Select a row to view details.";
    }

    private void SetBusy(bool busy, string? message = null)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        _btnRefresh.Enabled = !busy;
        _btnRefresh.Text = busy ? "Loading..." : "Refresh";
        _search.Enabled = !busy;
        _cmbFilter.Enabled = !busy;
        _grid.Enabled = !busy;

        if (!string.IsNullOrWhiteSpace(message))
        {
            _lblSubtitle.Text = message;
            _lblSubtitle.ForeColor = Theme.MutedText;
        }
    }
}
