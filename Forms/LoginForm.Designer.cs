using PawsAndPulseMedicalCare.Controls;

namespace PawsAndPulseMedicalCare.Forms;

partial class LoginForm
{
    private System.ComponentModel.IContainer components = null;
    private TableLayoutPanel rootLayout;
    private Panel pnlCover;
    private CoverPictureBox picCover;
    private TableLayoutPanel coverLayout;
    private BrandMark brandMarkCover;
    private Label lblCoverTitle;
    private Label lblCoverSubtitle;
    private Panel pnlLogin;
    private TableLayoutPanel loginCenter;
    private RoundedPanel pnlLoginCard;
    private TableLayoutPanel cardLayout;
    private BrandMark brandMarkCard;
    private Label lblAppName;
    private Label lblWelcome;
    private FormField fieldEmail;
    private TextBox txtEmail;
    private FormField fieldPassword;
    private TableLayoutPanel passwordRow;
    private TextBox txtPassword;
    private Button btnTogglePassword;
    private Label lblStatus;
    private PrimaryButton btnLogin;
    private LinkLabel lnkCreateAccount;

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
        pnlLogin = new Panel();
        loginCenter = new TableLayoutPanel();
        pnlLoginCard = new RoundedPanel();
        cardLayout = new TableLayoutPanel();
        brandMarkCard = new BrandMark();
        lblAppName = new Label();
        lblWelcome = new Label();
        fieldEmail = new FormField();
        txtEmail = new TextBox();
        fieldPassword = new FormField();
        passwordRow = new TableLayoutPanel();
        txtPassword = new TextBox();
        btnTogglePassword = new Button();
        lblStatus = new Label();
        btnLogin = new PrimaryButton();
        lnkCreateAccount = new LinkLabel();
        rootLayout.SuspendLayout();
        pnlCover.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picCover).BeginInit();
        coverLayout.SuspendLayout();
        pnlLogin.SuspendLayout();
        loginCenter.SuspendLayout();
        pnlLoginCard.SuspendLayout();
        cardLayout.SuspendLayout();
        passwordRow.SuspendLayout();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        rootLayout.Controls.Add(pnlCover, 0, 0);
        rootLayout.Controls.Add(pnlLogin, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.Padding = new Padding(0);
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1040, 680);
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
        pnlCover.Size = new Size(520, 680);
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
        picCover.Size = new Size(520, 680);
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
        coverLayout.Size = new Size(520, 680);
        coverLayout.TabIndex = 0;
        // 
        // brandMarkCover
        // 
        brandMarkCover.Anchor = AnchorStyles.Left | AnchorStyles.Bottom;
        brandMarkCover.BackColor = Color.Transparent;
        brandMarkCover.CornerRadius = 18;
        brandMarkCover.GlyphColor = Theme.PrimaryDeep;
        brandMarkCover.Location = new Point(40, 402);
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
        lblCoverTitle.Location = new Point(40, 482);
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
        lblCoverSubtitle.Location = new Point(40, 602);
        lblCoverSubtitle.Margin = new Padding(0, 12, 0, 0);
        lblCoverSubtitle.MaximumSize = new Size(430, 0);
        lblCoverSubtitle.Name = "lblCoverSubtitle";
        lblCoverSubtitle.Size = new Size(402, 21);
        lblCoverSubtitle.TabIndex = 2;
        lblCoverSubtitle.Text = "Compassionate care, organized records, healthier pets.";
        lblCoverSubtitle.UseMnemonic = false;
        // 
        // pnlLogin
        // 
        pnlLogin.BackColor = Theme.PageBackground;
        pnlLogin.Controls.Add(loginCenter);
        pnlLogin.Dock = DockStyle.Fill;
        pnlLogin.Location = new Point(520, 0);
        pnlLogin.Margin = new Padding(0);
        pnlLogin.Name = "pnlLogin";
        pnlLogin.Padding = new Padding(32);
        pnlLogin.Size = new Size(520, 680);
        pnlLogin.TabIndex = 1;
        // 
        // loginCenter
        // 
        loginCenter.BackColor = Color.Transparent;
        loginCenter.ColumnCount = 3;
        loginCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        loginCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 400F));
        loginCenter.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        loginCenter.Controls.Add(pnlLoginCard, 1, 1);
        loginCenter.Dock = DockStyle.Fill;
        loginCenter.Location = new Point(32, 32);
        loginCenter.Margin = new Padding(0);
        loginCenter.Name = "loginCenter";
        loginCenter.RowCount = 3;
        loginCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        loginCenter.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        loginCenter.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        loginCenter.Size = new Size(456, 616);
        loginCenter.TabIndex = 0;
        // 
        // pnlLoginCard
        // 
        pnlLoginCard.Anchor = AnchorStyles.None;
        pnlLoginCard.AutoSize = true;
        pnlLoginCard.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        pnlLoginCard.BackColor = Theme.CardBackground;
        pnlLoginCard.BorderColor = Theme.Border;
        pnlLoginCard.BorderWidth = 1;
        pnlLoginCard.Controls.Add(cardLayout);
        pnlLoginCard.CornerRadius = 16;
        pnlLoginCard.Location = new Point(38, 100);
        pnlLoginCard.Margin = new Padding(0);
        pnlLoginCard.MaximumSize = new Size(420, 0);
        pnlLoginCard.MinimumSize = new Size(380, 0);
        pnlLoginCard.Name = "pnlLoginCard";
        pnlLoginCard.Padding = new Padding(32);
        pnlLoginCard.Size = new Size(380, 416);
        pnlLoginCard.TabIndex = 0;
        // 
        // cardLayout
        // 
        cardLayout.AutoSize = true;
        cardLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        cardLayout.BackColor = Color.Transparent;
        cardLayout.ColumnCount = 1;
        cardLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        cardLayout.Controls.Add(brandMarkCard, 0, 0);
        cardLayout.Controls.Add(lblAppName, 0, 1);
        cardLayout.Controls.Add(lblWelcome, 0, 2);
        cardLayout.Controls.Add(fieldEmail, 0, 3);
        cardLayout.Controls.Add(fieldPassword, 0, 4);
        cardLayout.Controls.Add(lblStatus, 0, 5);
        cardLayout.Controls.Add(btnLogin, 0, 6);
        cardLayout.Controls.Add(lnkCreateAccount, 0, 7);
        cardLayout.Dock = DockStyle.Fill;
        cardLayout.Location = new Point(32, 32);
        cardLayout.Margin = new Padding(0);
        cardLayout.Name = "cardLayout";
        cardLayout.RowCount = 8;
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        cardLayout.Size = new Size(316, 352);
        cardLayout.TabIndex = 0;
        // 
        // brandMarkCard
        // 
        brandMarkCard.Anchor = AnchorStyles.None;
        brandMarkCard.BackColor = Color.Transparent;
        brandMarkCard.CornerRadius = 16;
        brandMarkCard.GlyphColor = Color.White;
        brandMarkCard.Location = new Point(130, 0);
        brandMarkCard.Margin = new Padding(0, 0, 0, 16);
        brandMarkCard.MarkColor = Theme.Primary;
        brandMarkCard.MinimumSize = new Size(32, 32);
        brandMarkCard.Name = "brandMarkCard";
        brandMarkCard.Size = new Size(56, 56);
        brandMarkCard.TabIndex = 0;
        // 
        // lblAppName
        // 
        lblAppName.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblAppName.AutoSize = true;
        lblAppName.Font = new Font("Segoe UI", 22F, FontStyle.Bold);
        lblAppName.ForeColor = Theme.Text;
        lblAppName.Location = new Point(0, 72);
        lblAppName.Margin = new Padding(0, 0, 0, 6);
        lblAppName.Name = "lblAppName";
        lblAppName.Size = new Size(316, 41);
        lblAppName.TabIndex = 1;
        lblAppName.Text = "Welcome back";
        lblAppName.UseMnemonic = false;
        // 
        // lblWelcome
        // 
        lblWelcome.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblWelcome.AutoSize = true;
        lblWelcome.Font = new Font("Segoe UI", 10F);
        lblWelcome.ForeColor = Theme.MutedText;
        lblWelcome.Location = new Point(0, 119);
        lblWelcome.Margin = new Padding(0, 0, 0, 20);
        lblWelcome.MaximumSize = new Size(340, 0);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(247, 19);
        lblWelcome.TabIndex = 2;
        lblWelcome.Text = "Sign in to manage your pets' care.";
        lblWelcome.UseMnemonic = false;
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
        fieldEmail.Location = new Point(0, 158);
        fieldEmail.Margin = new Padding(0, 0, 0, 6);
        fieldEmail.Name = "fieldEmail";
        fieldEmail.Size = new Size(316, 63);
        fieldEmail.TabIndex = 3;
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
        txtEmail.Size = new Size(292, 18);
        txtEmail.TabIndex = 0;
        // 
        // fieldPassword
        // 
        fieldPassword.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        fieldPassword.AutoSize = true;
        fieldPassword.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        fieldPassword.BackColor = Color.Transparent;
        fieldPassword.Field = passwordRow;
        fieldPassword.HelperText = "";
        fieldPassword.LabelText = "Password";
        fieldPassword.Location = new Point(0, 227);
        fieldPassword.Margin = new Padding(0, 0, 0, 6);
        fieldPassword.Name = "fieldPassword";
        fieldPassword.Size = new Size(316, 63);
        fieldPassword.TabIndex = 4;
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
        passwordRow.Size = new Size(292, 26);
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
        txtPassword.PlaceholderText = "Your password";
        txtPassword.Size = new Size(258, 18);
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
        btnTogglePassword.Location = new Point(258, 0);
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
        // lblStatus
        // 
        lblStatus.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        lblStatus.AutoSize = true;
        lblStatus.Font = new Font("Segoe UI", 9F);
        lblStatus.ForeColor = Theme.MutedText;
        lblStatus.Location = new Point(0, 296);
        lblStatus.Margin = new Padding(0, 0, 0, 10);
        lblStatus.MaximumSize = new Size(340, 0);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(94, 15);
        lblStatus.TabIndex = 5;
        lblStatus.Text = "Connecting...";
        lblStatus.UseMnemonic = false;
        // 
        // btnLogin
        // 
        btnLogin.BackColor = Color.Transparent;
        btnLogin.BorderColor = Color.Transparent;
        btnLogin.BorderWidth = 0;
        btnLogin.CornerRadius = 8;
        btnLogin.Cursor = Cursors.Hand;
        btnLogin.DisabledBackColor = Color.FromArgb(203, 213, 225);
        btnLogin.DisabledForeColor = Color.White;
        btnLogin.Dock = DockStyle.Fill;
        btnLogin.FlatAppearance.BorderSize = 0;
        btnLogin.FlatStyle = FlatStyle.Flat;
        btnLogin.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
        btnLogin.ForeColor = Color.White;
        btnLogin.HoverBackColor = Theme.PrimaryDark;
        btnLogin.Location = new Point(0, 321);
        btnLogin.Margin = new Padding(0, 0, 0, 14);
        btnLogin.MinimumSize = new Size(0, 44);
        btnLogin.Name = "btnLogin";
        btnLogin.NormalBackColor = Theme.Primary;
        btnLogin.PressedBackColor = Theme.PrimaryDeep;
        btnLogin.Size = new Size(316, 44);
        btnLogin.TabIndex = 6;
        btnLogin.Text = "Login";
        btnLogin.UseMnemonic = false;
        btnLogin.Click += btnLogin_Click;
        // 
        // lnkCreateAccount
        // 
        lnkCreateAccount.ActiveLinkColor = Theme.PrimaryDeep;
        lnkCreateAccount.Anchor = AnchorStyles.None;
        lnkCreateAccount.AutoSize = true;
        lnkCreateAccount.Font = new Font("Segoe UI", 10F);
        lnkCreateAccount.LinkBehavior = LinkBehavior.HoverUnderline;
        lnkCreateAccount.LinkColor = Theme.Primary;
        lnkCreateAccount.Location = new Point(92, 379);
        lnkCreateAccount.Margin = new Padding(0);
        lnkCreateAccount.Name = "lnkCreateAccount";
        lnkCreateAccount.Size = new Size(132, 19);
        lnkCreateAccount.TabIndex = 7;
        lnkCreateAccount.TabStop = true;
        lnkCreateAccount.Text = "Create an account";
        lnkCreateAccount.UseMnemonic = false;
        lnkCreateAccount.VisitedLinkColor = Theme.Primary;
        lnkCreateAccount.LinkClicked += lnkCreateAccount_LinkClicked;
        // 
        // LoginForm
        // 
        AcceptButton = btnLogin;
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        ClientSize = new Size(1040, 680);
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F);
        FormBorderStyle = FormBorderStyle.Sizable;
        MaximizeBox = true;
        MinimumSize = new Size(1000, 670);
        Name = "LoginForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Paws & Pulse Medical Care - Login";
        Load += LoginForm_Load;
        rootLayout.ResumeLayout(false);
        rootLayout.PerformLayout();
        pnlCover.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picCover).EndInit();
        coverLayout.ResumeLayout(false);
        coverLayout.PerformLayout();
        pnlLogin.ResumeLayout(false);
        loginCenter.ResumeLayout(false);
        loginCenter.PerformLayout();
        pnlLoginCard.ResumeLayout(false);
        pnlLoginCard.PerformLayout();
        cardLayout.ResumeLayout(false);
        cardLayout.PerformLayout();
        passwordRow.ResumeLayout(false);
        passwordRow.PerformLayout();
        ResumeLayout(false);
    }
}
