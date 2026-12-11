using PawsAndPulseMedicalCare.Controls;

namespace PawsAndPulseMedicalCare.Forms;

partial class RegisterForm
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private Panel pnlCover;
    private CoverPictureBox picCover;
    private TableLayoutPanel coverLayout;
    private BrandMark brandMarkCover;
    private Label lblCoverTitle;
    private Label lblCoverSubtitle;
    private Panel pnlRight;
    private TableLayoutPanel registerCenter;
    private RoundedPanel pnlForm;
    private TableLayoutPanel formGrid;
    private Label lblTitle;
    private Label lblSubtitle;
    private FormField fieldFirstName;
    private TextBox txtFirstName;
    private FormField fieldLastName;
    private TextBox txtLastName;
    private FormField fieldPhone;
    private TextBox txtPhone;
    private FormField fieldAddress;
    private TextBox txtAddress;
    private FormField fieldEmail;
    private TextBox txtEmail;
    private FormField fieldPassword;
    private TableLayoutPanel passwordRow;
    private TextBox txtPassword;
    private Button btnTogglePassword;
    private FormField fieldConfirmPassword;
    private TableLayoutPanel confirmRow;
    private TextBox txtConfirmPassword;
    private Button btnToggleConfirmPassword;
    private Label lblStatus;
    private PrimaryButton btnRegister;
    private LinkLabel lnkBackToLogin;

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
        pnlCover = new Panel();
        picCover = new CoverPictureBox();
        coverLayout = new TableLayoutPanel();
        brandMarkCover = new BrandMark();
        lblCoverTitle = new Label();
        lblCoverSubtitle = new Label();
        pnlRight = new Panel();
        registerCenter = new TableLayoutPanel();
        pnlForm = new RoundedPanel();
        formGrid = new TableLayoutPanel();
        lblTitle = new Label();
        lblSubtitle = new Label();
        fieldFirstName = new FormField();
        txtFirstName = new TextBox();
        fieldLastName = new FormField();
        txtLastName = new TextBox();
        fieldPhone = new FormField();
        txtPhone = new TextBox();
        fieldAddress = new FormField();
        txtAddress = new TextBox();
        fieldEmail = new FormField();
        txtEmail = new TextBox();
        fieldPassword = new FormField();
        passwordRow = new TableLayoutPanel();
        txtPassword = new TextBox();
        btnTogglePassword = new Button();
        fieldConfirmPassword = new FormField();
        confirmRow = new TableLayoutPanel();
        txtConfirmPassword = new TextBox();
        btnToggleConfirmPassword = new Button();
        lblStatus = new Label();
        btnRegister = new PrimaryButton();
        lnkBackToLogin = new LinkLabel();
        rootLayout.SuspendLayout();
        pnlCover.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
        coverLayout.SuspendLayout();
        pnlRight.SuspendLayout();
        registerCenter.SuspendLayout();
        pnlForm.SuspendLayout();
        formGrid.SuspendLayout();
        passwordRow.SuspendLayout();
        confirmRow.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rootLayout.Controls.Add(pnlCover, 0, 0);
        rootLayout.Controls.Add(pnlRight, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(0);
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1040, 720);
        rootLayout.TabIndex = 0;
        // 
        // pnlCover
        // 
        pnlCover.BackColor = Theme.PrimaryDeep;
        pnlCover.Controls.Add(picCover);
        pnlCover.Dock = DockStyle.Fill;
        pnlCover.Location = new Point(0, 0);
        pnlCover.Margin = new Padding(0);
        pnlCover.Name = "pnlCover";
        pnlCover.Size = new Size(520, 720);
        pnlCover.TabIndex = 0;
        // 
        // picCover
        // 
        picCover.BackColor = Theme.PrimaryDeep;
        picCover.Controls.Add(coverLayout);
        picCover.Dock = DockStyle.Fill;
        picCover.Location = new Point(0, 0);
        picCover.Margin = new Padding(0);
        picCover.Name = "picCover";
        picCover.OverlayColor = Color.FromArgb(165, 11, 79, 74);
        picCover.Size = new Size(520, 720);
        picCover.SizeMode = PictureBoxSizeMode.Zoom;
        picCover.TabIndex = 0;
        picCover.TabStop = false;
        // 
        // coverLayout
        // 
        coverLayout.BackColor = Color.Transparent;
        coverLayout.ColumnCount = 1;
        coverLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        coverLayout.Controls.Add(brandMarkCover, 0, 1);
        coverLayout.Controls.Add(lblCoverTitle, 0, 2);
        coverLayout.Controls.Add(lblCoverSubtitle, 0, 3);
        coverLayout.Dock = DockStyle.Fill;
        coverLayout.Location = new Point(0, 0);
        coverLayout.Margin = new Padding(0);
        coverLayout.Name = "coverLayout";
        coverLayout.Padding = new Padding(40, 32, 40, 40);
        coverLayout.RowCount = 4;
        coverLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        coverLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        coverLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        coverLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        coverLayout.Size = new Size(520, 720);
        coverLayout.TabIndex = 0;
        // 
        // brandMarkCover
        // 
        brandMarkCover.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        brandMarkCover.BackColor = Color.Transparent;
        brandMarkCover.CornerRadius = 18;
        brandMarkCover.GlyphColor = Theme.PrimaryDeep;
        brandMarkCover.Location = new Point(40, 442);
        brandMarkCover.Margin = new Padding(0, 0, 0, 16);
        brandMarkCover.MarkColor = Color.FromArgb(245, 255, 255, 255);
        brandMarkCover.MinimumSize = new Size(32, 32);
        brandMarkCover.Name = "brandMarkCover";
        brandMarkCover.Size = new Size(64, 64);
        brandMarkCover.TabIndex = 0;
        // 
        // lblCoverTitle
        // 
        lblCoverTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblCoverTitle.AutoSize = true;
        lblCoverTitle.Font = new Font("Segoe UI", 30F, FontStyle.Bold);
        lblCoverTitle.ForeColor = Color.White;
        lblCoverTitle.Location = new Point(40, 522);
        lblCoverTitle.Margin = new Padding(0);
        lblCoverTitle.MaximumSize = new Size(430, 0);
        lblCoverTitle.Name = "lblCoverTitle";
        lblCoverTitle.Size = new Size(440, 108);
        lblCoverTitle.TabIndex = 1;
        lblCoverTitle.Text = "Paws & Pulse\r\nMedical Care";
        lblCoverTitle.UseMnemonic = false;
        // 
        // lblCoverSubtitle
        // 
        lblCoverSubtitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblCoverSubtitle.AutoSize = true;
        lblCoverSubtitle.Font = new Font("Segoe UI", 12F);
        lblCoverSubtitle.ForeColor = Color.WhiteSmoke;
        lblCoverSubtitle.Location = new Point(40, 642);
        lblCoverSubtitle.Margin = new Padding(0, 12, 0, 0);
        lblCoverSubtitle.MaximumSize = new Size(430, 0);
        lblCoverSubtitle.Name = "lblCoverSubtitle";
        lblCoverSubtitle.Size = new Size(423, 42);
        lblCoverSubtitle.TabIndex = 2;
        lblCoverSubtitle.Text = "Create your client account to book appointments and send requests.";
        lblCoverSubtitle.UseMnemonic = false;
        // 
        // pnlRight
        // 
        pnlRight.BackColor = Theme.PageBackground;
        pnlRight.Controls.Add(registerCenter);
        pnlRight.Dock = DockStyle.Fill;
        pnlRight.Location = new Point(520, 0);
        pnlRight.Margin = new Padding(0);
        pnlRight.Name = "pnlRight";
        pnlRight.Padding = new Padding(24);
        pnlRight.Size = new Size(520, 720);
        pnlRight.TabIndex = 1;
        // 
        // registerCenter
        // 
        registerCenter.BackColor = Color.Transparent;
        registerCenter.ColumnCount = 3;
        registerCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        registerCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 440F));
        registerCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        registerCenter.Controls.Add(pnlForm, 1, 1);
        registerCenter.Dock = DockStyle.Fill;
        registerCenter.Location = new Point(24, 24);
        registerCenter.Margin = new Padding(0);
        registerCenter.Name = "registerCenter";
        registerCenter.RowCount = 3;
        registerCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        registerCenter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        registerCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        registerCenter.Size = new Size(472, 672);
        registerCenter.TabIndex = 0;
        // 
        // pnlForm
        // 
        pnlForm.Anchor = AnchorStyles.None;
        pnlForm.AutoSize = true;
        pnlForm.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlForm.BackColor = Theme.CardBackground;
        pnlForm.BorderColor = Theme.Border;
        pnlForm.BorderWidth = 1;
        pnlForm.Controls.Add(formGrid);
        pnlForm.CornerRadius = 16;
        pnlForm.Location = new Point(12, 50);
        pnlForm.Margin = new Padding(0);
        pnlForm.MaximumSize = new Size(460, 0);
        pnlForm.MinimumSize = new Size(420, 0);
        pnlForm.Name = "pnlForm";
        pnlForm.Padding = new Padding(28);
        pnlForm.Size = new Size(440, 564);
        pnlForm.TabIndex = 0;
        // 
        // formGrid
        // 
        formGrid.AutoSize = true;
        formGrid.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        formGrid.BackColor = Color.Transparent;
        formGrid.ColumnCount = 2;
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formGrid.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        formGrid.Controls.Add(lblTitle, 0, 0);
        formGrid.Controls.Add(lblSubtitle, 0, 1);
        formGrid.Controls.Add(fieldFirstName, 0, 2);
        formGrid.Controls.Add(fieldLastName, 1, 2);
        formGrid.Controls.Add(fieldPhone, 0, 3);
        formGrid.Controls.Add(fieldAddress, 1, 3);
        formGrid.Controls.Add(fieldEmail, 0, 4);
        formGrid.Controls.Add(fieldPassword, 0, 5);
        formGrid.Controls.Add(fieldConfirmPassword, 1, 5);
        formGrid.Controls.Add(lblStatus, 0, 6);
        formGrid.Controls.Add(btnRegister, 0, 7);
        formGrid.Controls.Add(lnkBackToLogin, 0, 8);
        formGrid.Dock = DockStyle.Fill;
        formGrid.Location = new Point(28, 28);
        formGrid.Margin = new Padding(0);
        formGrid.Name = "formGrid";
        formGrid.RowCount = 9;
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        formGrid.SetColumnSpan(lblTitle, 2);
        formGrid.SetColumnSpan(lblSubtitle, 2);
        formGrid.SetColumnSpan(fieldEmail, 2);
        formGrid.SetColumnSpan(lblStatus, 2);
        formGrid.SetColumnSpan(btnRegister, 2);
        formGrid.SetColumnSpan(lnkBackToLogin, 2);
        formGrid.Size = new Size(384, 508);
        formGrid.TabIndex = 0;
        // 
        // lblTitle
        // 
        lblTitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblTitle.ForeColor = Theme.Text;
        lblTitle.Location = new Point(0, 0);
        lblTitle.Margin = new Padding(0, 0, 0, 4);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(384, 41);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Create your account";
        lblTitle.UseMnemonic = false;
        // 
        // lblSubtitle
        // 
        lblSubtitle.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblSubtitle.AutoSize = true;
        lblSubtitle.Font = new Font("Segoe UI", 10F);
        lblSubtitle.ForeColor = Theme.MutedText;
        lblSubtitle.Location = new Point(0, 45);
        lblSubtitle.Margin = new Padding(0, 0, 0, 18);
        lblSubtitle.MaximumSize = new Size(384, 0);
        lblSubtitle.Name = "lblSubtitle";
        lblSubtitle.Size = new Size(335, 19);
        lblSubtitle.TabIndex = 1;
        lblSubtitle.Text = "Register as a client to book visits and send requests.";
        lblSubtitle.UseMnemonic = false;
        // 
        // fieldFirstName
        // 
        fieldFirstName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldFirstName.AutoSize = true;
        fieldFirstName.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldFirstName.BackColor = Color.Transparent;
        fieldFirstName.Field = txtFirstName;
        fieldFirstName.HelperText = "";
        fieldFirstName.LabelText = "First name";
        fieldFirstName.Location = new Point(0, 82);
        fieldFirstName.Margin = new Padding(0, 0, 8, 10);
        fieldFirstName.Name = "fieldFirstName";
        fieldFirstName.Size = new Size(184, 63);
        fieldFirstName.TabIndex = 2;
        // 
        // txtFirstName
        // 
        txtFirstName.BackColor = Theme.CardBackground;
        txtFirstName.BorderStyle = BorderStyle.None;
        txtFirstName.Dock = DockStyle.Fill;
        txtFirstName.Font = new Font("Segoe UI", 10F);
        txtFirstName.ForeColor = Theme.Text;
        txtFirstName.Location = new Point(12, 8);
        txtFirstName.Name = "txtFirstName";
        txtFirstName.PlaceholderText = "First name";
        txtFirstName.Size = new Size(160, 18);
        txtFirstName.TabIndex = 0;
        // 
        // fieldLastName
        // 
        fieldLastName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldLastName.AutoSize = true;
        fieldLastName.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldLastName.BackColor = Color.Transparent;
        fieldLastName.Field = txtLastName;
        fieldLastName.HelperText = "";
        fieldLastName.LabelText = "Last name";
        fieldLastName.Location = new Point(200, 82);
        fieldLastName.Margin = new Padding(8, 0, 0, 10);
        fieldLastName.Name = "fieldLastName";
        fieldLastName.Size = new Size(184, 63);
        fieldLastName.TabIndex = 3;
        // 
        // txtLastName
        // 
        txtLastName.BackColor = Theme.CardBackground;
        txtLastName.BorderStyle = BorderStyle.None;
        txtLastName.Dock = DockStyle.Fill;
        txtLastName.Font = new Font("Segoe UI", 10F);
        txtLastName.ForeColor = Theme.Text;
        txtLastName.Location = new Point(12, 8);
        txtLastName.Name = "txtLastName";
        txtLastName.PlaceholderText = "Last name";
        txtLastName.Size = new Size(160, 18);
        txtLastName.TabIndex = 0;
        // 
        // fieldPhone
        // 
        fieldPhone.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldPhone.AutoSize = true;
        fieldPhone.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldPhone.BackColor = Color.Transparent;
        fieldPhone.Field = txtPhone;
        fieldPhone.HelperText = "";
        fieldPhone.LabelText = "Phone";
        fieldPhone.Location = new Point(0, 155);
        fieldPhone.Margin = new Padding(0, 0, 8, 10);
        fieldPhone.Name = "fieldPhone";
        fieldPhone.Size = new Size(184, 63);
        fieldPhone.TabIndex = 4;
        // 
        // txtPhone
        // 
        txtPhone.BackColor = Theme.CardBackground;
        txtPhone.BorderStyle = BorderStyle.None;
        txtPhone.Dock = DockStyle.Fill;
        txtPhone.Font = new Font("Segoe UI", 10F);
        txtPhone.ForeColor = Theme.Text;
        txtPhone.Location = new Point(12, 8);
        txtPhone.Name = "txtPhone";
        txtPhone.PlaceholderText = "Phone number";
        txtPhone.Size = new Size(160, 18);
        txtPhone.TabIndex = 0;
        // 
        // fieldAddress
        // 
        fieldAddress.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldAddress.AutoSize = true;
        fieldAddress.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldAddress.BackColor = Color.Transparent;
        fieldAddress.Field = txtAddress;
        fieldAddress.HelperText = "";
        fieldAddress.LabelText = "Address";
        fieldAddress.Location = new Point(200, 155);
        fieldAddress.Margin = new Padding(8, 0, 0, 10);
        fieldAddress.Name = "fieldAddress";
        fieldAddress.Size = new Size(184, 63);
        fieldAddress.TabIndex = 5;
        // 
        // txtAddress
        // 
        txtAddress.BackColor = Theme.CardBackground;
        txtAddress.BorderStyle = BorderStyle.None;
        txtAddress.Dock = DockStyle.Fill;
        txtAddress.Font = new Font("Segoe UI", 10F);
        txtAddress.ForeColor = Theme.Text;
        txtAddress.Location = new Point(12, 8);
        txtAddress.Name = "txtAddress";
        txtAddress.PlaceholderText = "Street, city, postal code";
        txtAddress.Size = new Size(160, 18);
        txtAddress.TabIndex = 0;
        // 
        // fieldEmail
        // 
        fieldEmail.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldEmail.AutoSize = true;
        fieldEmail.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldEmail.BackColor = Color.Transparent;
        fieldEmail.Field = txtEmail;
        fieldEmail.HelperText = "";
        fieldEmail.LabelText = "Email";
        fieldEmail.Location = new Point(0, 228);
        fieldEmail.Margin = new Padding(0, 0, 0, 10);
        fieldEmail.Name = "fieldEmail";
        fieldEmail.Size = new Size(384, 63);
        fieldEmail.TabIndex = 6;
        // 
        // txtEmail
        // 
        txtEmail.BackColor = Theme.CardBackground;
        txtEmail.BorderStyle = BorderStyle.None;
        txtEmail.Dock = DockStyle.Fill;
        txtEmail.Font = new Font("Segoe UI", 10F);
        txtEmail.ForeColor = Theme.Text;
        txtEmail.Location = new Point(12, 8);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "name@example.com";
        txtEmail.Size = new Size(360, 18);
        txtEmail.TabIndex = 0;
        // 
        // fieldPassword
        // 
        fieldPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldPassword.AutoSize = true;
        fieldPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldPassword.BackColor = Color.Transparent;
        fieldPassword.Field = passwordRow;
        fieldPassword.HelperText = "Use at least 8 characters.";
        fieldPassword.LabelText = "Password";
        fieldPassword.Location = new Point(0, 301);
        fieldPassword.Margin = new Padding(0, 0, 8, 10);
        fieldPassword.Name = "fieldPassword";
        fieldPassword.Size = new Size(184, 63);
        fieldPassword.TabIndex = 7;
        // 
        // passwordRow
        // 
        passwordRow.BackColor = Theme.CardBackground;
        passwordRow.ColumnCount = 2;
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        passwordRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        passwordRow.Controls.Add(txtPassword, 0, 0);
        passwordRow.Controls.Add(btnTogglePassword, 1, 0);
        passwordRow.Dock = DockStyle.Fill;
        passwordRow.Location = new Point(12, 8);
        passwordRow.Margin = new Padding(0);
        passwordRow.Name = "passwordRow";
        passwordRow.RowCount = 1;
        passwordRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        passwordRow.Size = new Size(160, 26);
        passwordRow.TabIndex = 0;
        // 
        // txtPassword
        // 
        txtPassword.BackColor = Theme.CardBackground;
        txtPassword.BorderStyle = BorderStyle.None;
        txtPassword.Dock = DockStyle.Fill;
        txtPassword.Font = new Font("Segoe UI", 10F);
        txtPassword.ForeColor = Theme.Text;
        txtPassword.Location = new Point(0, 4);
        txtPassword.Name = "txtPassword";
        txtPassword.PlaceholderText = "Create a password";
        txtPassword.Size = new Size(126, 18);
        txtPassword.TabIndex = 0;
        txtPassword.UseSystemPasswordChar = true;
        // 
        // btnTogglePassword
        // 
        btnTogglePassword.AccessibleName = "Show or hide password";
        btnTogglePassword.BackColor = Theme.CardBackground;
        btnTogglePassword.Cursor = Cursors.Hand;
        btnTogglePassword.Dock = DockStyle.Fill;
        btnTogglePassword.FlatAppearance.BorderSize = 0;
        btnTogglePassword.FlatStyle = FlatStyle.Flat;
        btnTogglePassword.Font = new Font("Segoe MDL2 Assets", 11F);
        btnTogglePassword.ForeColor = Theme.MutedText;
        btnTogglePassword.Location = new Point(126, 0);
        btnTogglePassword.Margin = new Padding(0);
        btnTogglePassword.Name = "btnTogglePassword";
        btnTogglePassword.Size = new Size(34, 26);
        btnTogglePassword.TabIndex = 1;
        btnTogglePassword.TabStop = false;
        btnTogglePassword.Text = "\uE890";
        btnTogglePassword.UseMnemonic = false;
        btnTogglePassword.UseVisualStyleBackColor = false;
        btnTogglePassword.Click += btnTogglePassword_Click;
        // 
        // fieldConfirmPassword
        // 
        fieldConfirmPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldConfirmPassword.AutoSize = true;
        fieldConfirmPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldConfirmPassword.BackColor = Color.Transparent;
        fieldConfirmPassword.Field = confirmRow;
        fieldConfirmPassword.HelperText = "Re-enter your password.";
        fieldConfirmPassword.LabelText = "Confirm password";
        fieldConfirmPassword.Location = new Point(200, 301);
        fieldConfirmPassword.Margin = new Padding(8, 0, 0, 10);
        fieldConfirmPassword.Name = "fieldConfirmPassword";
        fieldConfirmPassword.Size = new Size(184, 63);
        fieldConfirmPassword.TabIndex = 8;
        // 
        // confirmRow
        // 
        confirmRow.BackColor = Theme.CardBackground;
        confirmRow.ColumnCount = 2;
        confirmRow.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        confirmRow.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 34F));
        confirmRow.Controls.Add(txtConfirmPassword, 0, 0);
        confirmRow.Controls.Add(btnToggleConfirmPassword, 1, 0);
        confirmRow.Dock = DockStyle.Fill;
        confirmRow.Location = new Point(12, 8);
        confirmRow.Margin = new Padding(0);
        confirmRow.Name = "confirmRow";
        confirmRow.RowCount = 1;
        confirmRow.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        confirmRow.Size = new Size(160, 26);
        confirmRow.TabIndex = 0;
        // 
        // txtConfirmPassword
        // 
        txtConfirmPassword.BackColor = Theme.CardBackground;
        txtConfirmPassword.BorderStyle = BorderStyle.None;
        txtConfirmPassword.Dock = DockStyle.Fill;
        txtConfirmPassword.Font = new Font("Segoe UI", 10F);
        txtConfirmPassword.ForeColor = Theme.Text;
        txtConfirmPassword.Location = new Point(0, 4);
        txtConfirmPassword.Name = "txtConfirmPassword";
        txtConfirmPassword.PlaceholderText = "Re-enter password";
        txtConfirmPassword.Size = new Size(126, 18);
        txtConfirmPassword.TabIndex = 0;
        txtConfirmPassword.UseSystemPasswordChar = true;
        // 
        // btnToggleConfirmPassword
        // 
        btnToggleConfirmPassword.AccessibleName = "Show or hide confirmation password";
        btnToggleConfirmPassword.BackColor = Theme.CardBackground;
        btnToggleConfirmPassword.Cursor = Cursors.Hand;
        btnToggleConfirmPassword.Dock = DockStyle.Fill;
        btnToggleConfirmPassword.FlatAppearance.BorderSize = 0;
        btnToggleConfirmPassword.FlatStyle = FlatStyle.Flat;
        btnToggleConfirmPassword.Font = new Font("Segoe MDL2 Assets", 11F);
        btnToggleConfirmPassword.ForeColor = Theme.MutedText;
        btnToggleConfirmPassword.Location = new Point(126, 0);
        btnToggleConfirmPassword.Margin = new Padding(0);
        btnToggleConfirmPassword.Name = "btnToggleConfirmPassword";
        btnToggleConfirmPassword.Size = new Size(34, 26);
        btnToggleConfirmPassword.TabIndex = 1;
        btnToggleConfirmPassword.TabStop = false;
        btnToggleConfirmPassword.Text = "\uE890";
        btnToggleConfirmPassword.UseMnemonic = false;
        btnToggleConfirmPassword.UseVisualStyleBackColor = false;
        btnToggleConfirmPassword.Click += btnToggleConfirmPassword_Click;
        // 
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = false;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Theme.MutedText;
        lblStatus.Location = new Point(0, 374);
        lblStatus.Margin = new Padding(0, 0, 0, 8);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(384, 20);
        lblStatus.TabIndex = 9;
        lblStatus.Text = "";
        lblStatus.UseMnemonic = false;
        // 
        // btnRegister
        // 
        btnRegister.BackColor = Color.Transparent;
        btnRegister.BorderColor = Color.Transparent;
        btnRegister.BorderWidth = 0;
        btnRegister.CornerRadius = 8;
        btnRegister.Cursor = Cursors.Hand;
        btnRegister.DisabledBackColor = Color.FromArgb(203, 213, 225);
        btnRegister.DisabledForeColor = Color.White;
        btnRegister.Dock = DockStyle.Fill;
        btnRegister.FlatAppearance.BorderSize = 0;
        btnRegister.FlatStyle = FlatStyle.Flat;
        btnRegister.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnRegister.ForeColor = Color.White;
        btnRegister.HoverBackColor = Theme.PrimaryDark;
        btnRegister.Location = new Point(0, 402);
        btnRegister.Margin = new Padding(0, 0, 0, 12);
        btnRegister.MinimumSize = new Size(0, 44);
        btnRegister.Name = "btnRegister";
        btnRegister.NormalBackColor = Theme.Primary;
        btnRegister.PressedBackColor = Theme.PrimaryDeep;
        btnRegister.Size = new Size(384, 44);
        btnRegister.TabIndex = 10;
        btnRegister.Text = "Create account";
        btnRegister.UseMnemonic = false;
        btnRegister.Click += btnRegister_Click;
        // 
        // lnkBackToLogin
        // 
        lnkBackToLogin.ActiveLinkColor = Theme.PrimaryDeep;
        lnkBackToLogin.Anchor = AnchorStyles.None;
        lnkBackToLogin.AutoSize = true;
        lnkBackToLogin.Font = new Font("Segoe UI", 10F);
        lnkBackToLogin.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkBackToLogin.LinkColor = Theme.Primary;
        lnkBackToLogin.Location = new Point(135, 458);
        lnkBackToLogin.Margin = new Padding(0);
        lnkBackToLogin.Name = "lnkBackToLogin";
        lnkBackToLogin.Size = new Size(114, 19);
        lnkBackToLogin.TabIndex = 11;
        lnkBackToLogin.TabStop = true;
        lnkBackToLogin.Text = "Back to login";
        lnkBackToLogin.UseMnemonic = false;
        lnkBackToLogin.VisitedLinkColor = Theme.Primary;
        lnkBackToLogin.LinkClicked += lnkBackToLogin_LinkClicked;
        // 
        // RegisterForm
        // 
        AcceptButton = btnRegister;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        ClientSize = new Size(1040, 720);
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.Sizable;
        KeyPreview = true;
        MaximizeBox = false;
        MinimumSize = new Size(1000, 700);
        Name = "RegisterForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Paws & Pulse Medical Care - Create Account";
        KeyDown += RegisterForm_KeyDown;
        Load += RegisterForm_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        pnlCover.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
        coverLayout.ResumeLayout(false);
        coverLayout.PerformLayout();
        pnlRight.ResumeLayout(false);
        registerCenter.ResumeLayout(false);
        registerCenter.PerformLayout();
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        formGrid.ResumeLayout(false);
        formGrid.PerformLayout();
        passwordRow.ResumeLayout(false);
        passwordRow.PerformLayout();
        confirmRow.ResumeLayout(false);
        confirmRow.PerformLayout();
        ResumeLayout(false);
    }
}
