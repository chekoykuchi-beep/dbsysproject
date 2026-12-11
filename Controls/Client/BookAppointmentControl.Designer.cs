namespace PawsAndPulseMedicalCare.Controls.Client;

partial class BookAppointmentControl
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private TableLayoutPanel headerLayout;
    private TableLayoutPanel headerTitle;
    private Label lblTitle;
    private Label lblInfo;
    private TableLayoutPanel contentLayout;
    private RoundedPanel pnlForm;
    private TableLayoutPanel formLayout;
    private Label lblPet;
    private ComboBox cmbPet;
    private Label lblService;
    private ComboBox cmbService;
    private Label lblDate;
    private DateTimePicker dtpDate;
    private Label lblReason;
    private TextBox txtReason;
    private Label lblStatus;
    private ComboBox cmbStatus;
    private TableLayoutPanel pnlActions;
    private PrimaryButton btnSubmit;
    private SecondaryButton btnClear;
    private RoundedPanel cardInfo;
    private TableLayoutPanel infoLayout;
    private Label lblInfoTitle;
    private Label lblInfoBody;
    private Label lblInfoNote;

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
        contentLayout = new TableLayoutPanel();
        pnlForm = new RoundedPanel();
        formLayout = new TableLayoutPanel();
        lblPet = new Label();
        cmbPet = new ComboBox();
        lblService = new Label();
        cmbService = new ComboBox();
        lblDate = new Label();
        dtpDate = new DateTimePicker();
        lblReason = new Label();
        txtReason = new TextBox();
        lblStatus = new Label();
        cmbStatus = new ComboBox();
        pnlActions = new TableLayoutPanel();
        btnSubmit = new PrimaryButton();
        btnClear = new SecondaryButton();
        cardInfo = new RoundedPanel();
        infoLayout = new TableLayoutPanel();
        lblInfoTitle = new Label();
        lblInfoBody = new Label();
        lblInfoNote = new Label();
        rootLayout.SuspendLayout();
        headerLayout.SuspendLayout();
        headerTitle.SuspendLayout();
        contentLayout.SuspendLayout();
        pnlForm.SuspendLayout();
        formLayout.SuspendLayout();
        pnlActions.SuspendLayout();
        cardInfo.SuspendLayout();
        infoLayout.SuspendLayout();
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
        headerLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        headerLayout.BackColor = Theme.PageBackground;
        headerLayout.ColumnCount = 1;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.Controls.Add(headerTitle, 0, 0);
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
        headerTitle.Controls.Add(lblInfo, 0, 1);
        headerTitle.Location = new Point(0, 0);
        headerTitle.Margin = new Padding(0);
        headerTitle.Name = "headerTitle";
        headerTitle.RowCount = 2;
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerTitle.Size = new Size(1050, 62);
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
        lblTitle.Size = new Size(1050, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Book Appointment";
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
        lblInfo.Size = new Size(1050, 19);
        lblInfo.TabIndex = 1;
        lblInfo.Text = "Choose a pet, service, and preferred schedule for your visit.";
        lblInfo.UseMnemonic = false;
        // 
        // contentLayout
        // 
        contentLayout.ColumnCount = 2;
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 64F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 36F));
        contentLayout.Controls.Add(pnlForm, 0, 0);
        contentLayout.Controls.Add(cardInfo, 1, 0);
        contentLayout.Dock = DockStyle.Fill;
        contentLayout.Location = new Point(0, 74);
        contentLayout.Margin = new Padding(0);
        contentLayout.Name = "contentLayout";
        contentLayout.RowCount = 1;
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        contentLayout.Size = new Size(1050, 546);
        contentLayout.TabIndex = 1;
        // 
        // pnlForm
        // 
        pnlForm.BackColor = Theme.CardBackground;
        pnlForm.BorderColor = Theme.Border;
        pnlForm.BorderWidth = 1;
        pnlForm.Controls.Add(formLayout);
        pnlForm.CornerRadius = 12;
        pnlForm.Dock = DockStyle.Fill;
        pnlForm.Location = new Point(0, 0);
        pnlForm.Margin = new Padding(0, 0, 12, 0);
        pnlForm.Name = "pnlForm";
        pnlForm.Padding = new Padding(20);
        pnlForm.Size = new Size(660, 546);
        pnlForm.TabIndex = 0;
        // 
        // formLayout
        // 
        formLayout.BackColor = Theme.CardBackground;
        formLayout.ColumnCount = 1;
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        formLayout.Controls.Add(lblPet, 0, 0);
        formLayout.Controls.Add(cmbPet, 0, 1);
        formLayout.Controls.Add(lblService, 0, 2);
        formLayout.Controls.Add(cmbService, 0, 3);
        formLayout.Controls.Add(lblDate, 0, 4);
        formLayout.Controls.Add(dtpDate, 0, 5);
        formLayout.Controls.Add(lblReason, 0, 6);
        formLayout.Controls.Add(txtReason, 0, 7);
        formLayout.Controls.Add(lblStatus, 0, 8);
        formLayout.Controls.Add(cmbStatus, 0, 9);
        formLayout.Controls.Add(pnlActions, 0, 10);
        formLayout.Dock = DockStyle.Fill;
        formLayout.Location = new Point(20, 20);
        formLayout.Margin = new Padding(0);
        formLayout.Name = "formLayout";
        formLayout.RowCount = 11;
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.Size = new Size(620, 506);
        formLayout.TabIndex = 0;
        // 
        // lblPet
        // 
        lblPet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblPet.AutoSize = true;
        lblPet.Font = Theme.FieldLabelFont;
        lblPet.ForeColor = Theme.Text;
        lblPet.Location = new Point(0, 0);
        lblPet.Margin = new Padding(0, 0, 0, 6);
        lblPet.Name = "lblPet";
        lblPet.Size = new Size(620, 17);
        lblPet.TabIndex = 0;
        lblPet.Text = "Pet";
        lblPet.UseMnemonic = false;
        // 
        // cmbPet
        // 
        cmbPet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbPet.BackColor = Theme.CardBackground;
        cmbPet.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbPet.FlatStyle = FlatStyle.Flat;
        cmbPet.Font = Theme.BodyFont;
        cmbPet.ForeColor = Theme.Text;
        cmbPet.Location = new Point(0, 23);
        cmbPet.Margin = new Padding(0, 0, 0, 14);
        cmbPet.Name = "cmbPet";
        cmbPet.Size = new Size(620, 25);
        cmbPet.TabIndex = 1;
        // 
        // lblService
        // 
        lblService.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblService.AutoSize = true;
        lblService.Font = Theme.FieldLabelFont;
        lblService.ForeColor = Theme.Text;
        lblService.Location = new Point(0, 74);
        lblService.Margin = new Padding(0, 0, 0, 6);
        lblService.Name = "lblService";
        lblService.Size = new Size(620, 17);
        lblService.TabIndex = 2;
        lblService.Text = "Service";
        lblService.UseMnemonic = false;
        // 
        // cmbService
        // 
        cmbService.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbService.BackColor = Theme.CardBackground;
        cmbService.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbService.FlatStyle = FlatStyle.Flat;
        cmbService.Font = Theme.BodyFont;
        cmbService.ForeColor = Theme.Text;
        cmbService.Location = new Point(0, 97);
        cmbService.Margin = new Padding(0, 0, 0, 14);
        cmbService.Name = "cmbService";
        cmbService.Size = new Size(620, 25);
        cmbService.TabIndex = 3;
        // 
        // lblDate
        // 
        lblDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblDate.AutoSize = true;
        lblDate.Font = Theme.FieldLabelFont;
        lblDate.ForeColor = Theme.Text;
        lblDate.Location = new Point(0, 148);
        lblDate.Margin = new Padding(0, 0, 0, 6);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(620, 17);
        lblDate.TabIndex = 4;
        lblDate.Text = "Preferred Date / Time";
        lblDate.UseMnemonic = false;
        // 
        // dtpDate
        // 
        dtpDate.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        dtpDate.CalendarFont = Theme.BodyFont;
        dtpDate.CustomFormat = "yyyy-MM-dd HH:mm";
        dtpDate.Font = Theme.BodyFont;
        dtpDate.Format = DateTimePickerFormat.Custom;
        dtpDate.Location = new Point(0, 171);
        dtpDate.Margin = new Padding(0, 0, 0, 14);
        dtpDate.Name = "dtpDate";
        dtpDate.ShowUpDown = true;
        dtpDate.Size = new Size(620, 25);
        dtpDate.TabIndex = 5;
        dtpDate.Value = new DateTime(2026, 12, 3, 12, 0, 0, 0);
        // 
        // lblReason
        // 
        lblReason.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblReason.AutoSize = true;
        lblReason.Font = Theme.FieldLabelFont;
        lblReason.ForeColor = Theme.Text;
        lblReason.Location = new Point(0, 222);
        lblReason.Margin = new Padding(0, 0, 0, 6);
        lblReason.Name = "lblReason";
        lblReason.Size = new Size(620, 17);
        lblReason.TabIndex = 6;
        lblReason.Text = "Reason for Visit";
        lblReason.UseMnemonic = false;
        // 
        // txtReason
        // 
        txtReason.AcceptsReturn = true;
        txtReason.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtReason.BackColor = Theme.CardBackground;
        txtReason.BorderStyle = BorderStyle.FixedSingle;
        txtReason.Font = Theme.BodyFont;
        txtReason.ForeColor = Theme.Text;
        txtReason.Location = new Point(0, 245);
        txtReason.Margin = new Padding(0, 0, 0, 14);
        txtReason.Multiline = true;
        txtReason.Name = "txtReason";
        txtReason.ScrollBars = ScrollBars.Vertical;
        txtReason.Size = new Size(620, 72);
        txtReason.TabIndex = 7;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = true;
        lblStatus.Font = Theme.FieldLabelFont;
        lblStatus.ForeColor = Theme.Text;
        lblStatus.Location = new Point(0, 338);
        lblStatus.Margin = new Padding(0, 0, 0, 6);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(620, 17);
        lblStatus.TabIndex = 8;
        lblStatus.Text = "Status";
        lblStatus.UseMnemonic = false;
        // 
        // cmbStatus
        // 
        cmbStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbStatus.BackColor = Theme.HeaderBackground;
        cmbStatus.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbStatus.Enabled = false;
        cmbStatus.FlatStyle = FlatStyle.Flat;
        cmbStatus.Font = Theme.BodyFont;
        cmbStatus.ForeColor = Theme.MutedText;
        cmbStatus.Items.AddRange(new object[] { "Pending" });
        cmbStatus.Location = new Point(0, 361);
        cmbStatus.Margin = new Padding(0, 0, 0, 14);
        cmbStatus.Name = "cmbStatus";
        cmbStatus.Size = new Size(620, 25);
        cmbStatus.TabIndex = 9;
        // 
        // pnlActions
        // 
        pnlActions.Anchor = AnchorStyles.Left;
        pnlActions.ColumnCount = 2;
        pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172F));
        pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        pnlActions.Controls.Add(btnSubmit, 0, 0);
        pnlActions.Controls.Add(btnClear, 1, 0);
        pnlActions.Location = new Point(0, 400);
        pnlActions.Margin = new Padding(0);
        pnlActions.Name = "pnlActions";
        pnlActions.RowCount = 1;
        pnlActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pnlActions.Size = new Size(304, 40);
        pnlActions.TabIndex = 10;
        // 
        // btnSubmit
        // 
        btnSubmit.Anchor = AnchorStyles.Left;
        btnSubmit.Location = new Point(0, 0);
        btnSubmit.Margin = new Padding(0, 0, 12, 0);
        btnSubmit.Name = "btnSubmit";
        btnSubmit.Size = new Size(160, 40);
        btnSubmit.TabIndex = 0;
        btnSubmit.Text = "Submit Request";
        btnSubmit.Click += btnSubmit_Click;
        // 
        // btnClear
        // 
        btnClear.Anchor = AnchorStyles.Left;
        btnClear.Location = new Point(172, 0);
        btnClear.Margin = new Padding(0);
        btnClear.Name = "btnClear";
        btnClear.Size = new Size(120, 40);
        btnClear.TabIndex = 1;
        btnClear.Text = "Clear";
        btnClear.Click += btnClear_Click;
        // 
        // cardInfo
        // 
        cardInfo.BackColor = Theme.CardBackground;
        cardInfo.BorderColor = Theme.Border;
        cardInfo.BorderWidth = 1;
        cardInfo.Controls.Add(infoLayout);
        cardInfo.CornerRadius = 12;
        cardInfo.Dock = DockStyle.Fill;
        cardInfo.Location = new Point(672, 0);
        cardInfo.Margin = new Padding(0);
        cardInfo.Name = "cardInfo";
        cardInfo.Padding = new Padding(20);
        cardInfo.Size = new Size(378, 546);
        cardInfo.TabIndex = 1;
        // 
        // infoLayout
        // 
        infoLayout.BackColor = Theme.CardBackground;
        infoLayout.ColumnCount = 1;
        infoLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        infoLayout.Controls.Add(lblInfoTitle, 0, 0);
        infoLayout.Controls.Add(lblInfoBody, 0, 1);
        infoLayout.Controls.Add(lblInfoNote, 0, 2);
        infoLayout.Dock = DockStyle.Fill;
        infoLayout.Location = new Point(20, 20);
        infoLayout.Margin = new Padding(0);
        infoLayout.Name = "infoLayout";
        infoLayout.RowCount = 3;
        infoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        infoLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        infoLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        infoLayout.Size = new Size(338, 506);
        infoLayout.TabIndex = 0;
        // 
        // lblInfoTitle
        // 
        lblInfoTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblInfoTitle.AutoSize = true;
        lblInfoTitle.Font = Theme.SectionTitleFont;
        lblInfoTitle.ForeColor = Theme.Text;
        lblInfoTitle.Location = new Point(0, 0);
        lblInfoTitle.Margin = new Padding(0, 0, 0, 12);
        lblInfoTitle.Name = "lblInfoTitle";
        lblInfoTitle.Size = new Size(338, 30);
        lblInfoTitle.TabIndex = 0;
        lblInfoTitle.Text = "Before you book";
        lblInfoTitle.UseMnemonic = false;
        // 
        // lblInfoBody
        // 
        lblInfoBody.Anchor = AnchorStyles.Top | AnchorStyles.Left | AnchorStyles.Right;
        lblInfoBody.AutoSize = true;
        lblInfoBody.Font = Theme.BodyFont;
        lblInfoBody.ForeColor = Theme.MutedText;
        lblInfoBody.Location = new Point(0, 42);
        lblInfoBody.Margin = new Padding(0);
        lblInfoBody.MaximumSize = new Size(300, 0);
        lblInfoBody.Name = "lblInfoBody";
        lblInfoBody.Size = new Size(292, 133);
        lblInfoBody.TabIndex = 1;
        lblInfoBody.Text = "1. Select the pet and service for the visit.\r\n\r\n2. Choose a preferred date and time.\r\n\r\n3. Describe the reason so the clinic can prepare.\r\n\r\n4. Submit the request and wait for confirmation.";
        lblInfoBody.UseMnemonic = false;
        // 
        // lblInfoNote
        // 
        lblInfoNote.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        lblInfoNote.AutoSize = true;
        lblInfoNote.Font = Theme.CaptionFont;
        lblInfoNote.ForeColor = Theme.MutedText;
        lblInfoNote.Location = new Point(0, 487);
        lblInfoNote.Margin = new Padding(0);
        lblInfoNote.Name = "lblInfoNote";
        lblInfoNote.Size = new Size(268, 19);
        lblInfoNote.TabIndex = 2;
        lblInfoNote.Text = "Appointments are confirmed by clinic staff.";
        lblInfoNote.UseMnemonic = false;
        // 
        // BookAppointmentControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = Theme.BodyFont;
        Name = "BookAppointmentControl";
        Size = new Size(1050, 620);
        Load += BookAppointmentControl_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerTitle.ResumeLayout(false);
        headerTitle.PerformLayout();
        contentLayout.ResumeLayout(false);
        pnlForm.ResumeLayout(false);
        formLayout.ResumeLayout(false);
        formLayout.PerformLayout();
        pnlActions.ResumeLayout(false);
        cardInfo.ResumeLayout(false);
        infoLayout.ResumeLayout(false);
        infoLayout.PerformLayout();
        ResumeLayout(false);
    }
}
