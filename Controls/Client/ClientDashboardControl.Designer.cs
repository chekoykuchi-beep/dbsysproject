using PawsAndPulseMedicalCare.Controls;

namespace PawsAndPulseMedicalCare.Controls.Client;

partial class ClientDashboardControl
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private TableLayoutPanel headerLayout;
    private TableLayoutPanel headerTitle;
    private Label lblTitle;
    private Label lblSubtitle;
    private SecondaryButton btnRefresh;
    private TableLayoutPanel statsLayout;
    private StatCard statPets;
    private StatCard statUpcoming;
    private StatCard statRequests;
    private StatCard statCompleted;
    private TableLayoutPanel mainLayout;
    private RoundedPanel cardUpcoming;
    private TableLayoutPanel upcomingLayout;
    private Label lblUpcomingTitle;
    private Panel pnlUpcomingHost;
    private StyledDataGridView dgvUpcoming;
    private DataGridViewTextBoxColumn colUpcomingPet;
    private DataGridViewTextBoxColumn colUpcomingService;
    private DataGridViewTextBoxColumn colUpcomingWhen;
    private DataGridViewTextBoxColumn colUpcomingStatus;
    private Label lblUpcomingEmpty;
    private TableLayoutPanel rightColumn;
    private RoundedPanel cardPets;
    private TableLayoutPanel petsLayout;
    private Label lblPetsTitle;
    private Panel pnlPetsHost;
    private StyledDataGridView dgvPets;
    private DataGridViewTextBoxColumn colPetName;
    private DataGridViewTextBoxColumn colPetSpecies;
    private DataGridViewTextBoxColumn colPetBreed;
    private Label lblPetsEmpty;
    private RoundedPanel cardRequests;
    private TableLayoutPanel requestsLayout;
    private Label lblRequestsTitle;
    private Panel pnlRequestsHost;
    private StyledDataGridView dgvRequests;
    private DataGridViewTextBoxColumn colRequestType;
    private DataGridViewTextBoxColumn colRequestStatus;
    private Label lblRequestsEmpty;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null))
        {
            components.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        rootLayout = new TableLayoutPanel();
        headerLayout = new TableLayoutPanel();
        headerTitle = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        btnRefresh = new SecondaryButton();
        statsLayout = new TableLayoutPanel();
        statPets = new StatCard();
        statUpcoming = new StatCard();
        statRequests = new StatCard();
        statCompleted = new StatCard();
        mainLayout = new TableLayoutPanel();
        cardUpcoming = new RoundedPanel();
        upcomingLayout = new TableLayoutPanel();
        lblUpcomingTitle = new Label();
        pnlUpcomingHost = new Panel();
        dgvUpcoming = new StyledDataGridView();
        colUpcomingPet = new DataGridViewTextBoxColumn();
        colUpcomingService = new DataGridViewTextBoxColumn();
        colUpcomingWhen = new DataGridViewTextBoxColumn();
        colUpcomingStatus = new DataGridViewTextBoxColumn();
        lblUpcomingEmpty = new Label();
        rightColumn = new TableLayoutPanel();
        cardPets = new RoundedPanel();
        petsLayout = new TableLayoutPanel();
        lblPetsTitle = new Label();
        pnlPetsHost = new Panel();
        dgvPets = new StyledDataGridView();
        colPetName = new DataGridViewTextBoxColumn();
        colPetSpecies = new DataGridViewTextBoxColumn();
        colPetBreed = new DataGridViewTextBoxColumn();
        lblPetsEmpty = new Label();
        cardRequests = new RoundedPanel();
        requestsLayout = new TableLayoutPanel();
        lblRequestsTitle = new Label();
        pnlRequestsHost = new Panel();
        dgvRequests = new StyledDataGridView();
        colRequestType = new DataGridViewTextBoxColumn();
        colRequestStatus = new DataGridViewTextBoxColumn();
        lblRequestsEmpty = new Label();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitle.SuspendLayout();
        statsLayout.SuspendLayout();
        mainLayout.SuspendLayout();
        cardUpcoming.SuspendLayout();
        upcomingLayout.SuspendLayout();
        pnlUpcomingHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUpcoming).BeginInit();
        rightColumn.SuspendLayout();
        cardPets.SuspendLayout();
        petsLayout.SuspendLayout();
        pnlPetsHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvPets).BeginInit();
        cardRequests.SuspendLayout();
        requestsLayout.SuspendLayout();
        pnlRequestsHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Theme.PageBackground;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(statsLayout, 0, 1);
        rootLayout.Controls.Add(mainLayout, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 108F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1050, 620);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        headerLayout.AutoSize = true;
        headerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        headerLayout.BackColor = Theme.PageBackground;
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 120F));
        headerLayout.Controls.Add(headerTitle, 0, 0);
        headerLayout.Controls.Add(btnRefresh, 1, 0);
        headerLayout.Location = new Point(0, 0);
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerLayout.Size = new Size(1050, 62);
        headerLayout.TabIndex = 0;
        // 
        // headerTitle
        // 
        headerTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        headerTitle.AutoSize = true;
        headerTitle.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        headerTitle.BackColor = Theme.PageBackground;
        headerTitle.ColumnCount = 1;
        headerTitle.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerTitle.Controls.Add(lblTitle, 0, 0);
        headerTitle.Controls.Add(lblSubtitle, 0, 1);
        headerTitle.Location = new Point(0, 0);
        headerTitle.Margin = new Padding(0);
        headerTitle.Name = "headerTitle";
        headerTitle.RowCount = 2;
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.Size = new Size(930, 62);
        headerTitle.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Theme.Text;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(0);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(930, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Dashboard";
        lblTitle.UseMnemonic = false;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Theme.MutedText;
        lblSubtitle.Location = new Point(0, 43);
        lblSubtitle.Margin = new Padding(0, 2, 0, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(930, 19);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "A quick look at your pets, visits, and requests.";
        lblSubtitle.UseMnemonic = false;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Right;
        btnRefresh.BackColor = Color.Transparent;
        btnRefresh.BorderColor = Theme.Primary;
        btnRefresh.BorderWidth = 1;
        btnRefresh.CornerRadius = 8;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.DisabledForeColor = Theme.MutedText;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRefresh.ForeColor = Theme.Primary;
        btnRefresh.HoverBackColor = Theme.TealTint;
        btnRefresh.Location = new Point(930, 12);
        btnRefresh.Margin = new Padding(0);
        btnRefresh.MinimumSize = new Size(0, 38);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.NormalBackColor = Theme.CardBackground;
        btnRefresh.PressedBackColor = Theme.TealTintStrong;
        btnRefresh.Size = new Size(120, 38);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseMnemonic = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // statsLayout
        // 
        statsLayout.BackColor = Theme.PageBackground;
        statsLayout.ColumnCount = 4;
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 25F));
        statsLayout.Controls.Add(statPets, 0, 0);
        statsLayout.Controls.Add(statUpcoming, 1, 0);
        statsLayout.Controls.Add(statRequests, 2, 0);
        statsLayout.Controls.Add(statCompleted, 3, 0);
        statsLayout.Dock = DockStyle.Fill;
        statsLayout.Location = new Point(0, 74);
        statsLayout.Margin = new Padding(0, 0, 0, 12);
        statsLayout.Name = "statsLayout";
        statsLayout.RowCount = 1;
        statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statsLayout.Size = new Size(1050, 96);
        statsLayout.TabIndex = 1;
        // 
        // statPets
        // 
        statPets.AccentColor = Theme.Primary;
        statPets.BackColor = Theme.PageBackground;
        statPets.Dock = DockStyle.Fill;
        statPets.IconGlyph = "\uE716";
        statPets.Location = new Point(0, 0);
        statPets.Margin = new Padding(0, 0, 8, 0);
        statPets.Name = "statPets";
        statPets.Size = new Size(254, 96);
        statPets.TabIndex = 0;
        statPets.Title = "My pets";
        statPets.Value = "—";
        // 
        // statUpcoming
        // 
        statUpcoming.AccentColor = Theme.Info;
        statUpcoming.BackColor = Theme.PageBackground;
        statUpcoming.Dock = DockStyle.Fill;
        statUpcoming.IconGlyph = "\uE787";
        statUpcoming.Location = new Point(262, 0);
        statUpcoming.Margin = new Padding(0, 0, 8, 0);
        statUpcoming.Name = "statUpcoming";
        statUpcoming.Size = new Size(254, 96);
        statUpcoming.TabIndex = 1;
        statUpcoming.Title = "Upcoming visits";
        statUpcoming.Value = "—";
        // 
        // statRequests
        // 
        statRequests.AccentColor = Theme.Pending;
        statRequests.BackColor = Theme.PageBackground;
        statRequests.Dock = DockStyle.Fill;
        statRequests.IconGlyph = "\uE715";
        statRequests.Location = new Point(524, 0);
        statRequests.Margin = new Padding(0, 0, 8, 0);
        statRequests.Name = "statRequests";
        statRequests.Size = new Size(254, 96);
        statRequests.TabIndex = 2;
        statRequests.Title = "Pending requests";
        statRequests.Value = "—";
        // 
        // statCompleted
        // 
        statCompleted.AccentColor = Theme.Success;
        statCompleted.BackColor = Theme.PageBackground;
        statCompleted.Dock = DockStyle.Fill;
        statCompleted.IconGlyph = "\uE738";
        statCompleted.Location = new Point(786, 0);
        statCompleted.Margin = new Padding(0);
        statCompleted.Name = "statCompleted";
        statCompleted.Size = new Size(264, 96);
        statCompleted.TabIndex = 3;
        statCompleted.Title = "Completed visits";
        statCompleted.Value = "—";
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        mainLayout.Controls.Add(cardUpcoming, 0, 0);
        mainLayout.Controls.Add(rightColumn, 1, 0);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 182);
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 1;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1050, 438);
        mainLayout.TabIndex = 2;
        // 
        // cardUpcoming
        // 
        cardUpcoming.BackColor = Theme.CardBackground;
        cardUpcoming.BorderColor = Theme.Border;
        cardUpcoming.BorderWidth = 1;
        cardUpcoming.Controls.Add(upcomingLayout);
        cardUpcoming.CornerRadius = 12;
        cardUpcoming.Dock = DockStyle.Fill;
        cardUpcoming.Location = new Point(0, 0);
        cardUpcoming.Margin = new Padding(0, 0, 12, 0);
        cardUpcoming.Name = "cardUpcoming";
        cardUpcoming.Padding = new Padding(16);
        cardUpcoming.Size = new Size(639, 438);
        cardUpcoming.TabIndex = 0;
        // 
        // upcomingLayout
        // 
        upcomingLayout.BackColor = Theme.CardBackground;
        upcomingLayout.ColumnCount = 1;
        upcomingLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        upcomingLayout.Controls.Add(lblUpcomingTitle, 0, 0);
        upcomingLayout.Controls.Add(pnlUpcomingHost, 0, 1);
        upcomingLayout.Dock = DockStyle.Fill;
        upcomingLayout.Location = new Point(16, 16);
        upcomingLayout.Margin = new Padding(0);
        upcomingLayout.Name = "upcomingLayout";
        upcomingLayout.RowCount = 2;
        upcomingLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        upcomingLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        upcomingLayout.Size = new Size(607, 406);
        upcomingLayout.TabIndex = 0;
        // 
        // lblUpcomingTitle
        // 
        lblUpcomingTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblUpcomingTitle.AutoSize = true;
        lblUpcomingTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblUpcomingTitle.ForeColor = Theme.Text;
        lblUpcomingTitle.Location = new Point(0, 0);
        lblUpcomingTitle.Margin = new Padding(0, 0, 0, 10);
        lblUpcomingTitle.Name = "lblUpcomingTitle";
        lblUpcomingTitle.Size = new Size(607, 30);
        lblUpcomingTitle.TabIndex = 0;
        lblUpcomingTitle.Text = "Upcoming appointments";
        lblUpcomingTitle.UseMnemonic = false;
        // 
        // pnlUpcomingHost
        // 
        pnlUpcomingHost.BackColor = Theme.CardBackground;
        pnlUpcomingHost.Controls.Add(dgvUpcoming);
        pnlUpcomingHost.Controls.Add(lblUpcomingEmpty);
        pnlUpcomingHost.Dock = DockStyle.Fill;
        pnlUpcomingHost.Location = new Point(0, 40);
        pnlUpcomingHost.Margin = new Padding(0);
        pnlUpcomingHost.Name = "pnlUpcomingHost";
        pnlUpcomingHost.Size = new Size(607, 366);
        pnlUpcomingHost.TabIndex = 1;
        // 
        // dgvUpcoming
        // 
        dgvUpcoming.AllowUserToAddRows = false;
        dgvUpcoming.AllowUserToDeleteRows = false;
        dgvUpcoming.AutoGenerateColumns = false;
        dgvUpcoming.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUpcoming.BackgroundColor = Theme.CardBackground;
        dgvUpcoming.BorderStyle = BorderStyle.None;
        dgvUpcoming.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvUpcoming.Columns.AddRange(new DataGridViewColumn[] { colUpcomingPet, colUpcomingService, colUpcomingWhen, colUpcomingStatus });
        dgvUpcoming.Dock = DockStyle.Fill;
        dgvUpcoming.Location = new Point(0, 0);
        dgvUpcoming.Margin = new Padding(0);
        dgvUpcoming.MultiSelect = false;
        dgvUpcoming.Name = "dgvUpcoming";
        dgvUpcoming.ReadOnly = true;
        dgvUpcoming.RowHeadersVisible = false;
        dgvUpcoming.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvUpcoming.Size = new Size(607, 366);
        dgvUpcoming.TabIndex = 0;
        // 
        // colUpcomingPet
        // 
        colUpcomingPet.DataPropertyName = "Pet";
        colUpcomingPet.FillWeight = 30F;
        colUpcomingPet.HeaderText = "Pet";
        colUpcomingPet.Name = "Pet";
        colUpcomingPet.ReadOnly = true;
        colUpcomingPet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colUpcomingService
        // 
        colUpcomingService.DataPropertyName = "Service";
        colUpcomingService.FillWeight = 38F;
        colUpcomingService.HeaderText = "Service";
        colUpcomingService.Name = "Service";
        colUpcomingService.ReadOnly = true;
        colUpcomingService.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colUpcomingWhen
        // 
        colUpcomingWhen.DataPropertyName = "When";
        colUpcomingWhen.FillWeight = 36F;
        colUpcomingWhen.HeaderText = "When";
        colUpcomingWhen.Name = "When";
        colUpcomingWhen.ReadOnly = true;
        colUpcomingWhen.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colUpcomingStatus
        // 
        colUpcomingStatus.DataPropertyName = "Status";
        colUpcomingStatus.FillWeight = 22F;
        colUpcomingStatus.HeaderText = "Status";
        colUpcomingStatus.Name = "Status";
        colUpcomingStatus.ReadOnly = true;
        colUpcomingStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblUpcomingEmpty
        // 
        lblUpcomingEmpty.Dock = DockStyle.Fill;
        lblUpcomingEmpty.Font = new Font("Segoe UI", 10F);
        lblUpcomingEmpty.ForeColor = Theme.MutedText;
        lblUpcomingEmpty.Location = new Point(0, 0);
        lblUpcomingEmpty.Name = "lblUpcomingEmpty";
        lblUpcomingEmpty.Size = new Size(607, 366);
        lblUpcomingEmpty.TabIndex = 1;
        lblUpcomingEmpty.Text = "No upcoming appointments. Book one from the sidebar.";
        lblUpcomingEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblUpcomingEmpty.UseMnemonic = false;
        lblUpcomingEmpty.Visible = false;
        // 
        // rightColumn
        // 
        rightColumn.ColumnCount = 1;
        rightColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightColumn.Controls.Add(cardPets, 0, 0);
        rightColumn.Controls.Add(cardRequests, 0, 1);
        rightColumn.Dock = DockStyle.Fill;
        rightColumn.Location = new Point(651, 0);
        rightColumn.Margin = new Padding(0);
        rightColumn.Name = "rightColumn";
        rightColumn.RowCount = 2;
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        rightColumn.Size = new Size(399, 438);
        rightColumn.TabIndex = 1;
        // 
        // cardPets
        // 
        cardPets.BackColor = Theme.CardBackground;
        cardPets.BorderColor = Theme.Border;
        cardPets.BorderWidth = 1;
        cardPets.Controls.Add(petsLayout);
        cardPets.CornerRadius = 12;
        cardPets.Dock = DockStyle.Fill;
        cardPets.Location = new Point(0, 0);
        cardPets.Margin = new Padding(0, 0, 0, 12);
        cardPets.Name = "cardPets";
        cardPets.Padding = new Padding(16);
        cardPets.Size = new Size(399, 213);
        cardPets.TabIndex = 0;
        // 
        // petsLayout
        // 
        petsLayout.BackColor = Theme.CardBackground;
        petsLayout.ColumnCount = 1;
        petsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        petsLayout.Controls.Add(lblPetsTitle, 0, 0);
        petsLayout.Controls.Add(pnlPetsHost, 0, 1);
        petsLayout.Dock = DockStyle.Fill;
        petsLayout.Location = new Point(16, 16);
        petsLayout.Margin = new Padding(0);
        petsLayout.Name = "petsLayout";
        petsLayout.RowCount = 2;
        petsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        petsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        petsLayout.Size = new Size(367, 181);
        petsLayout.TabIndex = 0;
        // 
        // lblPetsTitle
        // 
        lblPetsTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblPetsTitle.AutoSize = true;
        lblPetsTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblPetsTitle.ForeColor = Theme.Text;
        lblPetsTitle.Location = new Point(0, 0);
        lblPetsTitle.Margin = new Padding(0, 0, 0, 10);
        lblPetsTitle.Name = "lblPetsTitle";
        lblPetsTitle.Size = new Size(367, 30);
        lblPetsTitle.TabIndex = 0;
        lblPetsTitle.Text = "My pets";
        lblPetsTitle.UseMnemonic = false;
        // 
        // pnlPetsHost
        // 
        pnlPetsHost.BackColor = Theme.CardBackground;
        pnlPetsHost.Controls.Add(dgvPets);
        pnlPetsHost.Controls.Add(lblPetsEmpty);
        pnlPetsHost.Dock = DockStyle.Fill;
        pnlPetsHost.Location = new Point(0, 40);
        pnlPetsHost.Margin = new Padding(0);
        pnlPetsHost.Name = "pnlPetsHost";
        pnlPetsHost.Size = new Size(367, 141);
        pnlPetsHost.TabIndex = 1;
        // 
        // dgvPets
        // 
        dgvPets.AllowUserToAddRows = false;
        dgvPets.AllowUserToDeleteRows = false;
        dgvPets.AutoGenerateColumns = false;
        dgvPets.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvPets.BackgroundColor = Theme.CardBackground;
        dgvPets.BorderStyle = BorderStyle.None;
        dgvPets.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvPets.Columns.AddRange(new DataGridViewColumn[] { colPetName, colPetSpecies, colPetBreed });
        dgvPets.Dock = DockStyle.Fill;
        dgvPets.Location = new Point(0, 0);
        dgvPets.Margin = new Padding(0);
        dgvPets.MultiSelect = false;
        dgvPets.Name = "dgvPets";
        dgvPets.ReadOnly = true;
        dgvPets.RowHeadersVisible = false;
        dgvPets.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvPets.Size = new Size(367, 141);
        dgvPets.TabIndex = 0;
        // 
        // colPetName
        // 
        colPetName.DataPropertyName = "Name";
        colPetName.FillWeight = 34F;
        colPetName.HeaderText = "Name";
        colPetName.Name = "Name";
        colPetName.ReadOnly = true;
        colPetName.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPetSpecies
        // 
        colPetSpecies.DataPropertyName = "Species";
        colPetSpecies.FillWeight = 33F;
        colPetSpecies.HeaderText = "Species";
        colPetSpecies.Name = "Species";
        colPetSpecies.ReadOnly = true;
        colPetSpecies.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPetBreed
        // 
        colPetBreed.DataPropertyName = "Breed";
        colPetBreed.FillWeight = 33F;
        colPetBreed.HeaderText = "Breed";
        colPetBreed.Name = "Breed";
        colPetBreed.ReadOnly = true;
        colPetBreed.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblPetsEmpty
        // 
        lblPetsEmpty.Dock = DockStyle.Fill;
        lblPetsEmpty.Font = new Font("Segoe UI", 10F);
        lblPetsEmpty.ForeColor = Theme.MutedText;
        lblPetsEmpty.Location = new Point(0, 0);
        lblPetsEmpty.Name = "lblPetsEmpty";
        lblPetsEmpty.Size = new Size(367, 141);
        lblPetsEmpty.TabIndex = 1;
        lblPetsEmpty.Text = "No pets added yet.";
        lblPetsEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblPetsEmpty.UseMnemonic = false;
        lblPetsEmpty.Visible = false;
        // 
        // cardRequests
        // 
        cardRequests.BackColor = Theme.CardBackground;
        cardRequests.BorderColor = Theme.Border;
        cardRequests.BorderWidth = 1;
        cardRequests.Controls.Add(requestsLayout);
        cardRequests.CornerRadius = 12;
        cardRequests.Dock = DockStyle.Fill;
        cardRequests.Location = new Point(0, 225);
        cardRequests.Margin = new Padding(0);
        cardRequests.Name = "cardRequests";
        cardRequests.Padding = new Padding(16);
        cardRequests.Size = new Size(399, 213);
        cardRequests.TabIndex = 1;
        // 
        // requestsLayout
        // 
        requestsLayout.BackColor = Theme.CardBackground;
        requestsLayout.ColumnCount = 1;
        requestsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        requestsLayout.Controls.Add(lblRequestsTitle, 0, 0);
        requestsLayout.Controls.Add(pnlRequestsHost, 0, 1);
        requestsLayout.Dock = DockStyle.Fill;
        requestsLayout.Location = new Point(16, 16);
        requestsLayout.Margin = new Padding(0);
        requestsLayout.Name = "requestsLayout";
        requestsLayout.RowCount = 2;
        requestsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        requestsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        requestsLayout.Size = new Size(367, 181);
        requestsLayout.TabIndex = 0;
        // 
        // lblRequestsTitle
        // 
        lblRequestsTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblRequestsTitle.AutoSize = true;
        lblRequestsTitle.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblRequestsTitle.ForeColor = Theme.Text;
        lblRequestsTitle.Location = new Point(0, 0);
        lblRequestsTitle.Margin = new Padding(0, 0, 0, 10);
        lblRequestsTitle.Name = "lblRequestsTitle";
        lblRequestsTitle.Size = new Size(367, 30);
        lblRequestsTitle.TabIndex = 0;
        lblRequestsTitle.Text = "Recent requests";
        lblRequestsTitle.UseMnemonic = false;
        // 
        // pnlRequestsHost
        // 
        pnlRequestsHost.BackColor = Theme.CardBackground;
        pnlRequestsHost.Controls.Add(dgvRequests);
        pnlRequestsHost.Controls.Add(lblRequestsEmpty);
        pnlRequestsHost.Dock = DockStyle.Fill;
        pnlRequestsHost.Location = new Point(0, 40);
        pnlRequestsHost.Margin = new Padding(0);
        pnlRequestsHost.Name = "pnlRequestsHost";
        pnlRequestsHost.Size = new Size(367, 141);
        pnlRequestsHost.TabIndex = 1;
        // 
        // dgvRequests
        // 
        dgvRequests.AllowUserToAddRows = false;
        dgvRequests.AllowUserToDeleteRows = false;
        dgvRequests.AutoGenerateColumns = false;
        dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRequests.BackgroundColor = Theme.CardBackground;
        dgvRequests.BorderStyle = BorderStyle.None;
        dgvRequests.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
        dgvRequests.Columns.AddRange(new DataGridViewColumn[] { colRequestType, colRequestStatus });
        dgvRequests.Dock = DockStyle.Fill;
        dgvRequests.Location = new Point(0, 0);
        dgvRequests.Margin = new Padding(0);
        dgvRequests.MultiSelect = false;
        dgvRequests.Name = "dgvRequests";
        dgvRequests.ReadOnly = true;
        dgvRequests.RowHeadersVisible = false;
        dgvRequests.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgvRequests.Size = new Size(367, 141);
        dgvRequests.TabIndex = 0;
        // 
        // colRequestType
        // 
        colRequestType.DataPropertyName = "Type";
        colRequestType.FillWeight = 62F;
        colRequestType.HeaderText = "Type";
        colRequestType.Name = "Type";
        colRequestType.ReadOnly = true;
        colRequestType.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colRequestStatus
        // 
        colRequestStatus.DataPropertyName = "Status";
        colRequestStatus.FillWeight = 38F;
        colRequestStatus.HeaderText = "Status";
        colRequestStatus.Name = "Status";
        colRequestStatus.ReadOnly = true;
        colRequestStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblRequestsEmpty
        // 
        lblRequestsEmpty.Dock = DockStyle.Fill;
        lblRequestsEmpty.Font = new Font("Segoe UI", 10F);
        lblRequestsEmpty.ForeColor = Theme.MutedText;
        lblRequestsEmpty.Location = new Point(0, 0);
        lblRequestsEmpty.Name = "lblRequestsEmpty";
        lblRequestsEmpty.Size = new Size(367, 141);
        lblRequestsEmpty.TabIndex = 1;
        lblRequestsEmpty.Text = "No requests sent yet.";
        lblRequestsEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblRequestsEmpty.UseMnemonic = false;
        lblRequestsEmpty.Visible = false;
        // 
        // ClientDashboardControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F);
        Name = "ClientDashboardControl";
        Size = new Size(1050, 620);
        Load += ClientDashboardControl_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerTitle.ResumeLayout(false);
        headerTitle.PerformLayout();
        statsLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        cardUpcoming.ResumeLayout(false);
        upcomingLayout.ResumeLayout(false);
        upcomingLayout.PerformLayout();
        pnlUpcomingHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUpcoming).EndInit();
        rightColumn.ResumeLayout(false);
        cardPets.ResumeLayout(false);
        petsLayout.ResumeLayout(false);
        petsLayout.PerformLayout();
        pnlPetsHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvPets).EndInit();
        cardRequests.ResumeLayout(false);
        requestsLayout.ResumeLayout(false);
        requestsLayout.PerformLayout();
        pnlRequestsHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
        ResumeLayout(false);
    }
}
