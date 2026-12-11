namespace PawsAndPulseMedicalCare.Controls;

partial class RequestsControl
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private TableLayoutPanel headerLayout;
    private TableLayoutPanel headerTitle;
    private Label lblTitle;
    private Label lblSubtitle;
    private SecondaryButton btnRefresh;
    private RoundedPanel filterPanel;
    private TableLayoutPanel filterLayout;
    private SearchBox txtSearch;
    private ComboBox cmbStatusFilter;
    private Label lblFilterCount;
    private TableLayoutPanel mainLayout;
    private RoundedPanel cardList;
    private TableLayoutPanel listLayout;
    private Label lblListTitle;
    private Panel pnlListHost;
    private StyledDataGridView dgvRequests;
    private DataGridViewTextBoxColumn colRequestId;
    private DataGridViewTextBoxColumn colOwner;
    private DataGridViewTextBoxColumn colPet;
    private DataGridViewTextBoxColumn colType;
    private DataGridViewTextBoxColumn colStatus;
    private DataGridViewTextBoxColumn colCreated;
    private DataGridViewTextBoxColumn colDetails;
    private DataGridViewTextBoxColumn colResponse;
    private Label lblEmpty;
    private RoundedPanel cardEditor;
    private TableLayoutPanel editorLayout;
    private Label lblSelected;
    private Label lblDetails;
    private TextBox txtDetails;
    private TableLayoutPanel statusRow;
    private Label lblStatusField;
    private ComboBox cmbStatus;
    private Label lblResponse;
    private TextBox txtResponse;
    private PrimaryButton btnSave;
    private Label lblStatus;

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
        filterPanel = new RoundedPanel();
        filterLayout = new TableLayoutPanel();
        txtSearch = new SearchBox();
        cmbStatusFilter = new ComboBox();
        lblFilterCount = new Label();
        mainLayout = new TableLayoutPanel();
        cardList = new RoundedPanel();
        listLayout = new TableLayoutPanel();
        lblListTitle = new Label();
        pnlListHost = new Panel();
        dgvRequests = new StyledDataGridView();
        colRequestId = new DataGridViewTextBoxColumn();
        colOwner = new DataGridViewTextBoxColumn();
        colPet = new DataGridViewTextBoxColumn();
        colType = new DataGridViewTextBoxColumn();
        colStatus = new DataGridViewTextBoxColumn();
        colCreated = new DataGridViewTextBoxColumn();
        colDetails = new DataGridViewTextBoxColumn();
        colResponse = new DataGridViewTextBoxColumn();
        lblEmpty = new Label();
        cardEditor = new RoundedPanel();
        editorLayout = new TableLayoutPanel();
        lblSelected = new Label();
        lblDetails = new Label();
        txtDetails = new TextBox();
        statusRow = new TableLayoutPanel();
        lblStatusField = new Label();
        cmbStatus = new ComboBox();
        lblResponse = new Label();
        txtResponse = new TextBox();
        btnSave = new PrimaryButton();
        lblStatus = new Label();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitle.SuspendLayout();
        filterPanel.SuspendLayout();
        filterLayout.SuspendLayout();
        mainLayout.SuspendLayout();
        cardList.SuspendLayout();
        listLayout.SuspendLayout();
        pnlListHost.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)dgvRequests).BeginInit();
        cardEditor.SuspendLayout();
        editorLayout.SuspendLayout();
        statusRow.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.BackColor = Theme.PageBackground;
        rootLayout.ColumnCount = 1;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(filterPanel, 0, 1);
        rootLayout.Controls.Add(mainLayout, 0, 2);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 3;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 68F));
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
        lblTitle.Text = "Requests Inbox";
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
        lblSubtitle.Text = "Review and respond to client requests.";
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
        // filterPanel
        // 
        filterPanel.BackColor = Theme.CardBackground;
        filterPanel.BorderColor = Theme.Border;
        filterPanel.BorderWidth = 1;
        filterPanel.Controls.Add(filterLayout);
        filterPanel.CornerRadius = 12;
        filterPanel.Dock = DockStyle.Fill;
        filterPanel.Location = new Point(0, 74);
        filterPanel.Margin = new Padding(0, 0, 0, 12);
        filterPanel.Name = "filterPanel";
        filterPanel.Padding = new Padding(14, 9, 14, 9);
        filterPanel.Size = new Size(1050, 56);
        filterPanel.TabIndex = 1;
        // 
        // filterLayout
        // 
        filterLayout.BackColor = Theme.CardBackground;
        filterLayout.ColumnCount = 3;
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        filterLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 150F));
        filterLayout.Controls.Add(txtSearch, 0, 0);
        filterLayout.Controls.Add(cmbStatusFilter, 1, 0);
        filterLayout.Controls.Add(lblFilterCount, 2, 0);
        filterLayout.Dock = DockStyle.Fill;
        filterLayout.Location = new Point(14, 9);
        filterLayout.Margin = new Padding(0);
        filterLayout.Name = "filterLayout";
        filterLayout.RowCount = 1;
        filterLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        filterLayout.Size = new Size(1022, 38);
        filterLayout.TabIndex = 0;
        // 
        // txtSearch
        // 
        txtSearch.Dock = DockStyle.Fill;
        txtSearch.Location = new Point(0, 0);
        txtSearch.Margin = new Padding(0, 0, 12, 0);
        txtSearch.Name = "txtSearch";
        txtSearch.PlaceholderText = "Search owner, pet, type, or details...";
        txtSearch.Size = new Size(710, 38);
        txtSearch.TabIndex = 0;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // cmbStatusFilter
        // 
        cmbStatusFilter.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbStatusFilter.BackColor = Theme.CardBackground;
        cmbStatusFilter.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatusFilter.FlatStyle = FlatStyle.Flat;
        cmbStatusFilter.Font = Theme.BodyFont;
        cmbStatusFilter.ForeColor = Theme.Text;
        cmbStatusFilter.Items.AddRange(new object[] { "All statuses", "Pending", "Approved", "Rejected", "Completed", "Cancelled" });
        cmbStatusFilter.Location = new Point(722, 6);
        cmbStatusFilter.Margin = new Padding(0, 6, 12, 6);
        cmbStatusFilter.Name = "cmbStatusFilter";
        cmbStatusFilter.Size = new Size(138, 25);
        cmbStatusFilter.TabIndex = 1;
        cmbStatusFilter.SelectedIndexChanged += cmbStatusFilter_SelectedIndexChanged;
        // 
        // lblFilterCount
        // 
        lblFilterCount.Dock = DockStyle.Fill;
        lblFilterCount.Font = Theme.CaptionFont;
        lblFilterCount.ForeColor = Theme.MutedText;
        lblFilterCount.Location = new Point(872, 0);
        lblFilterCount.Margin = new Padding(0);
        lblFilterCount.Name = "lblFilterCount";
        lblFilterCount.Size = new Size(150, 38);
        lblFilterCount.TabIndex = 2;
        lblFilterCount.Text = "0 requests";
        lblFilterCount.TextAlign = ContentAlignment.MiddleRight;
        lblFilterCount.UseMnemonic = false;
        // 
        // mainLayout
        // 
        mainLayout.ColumnCount = 2;
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 62F));
        mainLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 38F));
        mainLayout.Controls.Add(cardList, 0, 0);
        mainLayout.Controls.Add(cardEditor, 1, 0);
        mainLayout.Dock = DockStyle.Fill;
        mainLayout.Location = new Point(0, 142);
        mainLayout.Margin = new Padding(0);
        mainLayout.Name = "mainLayout";
        mainLayout.RowCount = 1;
        mainLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        mainLayout.Size = new Size(1050, 478);
        mainLayout.TabIndex = 2;
        // 
        // cardList
        // 
        cardList.BackColor = Theme.CardBackground;
        cardList.BorderColor = Theme.Border;
        cardList.BorderWidth = 1;
        cardList.Controls.Add(listLayout);
        cardList.CornerRadius = 12;
        cardList.Dock = DockStyle.Fill;
        cardList.Location = new Point(0, 0);
        cardList.Margin = new Padding(0, 0, 12, 0);
        cardList.Name = "cardList";
        cardList.Padding = new Padding(16);
        cardList.Size = new Size(639, 478);
        cardList.TabIndex = 0;
        // 
        // listLayout
        // 
        listLayout.BackColor = Theme.CardBackground;
        listLayout.ColumnCount = 1;
        listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        listLayout.Controls.Add(lblListTitle, 0, 0);
        listLayout.Controls.Add(pnlListHost, 0, 1);
        listLayout.Dock = DockStyle.Fill;
        listLayout.Location = new Point(16, 16);
        listLayout.Margin = new Padding(0);
        listLayout.Name = "listLayout";
        listLayout.RowCount = 2;
        listLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        listLayout.Size = new Size(607, 446);
        listLayout.TabIndex = 0;
        // 
        // lblListTitle
        // 
        lblListTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblListTitle.AutoSize = true;
        lblListTitle.Font = Theme.SectionTitleFont;
        lblListTitle.ForeColor = Theme.Text;
        lblListTitle.Location = new Point(0, 0);
        lblListTitle.Margin = new Padding(0, 0, 0, 10);
        lblListTitle.Name = "lblListTitle";
        lblListTitle.Size = new Size(607, 30);
        lblListTitle.TabIndex = 0;
        lblListTitle.Text = "Request queue";
        lblListTitle.UseMnemonic = false;
        // 
        // pnlListHost
        // 
        pnlListHost.BackColor = Theme.CardBackground;
        pnlListHost.Controls.Add(dgvRequests);
        pnlListHost.Controls.Add(lblEmpty);
        pnlListHost.Dock = DockStyle.Fill;
        pnlListHost.Location = new Point(0, 40);
        pnlListHost.Margin = new Padding(0);
        pnlListHost.Name = "pnlListHost";
        pnlListHost.Size = new Size(607, 406);
        pnlListHost.TabIndex = 1;
        // 
        // dgvRequests
        // 
        dgvRequests.AllowUserToAddRows = false;
        dgvRequests.AllowUserToDeleteRows = false;
        dgvRequests.AutoGenerateColumns = false;
        dgvRequests.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgvRequests.Columns.AddRange(new DataGridViewColumn[] { colRequestId, colOwner, colPet, colType, colStatus, colCreated, colDetails, colResponse });
        dgvRequests.Dock = DockStyle.Fill;
        dgvRequests.Location = new Point(0, 0);
        dgvRequests.Margin = new Padding(0);
        dgvRequests.Name = "dgvRequests";
        dgvRequests.ReadOnly = true;
        dgvRequests.Size = new Size(607, 406);
        dgvRequests.TabIndex = 0;
        dgvRequests.SelectionChanged += dgvRequests_SelectionChanged;
        // 
        // colRequestId
        // 
        colRequestId.DataPropertyName = "RequestId";
        colRequestId.HeaderText = "ID";
        colRequestId.Name = "RequestId";
        colRequestId.ReadOnly = true;
        colRequestId.Visible = false;
        // 
        // colOwner
        // 
        colOwner.DataPropertyName = "Owner";
        colOwner.FillWeight = 22F;
        colOwner.HeaderText = "Owner";
        colOwner.Name = "Owner";
        colOwner.ReadOnly = true;
        colOwner.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colPet
        // 
        colPet.DataPropertyName = "Pet";
        colPet.FillWeight = 14F;
        colPet.HeaderText = "Pet";
        colPet.Name = "Pet";
        colPet.ReadOnly = true;
        colPet.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colType
        // 
        colType.DataPropertyName = "Type";
        colType.FillWeight = 18F;
        colType.HeaderText = "Type";
        colType.Name = "Type";
        colType.ReadOnly = true;
        colType.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colStatus
        // 
        colStatus.DataPropertyName = "Status";
        colStatus.FillWeight = 14F;
        colStatus.HeaderText = "Status";
        colStatus.Name = "Status";
        colStatus.ReadOnly = true;
        colStatus.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colCreated
        // 
        colCreated.DataPropertyName = "Created";
        colCreated.FillWeight = 32F;
        colCreated.HeaderText = "Created";
        colCreated.Name = "Created";
        colCreated.ReadOnly = true;
        colCreated.SortMode = DataGridViewColumnSortMode.NotSortable;
        // 
        // colDetails
        // 
        colDetails.DataPropertyName = "Details";
        colDetails.HeaderText = "Details";
        colDetails.Name = "Details";
        colDetails.ReadOnly = true;
        colDetails.Visible = false;
        // 
        // colResponse
        // 
        colResponse.DataPropertyName = "Response";
        colResponse.HeaderText = "Response";
        colResponse.Name = "Response";
        colResponse.ReadOnly = true;
        colResponse.Visible = false;
        // 
        // lblEmpty
        // 
        lblEmpty.Dock = DockStyle.Fill;
        lblEmpty.Font = Theme.BodyFont;
        lblEmpty.ForeColor = Theme.MutedText;
        lblEmpty.Location = new Point(0, 0);
        lblEmpty.Name = "lblEmpty";
        lblEmpty.Size = new Size(607, 406);
        lblEmpty.TabIndex = 1;
        lblEmpty.Text = "No requests match your filters.";
        lblEmpty.TextAlign = ContentAlignment.MiddleCenter;
        lblEmpty.UseMnemonic = false;
        lblEmpty.Visible = false;
        // 
        // cardEditor
        // 
        cardEditor.BackColor = Theme.CardBackground;
        cardEditor.BorderColor = Theme.Border;
        cardEditor.BorderWidth = 1;
        cardEditor.Controls.Add(editorLayout);
        cardEditor.CornerRadius = 12;
        cardEditor.Dock = DockStyle.Fill;
        cardEditor.Location = new Point(651, 0);
        cardEditor.Margin = new Padding(0);
        cardEditor.Name = "cardEditor";
        cardEditor.Padding = new Padding(16);
        cardEditor.Size = new Size(399, 478);
        cardEditor.TabIndex = 1;
        // 
        // editorLayout
        // 
        editorLayout.BackColor = Theme.CardBackground;
        editorLayout.ColumnCount = 1;
        editorLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        editorLayout.Controls.Add(lblSelected, 0, 0);
        editorLayout.Controls.Add(lblDetails, 0, 1);
        editorLayout.Controls.Add(txtDetails, 0, 2);
        editorLayout.Controls.Add(statusRow, 0, 3);
        editorLayout.Controls.Add(lblResponse, 0, 4);
        editorLayout.Controls.Add(txtResponse, 0, 5);
        editorLayout.Controls.Add(btnSave, 0, 6);
        editorLayout.Controls.Add(lblStatus, 0, 7);
        editorLayout.Dock = DockStyle.Fill;
        editorLayout.Location = new Point(16, 16);
        editorLayout.Margin = new Padding(0);
        editorLayout.Name = "editorLayout";
        editorLayout.RowCount = 8;
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 32F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 74F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 54F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 48F));
        editorLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        editorLayout.Size = new Size(367, 446);
        editorLayout.TabIndex = 0;
        // 
        // lblSelected
        // 
        lblSelected.AutoEllipsis = true;
        lblSelected.Dock = DockStyle.Fill;
        lblSelected.Font = Theme.SectionTitleFont;
        lblSelected.ForeColor = Theme.Text;
        lblSelected.Location = new Point(0, 0);
        lblSelected.Margin = new Padding(0, 0, 0, 8);
        lblSelected.Name = "lblSelected";
        lblSelected.Size = new Size(367, 24);
        lblSelected.TabIndex = 0;
        lblSelected.Text = "Select a request";
        lblSelected.TextAlign = ContentAlignment.MiddleLeft;
        lblSelected.UseMnemonic = false;
        // 
        // lblDetails
        // 
        lblDetails.Dock = DockStyle.Fill;
        lblDetails.Font = Theme.FieldLabelFont;
        lblDetails.ForeColor = Theme.Text;
        lblDetails.Location = new Point(0, 32);
        lblDetails.Margin = new Padding(0, 0, 0, 6);
        lblDetails.Name = "lblDetails";
        lblDetails.Size = new Size(367, 14);
        lblDetails.TabIndex = 1;
        lblDetails.Text = "Request details";
        lblDetails.TextAlign = ContentAlignment.MiddleLeft;
        lblDetails.UseMnemonic = false;
        // 
        // txtDetails
        // 
        txtDetails.AcceptsReturn = true;
        txtDetails.BackColor = Theme.HeaderBackground;
        txtDetails.BorderStyle = BorderStyle.FixedSingle;
        txtDetails.Dock = DockStyle.Fill;
        txtDetails.Font = Theme.BodyFont;
        txtDetails.ForeColor = Theme.Text;
        txtDetails.Location = new Point(0, 52);
        txtDetails.Margin = new Padding(0, 0, 0, 12);
        txtDetails.Multiline = true;
        txtDetails.Name = "txtDetails";
        txtDetails.ReadOnly = true;
        txtDetails.ScrollBars = ScrollBars.Vertical;
        txtDetails.Size = new Size(367, 62);
        txtDetails.TabIndex = 2;
        // 
        // statusRow
        // 
        statusRow.BackColor = Theme.CardBackground;
        statusRow.ColumnCount = 2;
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 64F));
        statusRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        statusRow.Controls.Add(lblStatusField, 0, 0);
        statusRow.Controls.Add(cmbStatus, 1, 0);
        statusRow.Dock = DockStyle.Fill;
        statusRow.Location = new Point(0, 126);
        statusRow.Margin = new Padding(0, 0, 0, 12);
        statusRow.Name = "statusRow";
        statusRow.RowCount = 1;
        statusRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        statusRow.Size = new Size(367, 42);
        statusRow.TabIndex = 3;
        // 
        // lblStatusField
        // 
        lblStatusField.Anchor = AnchorStyles.Left;
        lblStatusField.AutoSize = true;
        lblStatusField.Font = Theme.FieldLabelFont;
        lblStatusField.ForeColor = Theme.Text;
        lblStatusField.Location = new Point(0, 12);
        lblStatusField.Margin = new Padding(0);
        lblStatusField.Name = "lblStatusField";
        lblStatusField.Size = new Size(44, 17);
        lblStatusField.TabIndex = 0;
        lblStatusField.Text = "Status";
        lblStatusField.UseMnemonic = false;
        // 
        // cmbStatus
        // 
        cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbStatus.BackColor = Theme.CardBackground;
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.FlatStyle = FlatStyle.Flat;
        cmbStatus.Font = Theme.BodyFont;
        cmbStatus.ForeColor = Theme.Text;
        cmbStatus.Items.AddRange(new object[] { "Pending", "Approved", "Rejected", "Completed", "Cancelled" });
        cmbStatus.Location = new Point(64, 8);
        cmbStatus.Margin = new Padding(0, 8, 0, 8);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(303, 25);
        cmbStatus.TabIndex = 1;
        // 
        // lblResponse
        // 
        lblResponse.Dock = DockStyle.Fill;
        lblResponse.Font = Theme.FieldLabelFont;
        lblResponse.ForeColor = Theme.Text;
        lblResponse.Location = new Point(0, 180);
        lblResponse.Margin = new Padding(0, 0, 0, 6);
        lblResponse.Name = "lblResponse";
        lblResponse.Size = new Size(367, 14);
        lblResponse.TabIndex = 4;
        lblResponse.Text = "Admin response";
        lblResponse.TextAlign = ContentAlignment.MiddleLeft;
        lblResponse.UseMnemonic = false;
        // 
        // txtResponse
        // 
        txtResponse.AcceptsReturn = true;
        txtResponse.BackColor = Theme.CardBackground;
        txtResponse.BorderStyle = BorderStyle.FixedSingle;
        txtResponse.Dock = DockStyle.Fill;
        txtResponse.Font = Theme.BodyFont;
        txtResponse.ForeColor = Theme.Text;
        txtResponse.Location = new Point(0, 200);
        txtResponse.Margin = new Padding(0, 0, 0, 12);
        txtResponse.Multiline = true;
        txtResponse.Name = "txtResponse";
        txtResponse.ScrollBars = ScrollBars.Vertical;
        txtResponse.Size = new Size(367, 186);
        txtResponse.TabIndex = 5;
        // 
        // btnSave
        // 
        btnSave.Dock = DockStyle.Fill;
        btnSave.Location = new Point(0, 398);
        btnSave.Margin = new Padding(0, 0, 0, 8);
        btnSave.Name = "btnSave";
        btnSave.Size = new Size(367, 40);
        btnSave.TabIndex = 6;
        btnSave.Text = "Save response";
        btnSave.Click += btnSave_Click;
        // 
        // lblStatus
        // 
        lblStatus.AutoEllipsis = true;
        lblStatus.Dock = DockStyle.Fill;
        lblStatus.Font = Theme.CaptionFont;
        lblStatus.ForeColor = Theme.MutedText;
        lblStatus.Location = new Point(0, 446);
        lblStatus.Margin = new Padding(0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(367, 20);
        lblStatus.TabIndex = 7;
        lblStatus.Text = "No request selected.";
        lblStatus.TextAlign = ContentAlignment.MiddleLeft;
        lblStatus.UseMnemonic = false;
        // 
        // RequestsControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = Theme.BodyFont;
        Name = "RequestsControl";
        Size = new Size(1050, 620);
        Load += RequestsControl_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerTitle.ResumeLayout(false);
        headerTitle.PerformLayout();
        filterPanel.ResumeLayout(false);
        filterLayout.ResumeLayout(false);
        filterLayout.PerformLayout();
        mainLayout.ResumeLayout(false);
        cardList.ResumeLayout(false);
        listLayout.ResumeLayout(false);
        listLayout.PerformLayout();
        pnlListHost.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)dgvRequests).EndInit();
        cardEditor.ResumeLayout(false);
        editorLayout.ResumeLayout(false);
        statusRow.ResumeLayout(false);
        statusRow.PerformLayout();
        ResumeLayout(false);
    }
}
