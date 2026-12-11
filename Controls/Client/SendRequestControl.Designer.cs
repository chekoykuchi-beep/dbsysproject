namespace PawsAndPulseMedicalCare.Controls.Client;

partial class SendRequestControl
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
    private Label lblType;
    private ComboBox cmbType;
    private Label lblPet;
    private ComboBox cmbPet;
    private Label lblDetails;
    private TextBox txtDetails;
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
        lblType = new Label();
        cmbType = new ComboBox();
        lblPet = new Label();
        cmbPet = new ComboBox();
        lblDetails = new Label();
        txtDetails = new TextBox();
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
        lblTitle.Text = "Send Request";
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
        lblInfo.Text = "Request medical records, vaccination schedules, certificates, or other help.";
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
        formLayout.Controls.Add(lblType, 0, 0);
        formLayout.Controls.Add(cmbType, 0, 1);
        formLayout.Controls.Add(lblPet, 0, 2);
        formLayout.Controls.Add(cmbPet, 0, 3);
        formLayout.Controls.Add(lblDetails, 0, 4);
        formLayout.Controls.Add(txtDetails, 0, 5);
        formLayout.Controls.Add(pnlActions, 0, 6);
        formLayout.Dock = DockStyle.Fill;
        formLayout.Location = new Point(20, 20);
        formLayout.Margin = new Padding(0);
        formLayout.Name = "formLayout";
        formLayout.RowCount = 7;
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 50F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formLayout.Size = new Size(620, 506);
        formLayout.TabIndex = 0;
        // 
        // lblType
        // 
        lblType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblType.AutoSize = true;
        lblType.Font = Theme.FieldLabelFont;
        lblType.ForeColor = Theme.Text;
        lblType.Location = new Point(0, 0);
        lblType.Margin = new Padding(0, 0, 0, 6);
        lblType.Name = "lblType";
        lblType.Size = new Size(620, 17);
        lblType.TabIndex = 0;
        lblType.Text = "Request Type";
        lblType.UseMnemonic = false;
        // 
        // cmbType
        // 
        cmbType.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        cmbType.BackColor = Theme.CardBackground;
        cmbType.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbType.FlatStyle = FlatStyle.Flat;
        cmbType.Font = Theme.BodyFont;
        cmbType.ForeColor = Theme.Text;
        cmbType.Location = new Point(0, 23);
        cmbType.Margin = new Padding(0, 0, 0, 14);
        cmbType.Name = "cmbType";
        cmbType.Size = new Size(620, 25);
        cmbType.TabIndex = 1;
        // 
        // lblPet
        // 
        lblPet.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblPet.AutoSize = true;
        lblPet.Font = Theme.FieldLabelFont;
        lblPet.ForeColor = Theme.Text;
        lblPet.Location = new Point(0, 74);
        lblPet.Margin = new Padding(0, 0, 0, 6);
        lblPet.Name = "lblPet";
        lblPet.Size = new Size(620, 17);
        lblPet.TabIndex = 2;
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
        cmbPet.Location = new Point(0, 97);
        cmbPet.Margin = new Padding(0, 0, 0, 14);
        cmbPet.Name = "cmbPet";
        cmbPet.Size = new Size(620, 25);
        cmbPet.TabIndex = 3;
        // 
        // lblDetails
        // 
        lblDetails.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblDetails.AutoSize = true;
        lblDetails.Font = Theme.FieldLabelFont;
        lblDetails.ForeColor = Theme.Text;
        lblDetails.Location = new Point(0, 148);
        lblDetails.Margin = new Padding(0, 0, 0, 6);
        lblDetails.Name = "lblDetails";
        lblDetails.Size = new Size(620, 17);
        lblDetails.TabIndex = 4;
        lblDetails.Text = "Details";
        lblDetails.UseMnemonic = false;
        // 
        // txtDetails
        // 
        txtDetails.AcceptsReturn = true;
        txtDetails.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        txtDetails.BackColor = Theme.CardBackground;
        txtDetails.BorderStyle = BorderStyle.FixedSingle;
        txtDetails.Font = Theme.BodyFont;
        txtDetails.ForeColor = Theme.Text;
        txtDetails.Location = new Point(0, 171);
        txtDetails.Margin = new Padding(0, 0, 0, 14);
        txtDetails.Multiline = true;
        txtDetails.Name = "txtDetails";
        txtDetails.ScrollBars = ScrollBars.Vertical;
        txtDetails.Size = new Size(620, 271);
        txtDetails.TabIndex = 5;
        // 
        // pnlActions
        // 
        pnlActions.Anchor = AnchorStyles.Left;
        pnlActions.ColumnCount = 2;
        pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 172F));
        pnlActions.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 132F));
        pnlActions.Controls.Add(btnSubmit, 0, 0);
        pnlActions.Controls.Add(btnClear, 1, 0);
        pnlActions.Location = new Point(0, 456);
        pnlActions.Margin = new Padding(0);
        pnlActions.Name = "pnlActions";
        pnlActions.RowCount = 1;
        pnlActions.RowStyles.Add(new RowStyle(SizeType.Absolute, 40F));
        pnlActions.Size = new Size(304, 40);
        pnlActions.TabIndex = 6;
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
        lblInfoTitle.Text = "How it works";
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
        lblInfoBody.Size = new Size(298, 152);
        lblInfoBody.TabIndex = 1;
        lblInfoBody.Text = "1. Choose the request type and the pet it relates to.\r\n\r\n2. Add clear details so the clinic can help quickly.\r\n\r\n3. Submit the request and track its status in My Requests.\r\n\r\nRequests are reviewed by clinic staff and may take time to complete.";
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
        lblInfoNote.Size = new Size(278, 19);
        lblInfoNote.TabIndex = 2;
        lblInfoNote.Text = "New requests start with a Pending status.";
        lblInfoNote.UseMnemonic = false;
        // 
        // SendRequestControl
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = Theme.BodyFont;
        Name = "SendRequestControl";
        Size = new Size(1050, 620);
        Load += SendRequestControl_Load;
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
