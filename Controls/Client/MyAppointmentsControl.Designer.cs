namespace PawsAndPulseMedicalCare.Controls.Client;

partial class MyAppointmentsControl
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private TableLayoutPanel headerLayout;
    private TableLayoutPanel headerTitle;
    private Label lblTitle;
    private Label lblInfo;
    private SecondaryButton btnRefresh;
    private TableLayoutPanel contentLayout;
    private RoundedPanel cardGrid;
    private TableLayoutPanel gridLayout;
    private Label lblGridTitle;
    private StyledDataGridView dgv;
    private RoundedPanel cardDetails;
    private TableLayoutPanel detailsLayout;
    private Label lblDetailsTitle;
    private TableLayoutPanel statusRow;
    private Label lblStatusCaption;
    private Label lblStatusValue;
    private Label lblNotesCaption;
    private TextBox txtAdminNotes;
    private DangerButton btnCancel;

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
        lblInfo = new Label();
        btnRefresh = new SecondaryButton();
        contentLayout = new TableLayoutPanel();
        cardGrid = new RoundedPanel();
        gridLayout = new TableLayoutPanel();
        lblGridTitle = new Label();
        dgv = new StyledDataGridView();
        cardDetails = new RoundedPanel();
        detailsLayout = new TableLayoutPanel();
        lblDetailsTitle = new Label();
        statusRow = new TableLayoutPanel();
        lblStatusCaption = new Label();
        lblStatusValue = new Label();
        lblNotesCaption = new Label();
        txtAdminNotes = new TextBox();
        btnCancel = new DangerButton();
        DataGridViewTextBoxColumn colId = new();
        DataGridViewTextBoxColumn colPet = new();
        DataGridViewTextBoxColumn colService = new();
        DataGridViewTextBoxColumn colVet = new();
        DataGridViewTextBoxColumn colDate = new();
        DataGridViewTextBoxColumn colStatus = new();
        DataGridViewTextBoxColumn colReason = new();
        DataGridViewTextBoxColumn colNotes = new();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitle.SuspendLayout();
        contentLayout.SuspendLayout();
        cardGrid.SuspendLayout();
        gridLayout.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        cardDetails.SuspendLayout();
        detailsLayout.SuspendLayout();
        statusRow.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Theme.PageBackground;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(contentLayout, 0, 1);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 2;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1050, 620);
        rootLayout.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        headerLayout.AutoSize = true;
        headerLayout.BackColor = Theme.PageBackground;
        headerLayout.ColumnCount = 2;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 130F));
        headerLayout.Controls.Add(headerTitle, 0, 0);
        headerLayout.Controls.Add(btnRefresh, 1, 0);
        headerLayout.Location = new Point(0, 0);
        headerLayout.Margin = new Padding(0, 0, 0, 12);
        headerLayout.Name = "headerLayout";
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 62F));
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
        headerTitle.Controls.Add(lblInfo, 0, 1);
        headerTitle.Location = new Point(0, 0);
        headerTitle.Margin = new Padding(0);
        headerTitle.Name = "headerTitle";
        headerTitle.RowCount = 2;
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.Size = new Size(920, 62);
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
        lblTitle.Size = new Size(920, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "My Appointments";
        lblTitle.UseMnemonic = false;
        // 
        // lblInfo
        // 
        lblInfo.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblInfo.AutoSize = true;
        lblInfo.Font = Theme.BodyFont;
        lblInfo.ForeColor = Theme.MutedText;
        lblInfo.Location = new Point(0, 43);
        lblInfo.Margin = new Padding(0, 2, 0, 0);
        lblInfo.Name = "lblInfo";
        lblInfo.Size = new Size(920, 19);
        lblInfo.TabIndex = 1;
        lblInfo.Text = "Track your visits and see admin updates. Only pending appointments can be cancelled.";
        lblInfo.UseMnemonic = false;
        // 
        // btnRefresh
        // 
        btnRefresh.Anchor = AnchorStyles.Right;
        btnRefresh.Location = new Point(930, 11);
        btnRefresh.Margin = new Padding(0);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(120, 40);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "Refresh";
        btnRefresh.Click += btnRefresh_Click;
        // 
        // contentLayout
        // 
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        contentLayout.Controls.Add(cardGrid, 0, 0);
        contentLayout.Controls.Add(cardDetails, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(0, 74);
        contentLayout.Margin = new Padding(0);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Size = new Size(1050, 546);
        contentLayout.TabIndex = 1;
        // 
        // cardGrid
        // 
        cardGrid.BackColor = Theme.CardBackground;
        cardGrid.BorderColor = Theme.Border;
        cardGrid.BorderWidth = 1;
        cardGrid.Controls.Add(gridLayout);
        cardGrid.CornerRadius = 12;
        cardGrid.Dock = DockStyle.Fill;
        cardGrid.Location = new Point(0, 0);
        cardGrid.Margin = new Padding(0, 0, 12, 0);
        cardGrid.Name = "cardGrid";
        cardGrid.Padding = new Padding(20);
        cardGrid.Size = new Size(681, 546);
        cardGrid.TabIndex = 0;
        // 
        // gridLayout
        // 
        gridLayout.BackColor = Theme.CardBackground;
        gridLayout.ColumnCount = 1;
        gridLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        gridLayout.Controls.Add(lblGridTitle, 0, 0);
        gridLayout.Controls.Add(dgv, 0, 1);
        gridLayout.Dock = DockStyle.Fill;
        gridLayout.Location = new Point(20, 20);
        gridLayout.Margin = new Padding(0);
        gridLayout.Name = "gridLayout";
        gridLayout.RowCount = 2;
        gridLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        gridLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        gridLayout.Size = new Size(641, 506);
        gridLayout.TabIndex = 0;
        // 
        // lblGridTitle
        // 
        lblGridTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblGridTitle.AutoSize = true;
        lblGridTitle.Font = Theme.BodyStrongFont;
        lblGridTitle.ForeColor = Theme.Text;
        lblGridTitle.Location = new Point(0, 0);
        lblGridTitle.Margin = new Padding(0, 0, 0, 10);
        lblGridTitle.Name = "lblGridTitle";
        lblGridTitle.Size = new Size(641, 19);
        lblGridTitle.TabIndex = 0;
        lblGridTitle.Text = "Appointment history";
        lblGridTitle.UseMnemonic = false;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.AllowUserToDeleteRows = false;
        dgv.AutoGenerateColumns = false;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.Columns.AddRange(new DataGridViewColumn[] { colId, colPet, colService, colVet, colDate, colStatus, colReason, colNotes });
        dgv.Dock = DockStyle.Fill;
        dgv.EnableStatusChips("Status");
        dgv.Location = new Point(0, 29);
        dgv.Margin = new Padding(0);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.SelectionChanged += dgv_SelectionChanged;
        dgv.Size = new Size(641, 477);
        dgv.TabIndex = 1;
        // 
        // colId
        // 
        colId.DataPropertyName = "AppointmentId";
        colId.HeaderText = "ID";
        colId.Name = "AppointmentId";
        colId.ReadOnly = true;
        colId.Visible = false;
        // 
        // colPet
        // 
        colPet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colPet.DataPropertyName = "Pet";
        colPet.FillWeight = 20F;
        colPet.HeaderText = "Pet";
        colPet.Name = "Pet";
        colPet.ReadOnly = true;
        // 
        // colService
        // 
        colService.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colService.DataPropertyName = "Service";
        colService.FillWeight = 26F;
        colService.HeaderText = "Service";
        colService.Name = "Service";
        colService.ReadOnly = true;
        // 
        // colVet
        // 
        colVet.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colVet.DataPropertyName = "Veterinarian";
        colVet.FillWeight = 22F;
        colVet.HeaderText = "Veterinarian";
        colVet.Name = "Veterinarian";
        colVet.ReadOnly = true;
        // 
        // colDate
        // 
        colDate.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colDate.DataPropertyName = "Date";
        colDate.FillWeight = 24F;
        colDate.HeaderText = "Date";
        colDate.Name = "Date";
        colDate.ReadOnly = true;
        // 
        // colStatus
        // 
        colStatus.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colStatus.DataPropertyName = "Status";
        colStatus.FillWeight = 18F;
        colStatus.HeaderText = "Status";
        colStatus.Name = "Status";
        colStatus.ReadOnly = true;
        // 
        // colReason
        // 
        colReason.AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
        colReason.DataPropertyName = "Reason";
        colReason.FillWeight = 24F;
        colReason.HeaderText = "Reason";
        colReason.Name = "Reason";
        colReason.ReadOnly = true;
        // 
        // colNotes
        // 
        colNotes.DataPropertyName = "AdminNotes";
        colNotes.HeaderText = "Admin Notes";
        colNotes.Name = "AdminNotes";
        colNotes.ReadOnly = true;
        colNotes.Visible = false;
        // 
        // cardDetails
        // 
        cardDetails.BackColor = Theme.CardBackground;
        cardDetails.BorderColor = Theme.Border;
        cardDetails.BorderWidth = 1;
        cardDetails.Controls.Add(detailsLayout);
        cardDetails.CornerRadius = 12;
        cardDetails.Dock = DockStyle.Fill;
        cardDetails.Location = new Point(693, 0);
        cardDetails.Margin = new Padding(0);
        cardDetails.Name = "cardDetails";
        cardDetails.Padding = new Padding(20);
        cardDetails.Size = new Size(357, 546);
        cardDetails.TabIndex = 1;
        // 
        // detailsLayout
        // 
        detailsLayout.BackColor = Theme.CardBackground;
        detailsLayout.ColumnCount = 1;
        detailsLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        detailsLayout.Controls.Add(lblDetailsTitle, 0, 0);
        detailsLayout.Controls.Add(statusRow, 0, 1);
        detailsLayout.Controls.Add(lblNotesCaption, 0, 2);
        detailsLayout.Controls.Add(txtAdminNotes, 0, 3);
        detailsLayout.Controls.Add(btnCancel, 0, 4);
        detailsLayout.Dock = DockStyle.Fill;
        detailsLayout.Location = new Point(20, 20);
        detailsLayout.Margin = new Padding(0);
        detailsLayout.Name = "detailsLayout";
        detailsLayout.RowCount = 5;
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        detailsLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        detailsLayout.Size = new Size(317, 506);
        detailsLayout.TabIndex = 0;
        // 
        // lblDetailsTitle
        // 
        lblDetailsTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblDetailsTitle.AutoSize = true;
        lblDetailsTitle.Font = Theme.SectionTitleFont;
        lblDetailsTitle.ForeColor = Theme.Text;
        lblDetailsTitle.Location = new Point(0, 0);
        lblDetailsTitle.Margin = new Padding(0, 0, 0, 12);
        lblDetailsTitle.Name = "lblDetailsTitle";
        lblDetailsTitle.Size = new Size(317, 30);
        lblDetailsTitle.TabIndex = 0;
        lblDetailsTitle.Text = "Appointment details";
        lblDetailsTitle.UseMnemonic = false;
        // 
        // statusRow
        // 
        statusRow.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        statusRow.ColumnCount = 2;
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 62F));
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statusRow.Controls.Add(lblStatusCaption, 0, 0);
        statusRow.Controls.Add(lblStatusValue, 1, 0);
        statusRow.Location = new Point(0, 42);
        statusRow.Margin = new Padding(0, 0, 0, 14);
        statusRow.Name = "statusRow";
        statusRow.RowCount = 1;
        statusRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statusRow.Size = new Size(317, 32);
        statusRow.TabIndex = 1;
        // 
        // lblStatusCaption
        // 
        lblStatusCaption.Anchor = AnchorStyles.Left;
        lblStatusCaption.AutoSize = true;
        lblStatusCaption.Font = Theme.CaptionFont;
        lblStatusCaption.ForeColor = Theme.MutedText;
        lblStatusCaption.Location = new Point(0, 8);
        lblStatusCaption.Margin = new Padding(0);
        lblStatusCaption.Name = "lblStatusCaption";
        lblStatusCaption.Size = new Size(42, 15);
        lblStatusCaption.TabIndex = 0;
        lblStatusCaption.Text = "Status";
        lblStatusCaption.UseMnemonic = false;
        // 
        // lblStatusValue
        // 
        lblStatusValue.Anchor = AnchorStyles.Left;
        lblStatusValue.BackColor = Theme.NeutralBackground;
        lblStatusValue.Font = Theme.ChipFont;
        lblStatusValue.ForeColor = Theme.Neutral;
        lblStatusValue.Location = new Point(62, 3);
        lblStatusValue.Margin = new Padding(0);
        lblStatusValue.Name = "lblStatusValue";
        lblStatusValue.Size = new Size(120, 26);
        lblStatusValue.TabIndex = 1;
        lblStatusValue.Text = "-";
        lblStatusValue.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblNotesCaption
        // 
        lblNotesCaption.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblNotesCaption.AutoSize = true;
        lblNotesCaption.Font = Theme.FieldLabelFont;
        lblNotesCaption.ForeColor = Theme.Text;
        lblNotesCaption.Location = new Point(0, 88);
        lblNotesCaption.Margin = new Padding(0, 0, 0, 6);
        lblNotesCaption.Name = "lblNotesCaption";
        lblNotesCaption.Size = new Size(317, 17);
        lblNotesCaption.TabIndex = 2;
        lblNotesCaption.Text = "Admin notes";
        lblNotesCaption.UseMnemonic = false;
        // 
        // txtAdminNotes
        // 
        txtAdminNotes.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtAdminNotes.BackColor = Theme.PageBackground;
        txtAdminNotes.BorderStyle = BorderStyle.FixedSingle;
        txtAdminNotes.Font = Theme.BodyFont;
        txtAdminNotes.ForeColor = Theme.Text;
        txtAdminNotes.Location = new Point(0, 111);
        txtAdminNotes.Margin = new Padding(0, 0, 0, 14);
        txtAdminNotes.Multiline = true;
        txtAdminNotes.Name = "txtAdminNotes";
        txtAdminNotes.ReadOnly = true;
        txtAdminNotes.ScrollBars = ScrollBars.Vertical;
        txtAdminNotes.Size = new Size(317, 341);
        txtAdminNotes.TabIndex = 3;
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Left;
        btnCancel.Location = new Point(0, 466);
        btnCancel.Margin = new Padding(0);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(180, 40);
        btnCancel.TabIndex = 4;
        btnCancel.Text = "Cancel Appointment";
        btnCancel.Click += btnCancel_Click;
        // 
        // MyAppointmentsControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = Theme.BodyFont;
        Name = "MyAppointmentsControl";
        Size = new Size(1050, 620);
        Load += MyAppointmentsControl_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerTitle.ResumeLayout(false);
        headerTitle.PerformLayout();
        contentLayout.ResumeLayout(false);
        cardGrid.ResumeLayout(false);
        gridLayout.ResumeLayout(false);
        gridLayout.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        cardDetails.ResumeLayout(false);
        detailsLayout.ResumeLayout(false);
        detailsLayout.PerformLayout();
        statusRow.ResumeLayout(false);
        statusRow.PerformLayout();
        ResumeLayout(false);
    }
}
