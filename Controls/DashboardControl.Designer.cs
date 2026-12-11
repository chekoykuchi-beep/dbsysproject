namespace PawsAndPulseMedicalCare.Controls;

partial class DashboardControl
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private TableLayoutPanel headerLayout;
    private TableLayoutPanel headerTitle;
    private Label lblTitle;
    private Label lblSubtitle;
    private SecondaryButton btnRefresh;
    private TableLayoutPanel statsLayout;
    private StatCard statOwners;
    private StatCard statPets;
    private StatCard statToday;
    private StatCard statUnpaid;
    private TableLayoutPanel mainLayout;
    private RoundedPanel cardToday;
    private TableLayoutPanel todayLayout;
    private Label lblTodayTitle;
    private Panel pnlTodayHost;
    private StyledDataGridView dgvToday;
    private DataGridViewTextBoxColumn colTodayPet;
    private DataGridViewTextBoxColumn colTodayTime;
    private DataGridViewTextBoxColumn colTodayStatus;
    private Label lblTodayEmpty;
    private TableLayoutPanel rightColumn;
    private RoundedPanel cardUnpaid;
    private TableLayoutPanel unpaidLayout;
    private Label lblUnpaidTitle;
    private Panel pnlUnpaidHost;
    private StyledDataGridView dgvUnpaid;
    private DataGridViewTextBoxColumn colUnpaidPet;
    private DataGridViewTextBoxColumn colUnpaidAmount;
    private DataGridViewTextBoxColumn colUnpaidStatus;
    private Label lblUnpaidEmpty;
    private RoundedPanel cardOwners;
    private TableLayoutPanel ownersLayout;
    private Label lblOwnersTitle;
    private Panel pnlOwnersHost;
    private StyledDataGridView dgvOwners;
    private DataGridViewTextBoxColumn colOwnerName;
    private DataGridViewTextBoxColumn colOwnerPhone;
    private Label lblOwnersEmpty;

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
        statOwners = new StatCard();
        statPets = new StatCard();
        statToday = new StatCard();
        statUnpaid = new StatCard();
        mainLayout = new TableLayoutPanel();
        cardToday = new RoundedPanel();
        todayLayout = new TableLayoutPanel();
        lblTodayTitle = new Label();
        pnlTodayHost = new Panel();
        dgvToday = new StyledDataGridView();
        colTodayPet = new DataGridViewTextBoxColumn();
        colTodayTime = new DataGridViewTextBoxColumn();
        colTodayStatus = new DataGridViewTextBoxColumn();
        lblTodayEmpty = new Label();
        rightColumn = new TableLayoutPanel();
        cardUnpaid = new RoundedPanel();
        unpaidLayout = new TableLayoutPanel();
        lblUnpaidTitle = new Label();
        pnlUnpaidHost = new Panel();
        dgvUnpaid = new StyledDataGridView();
        colUnpaidPet = new DataGridViewTextBoxColumn();
        colUnpaidAmount = new DataGridViewTextBoxColumn();
        colUnpaidStatus = new DataGridViewTextBoxColumn();
        lblUnpaidEmpty = new Label();
        cardOwners = new RoundedPanel();
        ownersLayout = new TableLayoutPanel();
        lblOwnersTitle = new Label();
        pnlOwnersHost = new Panel();
        dgvOwners = new StyledDataGridView();
        colOwnerName = new DataGridViewTextBoxColumn();
        colOwnerPhone = new DataGridViewTextBoxColumn();
        lblOwnersEmpty = new Label();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitle.SuspendLayout();
        statsLayout.SuspendLayout();
        mainLayout.SuspendLayout();
        cardToday.SuspendLayout();
        todayLayout.SuspendLayout();
        pnlTodayHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvToday).BeginInit();
        rightColumn.SuspendLayout();
        cardUnpaid.SuspendLayout();
        unpaidLayout.SuspendLayout();
        pnlUnpaidHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvUnpaid).BeginInit();
        cardOwners.SuspendLayout();
        ownersLayout.SuspendLayout();
        pnlOwnersHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvOwners).BeginInit();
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
        lblTitle.Font = Theme.PageTitleFont;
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
        lblSubtitle.Font = Theme.BodyFont;
        lblSubtitle.ForeColor = Theme.MutedText;
        lblSubtitle.Location = new Point(0, 43);
        lblSubtitle.Margin = new Padding(0, 2, 0, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(930, 19);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Overview of clinic activity and key totals.";
        lblSubtitle.UseMnemonic = false;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Right;
        btnRefresh.Location = new Point(930, 12);
        btnRefresh.Margin = new Padding(0);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(120, 38);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Refresh";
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
        statsLayout.Controls.Add(statOwners, 0, 0);
        statsLayout.Controls.Add(statPets, 1, 0);
        statsLayout.Controls.Add(statToday, 2, 0);
        statsLayout.Controls.Add(statUnpaid, 3, 0);
        statsLayout.Dock = DockStyle.Fill;
        statsLayout.Location = new Point(0, 74);
        statsLayout.Margin = new Padding(0, 0, 0, 12);
        statsLayout.Name = "statsLayout";
        statsLayout.RowCount = 1;
        statsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statsLayout.Size = new Size(1050, 96);
        statsLayout.TabIndex = 1;
        // 
        // statOwners
        // 
        statOwners.AccentColor = Theme.Primary;
        statOwners.Dock = DockStyle.Fill;
        statOwners.IconGlyph = "\uE716";
        statOwners.Location = new Point(0, 0);
        statOwners.Margin = new Padding(0, 0, 8, 0);
        statOwners.Name = "statOwners";
        statOwners.Size = new Size(254, 96);
        statOwners.TabIndex = 0;
        statOwners.Title = "Total owners";
        statOwners.Value = "—";
        // 
        // statPets
        // 
        statPets.AccentColor = Theme.Info;
        statPets.Dock = DockStyle.Fill;
        statPets.IconGlyph = "\uE8FD";
        statPets.Location = new Point(262, 0);
        statPets.Margin = new Padding(0, 0, 8, 0);
        statPets.Name = "statPets";
        statPets.Size = new Size(254, 96);
        statPets.TabIndex = 1;
        statPets.Title = "Registered pets";
        statPets.Value = "—";
        // 
        // statToday
        // 
        statToday.AccentColor = Theme.Pending;
        statToday.Dock = DockStyle.Fill;
        statToday.IconGlyph = "\uE8A5";
        statToday.Location = new Point(524, 0);
        statToday.Margin = new Padding(0, 0, 8, 0);
        statToday.Name = "statToday";
        statToday.Size = new Size(254, 96);
        statToday.TabIndex = 2;
        statToday.Title = "Today's appointments";
        statToday.Value = "—";
        // 
        // statUnpaid
        // 
        statUnpaid.AccentColor = Theme.Danger;
        statUnpaid.Dock = DockStyle.Fill;
        statUnpaid.IconGlyph = "\uE719";
        statUnpaid.Location = new Point(786, 0);
        statUnpaid.Margin = new Padding(0);
        statUnpaid.Name = "statUnpaid";
        statUnpaid.Size = new Size(264, 96);
        statUnpaid.TabIndex = 3;
        statUnpaid.Title = "Unpaid payments";
        statUnpaid.Value = "—";
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        mainLayout.Controls.Add(cardToday, 0, 0);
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
        // cardToday
        // 
        cardToday.BackColor = Theme.CardBackground;
        cardToday.BorderColor = Theme.Border;
        cardToday.BorderWidth = 1;
        cardToday.Controls.Add(todayLayout);
        cardToday.CornerRadius = 12;
        cardToday.Dock = DockStyle.Fill;
        cardToday.Location = new Point(0, 0);
        cardToday.Margin = new Padding(0, 0, 12, 0);
        cardToday.Name = "cardToday";
        cardToday.Padding = new Padding(16);
        cardToday.Size = new Size(639, 438);
        cardToday.TabIndex = 0;
        // 
        // todayLayout
        // 
        todayLayout.BackColor = Theme.CardBackground;
        todayLayout.ColumnCount = 1;
        todayLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        todayLayout.Controls.Add(lblTodayTitle, 0, 0);
        todayLayout.Controls.Add(pnlTodayHost, 0, 1);
        todayLayout.Dock = DockStyle.Fill;
        todayLayout.Location = new Point(16, 16);
        todayLayout.Margin = new Padding(0);
        todayLayout.Name = "todayLayout";
        todayLayout.RowCount = 2;
        todayLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        todayLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        todayLayout.Size = new Size(607, 406);
        todayLayout.TabIndex = 0;
        // 
        // lblTodayTitle
        // 
        lblTodayTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblTodayTitle.AutoSize = true;
        lblTodayTitle.Font = Theme.SectionTitleFont;
        lblTodayTitle.ForeColor = Theme.Text;
        lblTodayTitle.Location = new Point(0, 0);
        lblTodayTitle.Margin = new Padding(0, 0, 0, 10);
        lblTodayTitle.Name = "lblTodayTitle";
        lblTodayTitle.Size = new Size(607, 30);
        lblTodayTitle.TabIndex = 0;
        lblTodayTitle.Text = "Today's appointments";
        lblTodayTitle.UseMnemonic = false;
        // 
        // pnlTodayHost
        // 
        pnlTodayHost.BackColor = Theme.CardBackground;
        pnlTodayHost.Controls.Add(dgvToday);
        pnlTodayHost.Controls.Add(lblTodayEmpty);
        pnlTodayHost.Dock = DockStyle.Fill;
        pnlTodayHost.Location = new Point(0, 40);
        pnlTodayHost.Margin = new Padding(0);
        pnlTodayHost.Name = "pnlTodayHost";
        pnlTodayHost.Size = new Size(607, 366);
        pnlTodayHost.TabIndex = 1;
        // 
        // dgvToday
        // 
        dgvToday.AllowUserToAddRows = false;
        dgvToday.AllowUserToDeleteRows = false;
        dgvToday.AutoGenerateColumns = false;
        dgvToday.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvToday.Columns.AddRange(new DataGridViewColumn[] { colTodayPet, colTodayTime, colTodayStatus });
        dgvToday.Dock = DockStyle.Fill;
        dgvToday.Location = new Point(0, 0);
        dgvToday.Margin = new Padding(0);
        dgvToday.Name = "dgvToday";
        dgvToday.ReadOnly = true;
        dgvToday.Size = new Size(607, 366);
        dgvToday.TabIndex = 0;
        // 
        // colTodayPet
        // 
        colTodayPet.DataPropertyName = "Pet";
        colTodayPet.FillWeight = 42F;
        colTodayPet.HeaderText = "Pet";
        colTodayPet.Name = "Pet";
        colTodayPet.ReadOnly = true;
        colTodayPet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTodayTime
        // 
        colTodayTime.DataPropertyName = "Time";
        colTodayTime.FillWeight = 30F;
        colTodayTime.HeaderText = "Time";
        colTodayTime.Name = "Time";
        colTodayTime.ReadOnly = true;
        colTodayTime.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colTodayStatus
        // 
        colTodayStatus.DataPropertyName = "Status";
        colTodayStatus.FillWeight = 28F;
        colTodayStatus.HeaderText = "Status";
        colTodayStatus.Name = "Status";
        colTodayStatus.ReadOnly = true;
        colTodayStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblTodayEmpty
        // 
        lblTodayEmpty.Dock = DockStyle.Fill;
        lblTodayEmpty.Font = Theme.BodyFont;
        lblTodayEmpty.ForeColor = Theme.MutedText;
        lblTodayEmpty.Location = new Point(0, 0);
        lblTodayEmpty.Name = "lblTodayEmpty";
        lblTodayEmpty.Size = new Size(607, 366);
        lblTodayEmpty.TabIndex = 1;
        lblTodayEmpty.Text = "No appointments are scheduled for today.";
        lblTodayEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblTodayEmpty.UseMnemonic = false;
        lblTodayEmpty.Visible = false;
        // 
        // rightColumn
        // 
        rightColumn.ColumnCount = 1;
        rightColumn.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rightColumn.Controls.Add(cardUnpaid, 0, 0);
        rightColumn.Controls.Add(cardOwners, 0, 1);
        rightColumn.Dock = DockStyle.Fill;
        rightColumn.Location = new Point(651, 0);
        rightColumn.Margin = new Padding(0);
        rightColumn.Name = "rightColumn";
        rightColumn.RowCount = 2;
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 52F));
        rightColumn.RowStyles.Add(new RowStyle(SizeType.Percent, 48F));
        rightColumn.Size = new Size(399, 438);
        rightColumn.TabIndex = 1;
        // 
        // cardUnpaid
        // 
        cardUnpaid.BackColor = Theme.CardBackground;
        cardUnpaid.BorderColor = Theme.Border;
        cardUnpaid.BorderWidth = 1;
        cardUnpaid.Controls.Add(unpaidLayout);
        cardUnpaid.CornerRadius = 12;
        cardUnpaid.Dock = DockStyle.Fill;
        cardUnpaid.Location = new Point(0, 0);
        cardUnpaid.Margin = new Padding(0, 0, 0, 12);
        cardUnpaid.Name = "cardUnpaid";
        cardUnpaid.Padding = new Padding(16);
        cardUnpaid.Size = new Size(399, 213);
        cardUnpaid.TabIndex = 0;
        // 
        // unpaidLayout
        // 
        unpaidLayout.BackColor = Theme.CardBackground;
        unpaidLayout.ColumnCount = 1;
        unpaidLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        unpaidLayout.Controls.Add(lblUnpaidTitle, 0, 0);
        unpaidLayout.Controls.Add(pnlUnpaidHost, 0, 1);
        unpaidLayout.Dock = DockStyle.Fill;
        unpaidLayout.Location = new Point(16, 16);
        unpaidLayout.Margin = new Padding(0);
        unpaidLayout.Name = "unpaidLayout";
        unpaidLayout.RowCount = 2;
        unpaidLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        unpaidLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        unpaidLayout.Size = new Size(367, 181);
        unpaidLayout.TabIndex = 0;
        // 
        // lblUnpaidTitle
        // 
        lblUnpaidTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblUnpaidTitle.AutoSize = true;
        lblUnpaidTitle.Font = Theme.SectionTitleFont;
        lblUnpaidTitle.ForeColor = Theme.Text;
        lblUnpaidTitle.Location = new Point(0, 0);
        lblUnpaidTitle.Margin = new Padding(0, 0, 0, 10);
        lblUnpaidTitle.Name = "lblUnpaidTitle";
        lblUnpaidTitle.Size = new Size(367, 30);
        lblUnpaidTitle.TabIndex = 0;
        lblUnpaidTitle.Text = "Unpaid payments";
        lblUnpaidTitle.UseMnemonic = false;
        // 
        // pnlUnpaidHost
        // 
        pnlUnpaidHost.BackColor = Theme.CardBackground;
        pnlUnpaidHost.Controls.Add(dgvUnpaid);
        pnlUnpaidHost.Controls.Add(lblUnpaidEmpty);
        pnlUnpaidHost.Dock = DockStyle.Fill;
        pnlUnpaidHost.Location = new Point(0, 40);
        pnlUnpaidHost.Margin = new Padding(0);
        pnlUnpaidHost.Name = "pnlUnpaidHost";
        pnlUnpaidHost.Size = new Size(367, 141);
        pnlUnpaidHost.TabIndex = 1;
        // 
        // dgvUnpaid
        // 
        dgvUnpaid.AllowUserToAddRows = false;
        dgvUnpaid.AllowUserToDeleteRows = false;
        dgvUnpaid.AutoGenerateColumns = false;
        dgvUnpaid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvUnpaid.Columns.AddRange(new DataGridViewColumn[] { colUnpaidPet, colUnpaidAmount, colUnpaidStatus });
        dgvUnpaid.Dock = DockStyle.Fill;
        dgvUnpaid.Location = new Point(0, 0);
        dgvUnpaid.Margin = new Padding(0);
        dgvUnpaid.Name = "dgvUnpaid";
        dgvUnpaid.ReadOnly = true;
        dgvUnpaid.Size = new Size(367, 141);
        dgvUnpaid.TabIndex = 0;
        // 
        // colUnpaidPet
        // 
        colUnpaidPet.DataPropertyName = "Pet";
        colUnpaidPet.FillWeight = 42F;
        colUnpaidPet.HeaderText = "Pet";
        colUnpaidPet.Name = "Pet";
        colUnpaidPet.ReadOnly = true;
        colUnpaidPet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colUnpaidAmount
        // 
        colUnpaidAmount.DataPropertyName = "Amount";
        colUnpaidAmount.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
        colUnpaidAmount.FillWeight = 30F;
        colUnpaidAmount.HeaderText = "Amount";
        colUnpaidAmount.Name = "Amount";
        colUnpaidAmount.ReadOnly = true;
        colUnpaidAmount.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colUnpaidStatus
        // 
        colUnpaidStatus.DataPropertyName = "Status";
        colUnpaidStatus.FillWeight = 28F;
        colUnpaidStatus.HeaderText = "Status";
        colUnpaidStatus.Name = "Status";
        colUnpaidStatus.ReadOnly = true;
        colUnpaidStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblUnpaidEmpty
        // 
        lblUnpaidEmpty.Dock = DockStyle.Fill;
        lblUnpaidEmpty.Font = Theme.BodyFont;
        lblUnpaidEmpty.ForeColor = Theme.MutedText;
        lblUnpaidEmpty.Location = new Point(0, 0);
        lblUnpaidEmpty.Name = "lblUnpaidEmpty";
        lblUnpaidEmpty.Size = new Size(367, 141);
        lblUnpaidEmpty.TabIndex = 1;
        lblUnpaidEmpty.Text = "No unpaid payments.";
        lblUnpaidEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblUnpaidEmpty.UseMnemonic = false;
        lblUnpaidEmpty.Visible = false;
        // 
        // cardOwners
        // 
        cardOwners.BackColor = Theme.CardBackground;
        cardOwners.BorderColor = Theme.Border;
        cardOwners.BorderWidth = 1;
        cardOwners.Controls.Add(ownersLayout);
        cardOwners.CornerRadius = 12;
        cardOwners.Dock = DockStyle.Fill;
        cardOwners.Location = new Point(0, 225);
        cardOwners.Margin = new Padding(0);
        cardOwners.Name = "cardOwners";
        cardOwners.Padding = new Padding(16);
        cardOwners.Size = new Size(399, 213);
        cardOwners.TabIndex = 1;
        // 
        // ownersLayout
        // 
        ownersLayout.BackColor = Theme.CardBackground;
        ownersLayout.ColumnCount = 1;
        ownersLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        ownersLayout.Controls.Add(lblOwnersTitle, 0, 0);
        ownersLayout.Controls.Add(pnlOwnersHost, 0, 1);
        ownersLayout.Dock = DockStyle.Fill;
        ownersLayout.Location = new Point(16, 16);
        ownersLayout.Margin = new Padding(0);
        ownersLayout.Name = "ownersLayout";
        ownersLayout.RowCount = 2;
        ownersLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        ownersLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        ownersLayout.Size = new Size(367, 181);
        ownersLayout.TabIndex = 0;
        // 
        // lblOwnersTitle
        // 
        lblOwnersTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblOwnersTitle.AutoSize = true;
        lblOwnersTitle.Font = Theme.SectionTitleFont;
        lblOwnersTitle.ForeColor = Theme.Text;
        lblOwnersTitle.Location = new Point(0, 0);
        lblOwnersTitle.Margin = new Padding(0, 0, 0, 10);
        lblOwnersTitle.Name = "lblOwnersTitle";
        lblOwnersTitle.Size = new Size(367, 30);
        lblOwnersTitle.TabIndex = 0;
        lblOwnersTitle.Text = "Recent owners";
        lblOwnersTitle.UseMnemonic = false;
        // 
        // pnlOwnersHost
        // 
        pnlOwnersHost.BackColor = Theme.CardBackground;
        pnlOwnersHost.Controls.Add(dgvOwners);
        pnlOwnersHost.Controls.Add(lblOwnersEmpty);
        pnlOwnersHost.Dock = DockStyle.Fill;
        pnlOwnersHost.Location = new Point(0, 40);
        pnlOwnersHost.Margin = new Padding(0);
        pnlOwnersHost.Name = "pnlOwnersHost";
        pnlOwnersHost.Size = new Size(367, 141);
        pnlOwnersHost.TabIndex = 1;
        // 
        // dgvOwners
        // 
        dgvOwners.AllowUserToAddRows = false;
        dgvOwners.AllowUserToDeleteRows = false;
        dgvOwners.AutoGenerateColumns = false;
        dgvOwners.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvOwners.Columns.AddRange(new DataGridViewColumn[] { colOwnerName, colOwnerPhone });
        dgvOwners.Dock = DockStyle.Fill;
        dgvOwners.Location = new Point(0, 0);
        dgvOwners.Margin = new Padding(0);
        dgvOwners.Name = "dgvOwners";
        dgvOwners.ReadOnly = true;
        dgvOwners.Size = new Size(367, 141);
        dgvOwners.TabIndex = 0;
        // 
        // colOwnerName
        // 
        colOwnerName.DataPropertyName = "Name";
        colOwnerName.FillWeight = 60F;
        colOwnerName.HeaderText = "Name";
        colOwnerName.Name = "Name";
        colOwnerName.ReadOnly = true;
        colOwnerName.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colOwnerPhone
        // 
        colOwnerPhone.DataPropertyName = "Phone";
        colOwnerPhone.FillWeight = 40F;
        colOwnerPhone.HeaderText = "Phone";
        colOwnerPhone.Name = "Phone";
        colOwnerPhone.ReadOnly = true;
        colOwnerPhone.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // lblOwnersEmpty
        // 
        lblOwnersEmpty.Dock = DockStyle.Fill;
        lblOwnersEmpty.Font = Theme.BodyFont;
        lblOwnersEmpty.ForeColor = Theme.MutedText;
        lblOwnersEmpty.Location = new Point(0, 0);
        lblOwnersEmpty.Name = "lblOwnersEmpty";
        lblOwnersEmpty.Size = new Size(367, 141);
        lblOwnersEmpty.TabIndex = 1;
        lblOwnersEmpty.Text = "No owners registered yet.";
        lblOwnersEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblOwnersEmpty.UseMnemonic = false;
        lblOwnersEmpty.Visible = false;
        // 
        // DashboardControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = Theme.BodyFont;
        Name = "DashboardControl";
        Size = new Size(1050, 620);
        Load += DashboardControl_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerTitle.ResumeLayout(false);
        headerTitle.PerformLayout();
        statsLayout.ResumeLayout(false);
        mainLayout.ResumeLayout(false);
        cardToday.ResumeLayout(false);
        todayLayout.ResumeLayout(false);
        todayLayout.PerformLayout();
        pnlTodayHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvToday).EndInit();
        rightColumn.ResumeLayout(false);
        cardUnpaid.ResumeLayout(false);
        unpaidLayout.ResumeLayout(false);
        unpaidLayout.PerformLayout();
        pnlUnpaidHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvUnpaid).EndInit();
        cardOwners.ResumeLayout(false);
        ownersLayout.ResumeLayout(false);
        ownersLayout.PerformLayout();
        pnlOwnersHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvOwners).EndInit();
        ResumeLayout(false);
    }
}
