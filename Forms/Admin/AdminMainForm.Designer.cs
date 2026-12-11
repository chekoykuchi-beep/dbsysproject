using PawsAndPulseMedicalCare.Controls;

namespace PawsAndPulseMedicalCare.Forms.Admin;

partial class AdminMainForm
{
    private System.ComponentModel.IContainer components = null;
    private DoubleBufferedTableLayoutPanel rootLayout;
    private Panel pnlSidebar;
    private DoubleBufferedTableLayoutPanel sidebarLayout;
    private TableLayoutPanel sidebarBrand;
    private BrandMark brandMarkSidebar;
    private TableLayoutPanel sidebarBrandText;
    private Label lblSidebarBrand;
    private Label lblSidebarTag;
    private Panel pnlNav;
    private DoubleBufferedTableLayoutPanel navLayout;
    private SidebarButton btnDashboard;
    private SidebarButton btnRequests;
    private SidebarButton btnOwners;
    private SidebarButton btnPets;
    private SidebarButton btnVeterinarians;
    private SidebarButton btnServices;
    private SidebarButton btnAppointments;
    private SidebarButton btnMedicalRecords;
    private SidebarButton btnVaccinations;
    private SidebarButton btnPayments;
    private SidebarButton btnManageAccounts;
    private SidebarButton btnLogout;
    private DoubleBufferedTableLayoutPanel workspaceLayout;
    private Panel pnlHeader;
    private TableLayoutPanel headerLayout;
    private BrandMark brandMarkHeader;
    private TableLayoutPanel headerText;
    private Label lblClinicName;
    private Label lblWelcome;
    private CoverPictureBox picBanner;
    private Panel pnlHeaderBorder;
    private Panel pnlContent;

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
        rootLayout = new DoubleBufferedTableLayoutPanel();
        pnlSidebar = new Panel();
        sidebarLayout = new DoubleBufferedTableLayoutPanel();
        sidebarBrand = new TableLayoutPanel();
        brandMarkSidebar = new BrandMark();
        sidebarBrandText = new TableLayoutPanel();
        lblSidebarBrand = new Label();
        lblSidebarTag = new Label();
        pnlNav = new Panel();
        navLayout = new DoubleBufferedTableLayoutPanel();
        btnDashboard = new SidebarButton();
        btnRequests = new SidebarButton();
        btnOwners = new SidebarButton();
        btnPets = new SidebarButton();
        btnVeterinarians = new SidebarButton();
        btnServices = new SidebarButton();
        btnAppointments = new SidebarButton();
        btnMedicalRecords = new SidebarButton();
        btnVaccinations = new SidebarButton();
        btnPayments = new SidebarButton();
        btnManageAccounts = new SidebarButton();
        btnLogout = new SidebarButton();
        workspaceLayout = new DoubleBufferedTableLayoutPanel();
        pnlHeader = new Panel();
        headerLayout = new TableLayoutPanel();
        brandMarkHeader = new BrandMark();
        headerText = new TableLayoutPanel();
        lblClinicName = new Label();
        lblWelcome = new Label();
        picBanner = new CoverPictureBox();
        pnlHeaderBorder = new Panel();
        pnlContent = new Panel();
        rootLayout.SuspendLayout();
        pnlSidebar.SuspendLayout();
        sidebarLayout.SuspendLayout();
        sidebarBrand.SuspendLayout();
        sidebarBrandText.SuspendLayout();
        pnlNav.SuspendLayout();
        navLayout.SuspendLayout();
        workspaceLayout.SuspendLayout();
        pnlHeader.SuspendLayout();
        headerLayout.SuspendLayout();
        headerText.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)picBanner).BeginInit();
        SuspendLayout();
        // 
        // rootLayout
        // 
        rootLayout.ColumnCount = 2;
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 240F));
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.Controls.Add(pnlSidebar, 0, 0);
        rootLayout.Controls.Add(workspaceLayout, 1, 0);
        rootLayout.Dock = DockStyle.Fill;
        rootLayout.Location = new Point(0, 0);
        rootLayout.Margin = new Padding(0);
        rootLayout.Name = "rootLayout";
        rootLayout.RowCount = 1;
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        rootLayout.Size = new Size(1200, 720);
        rootLayout.TabIndex = 0;
        // 
        // pnlSidebar
        // 
        pnlSidebar.BackColor = Theme.PrimaryDeep;
        pnlSidebar.Controls.Add(sidebarLayout);
        pnlSidebar.Dock = DockStyle.Fill;
        pnlSidebar.Location = new Point(0, 0);
        pnlSidebar.Margin = new Padding(0);
        pnlSidebar.Name = "pnlSidebar";
        pnlSidebar.Size = new Size(240, 720);
        pnlSidebar.TabIndex = 0;
        // 
        // sidebarLayout
        // 
        sidebarLayout.BackColor = Theme.PrimaryDeep;
        sidebarLayout.ColumnCount = 1;
        sidebarLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sidebarLayout.Controls.Add(sidebarBrand, 0, 0);
        sidebarLayout.Controls.Add(pnlNav, 0, 1);
        sidebarLayout.Controls.Add(btnLogout, 0, 2);
        sidebarLayout.Dock = DockStyle.Fill;
        sidebarLayout.Location = new Point(0, 0);
        sidebarLayout.Margin = new Padding(0);
        sidebarLayout.Name = "sidebarLayout";
        sidebarLayout.Padding = new Padding(16, 20, 16, 16);
        sidebarLayout.RowCount = 3;
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sidebarLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        sidebarLayout.Size = new Size(240, 720);
        sidebarLayout.TabIndex = 0;
        // 
        // sidebarBrand
        // 
        sidebarBrand.AutoSize = true;
        sidebarBrand.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        sidebarBrand.BackColor = Theme.PrimaryDeep;
        sidebarBrand.ColumnCount = 2;
        sidebarBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 50F));
        sidebarBrand.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sidebarBrand.Controls.Add(brandMarkSidebar, 0, 0);
        sidebarBrand.Controls.Add(sidebarBrandText, 1, 0);
        sidebarBrand.Location = new Point(16, 20);
        sidebarBrand.Margin = new Padding(0, 0, 0, 12);
        sidebarBrand.Name = "sidebarBrand";
        sidebarBrand.RowCount = 1;
        sidebarBrand.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        sidebarBrand.Size = new Size(208, 40);
        sidebarBrand.TabIndex = 0;
        // 
        // brandMarkSidebar
        // 
        brandMarkSidebar.Anchor = AnchorStyles.Left;
        brandMarkSidebar.BackColor = Color.Transparent;
        brandMarkSidebar.CornerRadius = 12;
        brandMarkSidebar.GlyphColor = Color.White;
        brandMarkSidebar.Location = new Point(0, 0);
        brandMarkSidebar.Margin = new Padding(0, 0, 10, 0);
        brandMarkSidebar.MarkColor = Theme.Primary;
        brandMarkSidebar.MinimumSize = new Size(32, 32);
        brandMarkSidebar.Name = "brandMarkSidebar";
        brandMarkSidebar.Size = new Size(40, 40);
        brandMarkSidebar.TabIndex = 0;
        // 
        // sidebarBrandText
        // 
        sidebarBrandText.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        sidebarBrandText.AutoSize = true;
        sidebarBrandText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        sidebarBrandText.BackColor = Theme.PrimaryDeep;
        sidebarBrandText.ColumnCount = 1;
        sidebarBrandText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        sidebarBrandText.Controls.Add(lblSidebarBrand, 0, 0);
        sidebarBrandText.Controls.Add(lblSidebarTag, 0, 1);
        sidebarBrandText.Location = new Point(50, 0);
        sidebarBrandText.Margin = new Padding(0);
        sidebarBrandText.Name = "sidebarBrandText";
        sidebarBrandText.RowCount = 2;
        sidebarBrandText.RowStyles.Add(new RowStyle(SizeType.Absolute, 22F));
        sidebarBrandText.RowStyles.Add(new RowStyle(SizeType.Absolute, 18F));
        sidebarBrandText.Size = new Size(158, 40);
        sidebarBrandText.TabIndex = 1;
        // 
        // lblSidebarBrand
        // 
        lblSidebarBrand.AutoSize = false;
        lblSidebarBrand.Dock = DockStyle.Fill;
        lblSidebarBrand.Font = new Font("Segoe UI", 11.5F, FontStyle.Bold);
        lblSidebarBrand.ForeColor = Color.White;
        lblSidebarBrand.Location = new Point(0, 0);
        lblSidebarBrand.Margin = new Padding(0);
        lblSidebarBrand.Name = "lblSidebarBrand";
        lblSidebarBrand.Size = new Size(158, 22);
        lblSidebarBrand.TabIndex = 0;
        lblSidebarBrand.Text = "Paws & Pulse";
        lblSidebarBrand.TextAlign = ContentAlignment.MiddleLeft;
        lblSidebarBrand.UseMnemonic = false;
        // 
        // lblSidebarTag
        // 
        lblSidebarTag.AutoSize = false;
        lblSidebarTag.Dock = DockStyle.Fill;
        lblSidebarTag.Font = new Font("Segoe UI", 8.5F);
        lblSidebarTag.ForeColor = Theme.SidebarMuted;
        lblSidebarTag.Location = new Point(0, 22);
        lblSidebarTag.Margin = new Padding(0);
        lblSidebarTag.Name = "lblSidebarTag";
        lblSidebarTag.Size = new Size(158, 18);
        lblSidebarTag.TabIndex = 1;
        lblSidebarTag.Text = "Admin Console";
        lblSidebarTag.TextAlign = ContentAlignment.MiddleLeft;
        lblSidebarTag.UseMnemonic = false;
        // 
        // pnlNav
        // 
        pnlNav.AutoScroll = true;
        pnlNav.BackColor = Theme.PrimaryDeep;
        pnlNav.Controls.Add(navLayout);
        pnlNav.Dock = DockStyle.Fill;
        pnlNav.Location = new Point(16, 72);
        pnlNav.Margin = new Padding(0);
        pnlNav.Name = "pnlNav";
        pnlNav.Size = new Size(208, 582);
        pnlNav.TabIndex = 1;
        // 
        // navLayout
        // 
        navLayout.AutoSize = true;
        navLayout.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        navLayout.BackColor = Theme.PrimaryDeep;
        navLayout.ColumnCount = 1;
        navLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        navLayout.Controls.Add(btnDashboard, 0, 0);
        navLayout.Controls.Add(btnRequests, 0, 1);
        navLayout.Controls.Add(btnOwners, 0, 2);
        navLayout.Controls.Add(btnPets, 0, 3);
        navLayout.Controls.Add(btnVeterinarians, 0, 4);
        navLayout.Controls.Add(btnServices, 0, 5);
        navLayout.Controls.Add(btnAppointments, 0, 6);
        navLayout.Controls.Add(btnMedicalRecords, 0, 7);
        navLayout.Controls.Add(btnVaccinations, 0, 8);
        navLayout.Controls.Add(btnPayments, 0, 9);
        navLayout.Controls.Add(btnManageAccounts, 0, 10);
        navLayout.Dock = DockStyle.Top;
        navLayout.Location = new Point(0, 0);
        navLayout.Margin = new Padding(0);
        navLayout.Name = "navLayout";
        navLayout.RowCount = 11;
        for (int i = 0; i < 11; i++)
        {
            navLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        }
        navLayout.Size = new Size(208, 550);
        navLayout.TabIndex = 0;
        // 
        // btnDashboard
        // 
        btnDashboard.BackColor = Theme.PrimaryDeep;
        btnDashboard.Dock = DockStyle.Fill;
        btnDashboard.IconGlyph = "\uE80F";
        btnDashboard.Location = new Point(0, 0);
        btnDashboard.Margin = new Padding(0, 0, 0, 4);
        btnDashboard.Name = "btnDashboard";
        btnDashboard.Size = new Size(208, 46);
        btnDashboard.TabIndex = 0;
        btnDashboard.Text = "Dashboard";
        btnDashboard.Click += btnDashboard_Click;
        // 
        // btnRequests
        // 
        btnRequests.BackColor = Theme.PrimaryDeep;
        btnRequests.Dock = DockStyle.Fill;
        btnRequests.IconGlyph = "\uE715";
        btnRequests.Location = new Point(0, 50);
        btnRequests.Margin = new Padding(0, 0, 0, 4);
        btnRequests.Name = "btnRequests";
        btnRequests.Size = new Size(208, 46);
        btnRequests.TabIndex = 1;
        btnRequests.Text = "Requests Inbox";
        btnRequests.Click += btnRequests_Click;
        // 
        // btnOwners
        // 
        btnOwners.BackColor = Theme.PrimaryDeep;
        btnOwners.Dock = DockStyle.Fill;
        btnOwners.IconGlyph = "\uE716";
        btnOwners.Location = new Point(0, 100);
        btnOwners.Margin = new Padding(0, 0, 0, 4);
        btnOwners.Name = "btnOwners";
        btnOwners.Size = new Size(208, 46);
        btnOwners.TabIndex = 2;
        btnOwners.Text = "Owners";
        btnOwners.Click += btnOwners_Click;
        // 
        // btnPets
        // 
        btnPets.BackColor = Theme.PrimaryDeep;
        btnPets.Dock = DockStyle.Fill;
        btnPets.IconGlyph = "\uE8FD";
        btnPets.Location = new Point(0, 150);
        btnPets.Margin = new Padding(0, 0, 0, 4);
        btnPets.Name = "btnPets";
        btnPets.Size = new Size(208, 46);
        btnPets.TabIndex = 3;
        btnPets.Text = "Pets";
        btnPets.Click += btnPets_Click;
        // 
        // btnVeterinarians
        // 
        btnVeterinarians.BackColor = Theme.PrimaryDeep;
        btnVeterinarians.Dock = DockStyle.Fill;
        btnVeterinarians.IconGlyph = "\uE77B";
        btnVeterinarians.Location = new Point(0, 200);
        btnVeterinarians.Margin = new Padding(0, 0, 0, 4);
        btnVeterinarians.Name = "btnVeterinarians";
        btnVeterinarians.Size = new Size(208, 46);
        btnVeterinarians.TabIndex = 4;
        btnVeterinarians.Text = "Veterinarians";
        btnVeterinarians.Click += btnVeterinarians_Click;
        // 
        // btnServices
        // 
        btnServices.BackColor = Theme.PrimaryDeep;
        btnServices.Dock = DockStyle.Fill;
        btnServices.IconGlyph = "\uE8B7";
        btnServices.Location = new Point(0, 250);
        btnServices.Margin = new Padding(0, 0, 0, 4);
        btnServices.Name = "btnServices";
        btnServices.Size = new Size(208, 46);
        btnServices.TabIndex = 5;
        btnServices.Text = "Services";
        btnServices.Click += btnServices_Click;
        // 
        // btnAppointments
        // 
        btnAppointments.BackColor = Theme.PrimaryDeep;
        btnAppointments.Dock = DockStyle.Fill;
        btnAppointments.IconGlyph = "\uE8A5";
        btnAppointments.Location = new Point(0, 300);
        btnAppointments.Margin = new Padding(0, 0, 0, 4);
        btnAppointments.Name = "btnAppointments";
        btnAppointments.Size = new Size(208, 46);
        btnAppointments.TabIndex = 6;
        btnAppointments.Text = "Appointments";
        btnAppointments.Click += btnAppointments_Click;
        // 
        // btnMedicalRecords
        // 
        btnMedicalRecords.BackColor = Theme.PrimaryDeep;
        btnMedicalRecords.Dock = DockStyle.Fill;
        btnMedicalRecords.IconGlyph = "\uE81C";
        btnMedicalRecords.Location = new Point(0, 350);
        btnMedicalRecords.Margin = new Padding(0, 0, 0, 4);
        btnMedicalRecords.Name = "btnMedicalRecords";
        btnMedicalRecords.Size = new Size(208, 46);
        btnMedicalRecords.TabIndex = 7;
        btnMedicalRecords.Text = "Medical Records";
        btnMedicalRecords.Click += btnMedicalRecords_Click;
        // 
        // btnVaccinations
        // 
        btnVaccinations.BackColor = Theme.PrimaryDeep;
        btnVaccinations.Dock = DockStyle.Fill;
        btnVaccinations.IconGlyph = "\uE734";
        btnVaccinations.Location = new Point(0, 400);
        btnVaccinations.Margin = new Padding(0, 0, 0, 4);
        btnVaccinations.Name = "btnVaccinations";
        btnVaccinations.Size = new Size(208, 46);
        btnVaccinations.TabIndex = 8;
        btnVaccinations.Text = "Vaccinations";
        btnVaccinations.Click += btnVaccinations_Click;
        // 
        // btnPayments
        // 
        btnPayments.BackColor = Theme.PrimaryDeep;
        btnPayments.Dock = DockStyle.Fill;
        btnPayments.IconGlyph = "\uE719";
        btnPayments.Location = new Point(0, 450);
        btnPayments.Margin = new Padding(0, 0, 0, 4);
        btnPayments.Name = "btnPayments";
        btnPayments.Size = new Size(208, 46);
        btnPayments.TabIndex = 9;
        btnPayments.Text = "Payments";
        btnPayments.Click += btnPayments_Click;
        // 
        // btnManageAccounts
        // 
        btnManageAccounts.BackColor = Theme.PrimaryDeep;
        btnManageAccounts.Dock = DockStyle.Fill;
        btnManageAccounts.IconGlyph = "\uE8D7";
        btnManageAccounts.Location = new Point(0, 500);
        btnManageAccounts.Margin = new Padding(0, 0, 0, 4);
        btnManageAccounts.Name = "btnManageAccounts";
        btnManageAccounts.Size = new Size(208, 46);
        btnManageAccounts.TabIndex = 10;
        btnManageAccounts.Text = "Manage Accounts";
        btnManageAccounts.Click += btnManageAccounts_Click;
        // 
        // btnLogout
        // 
        btnLogout.BackColor = Theme.PrimaryDeep;
        btnLogout.Dock = DockStyle.Fill;
        btnLogout.IconGlyph = "\uE72B";
        btnLogout.Location = new Point(16, 662);
        btnLogout.Margin = new Padding(0, 8, 0, 0);
        btnLogout.Name = "btnLogout";
        btnLogout.Size = new Size(208, 46);
        btnLogout.TabIndex = 2;
        btnLogout.Text = "Logout";
        btnLogout.Click += btnLogout_Click;
        // 
        // workspaceLayout
        // 
        workspaceLayout.BackColor = Theme.PageBackground;
        workspaceLayout.ColumnCount = 1;
        workspaceLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        workspaceLayout.Controls.Add(pnlHeader, 0, 0);
        workspaceLayout.Controls.Add(pnlContent, 0, 1);
        workspaceLayout.Dock = DockStyle.Fill;
        workspaceLayout.Location = new Point(240, 0);
        workspaceLayout.Margin = new Padding(0);
        workspaceLayout.Name = "workspaceLayout";
        workspaceLayout.RowCount = 2;
        workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        workspaceLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        workspaceLayout.Size = new Size(960, 720);
        workspaceLayout.TabIndex = 1;
        // 
        // pnlHeader
        // 
        pnlHeader.BackColor = Theme.CardBackground;
        pnlHeader.Controls.Add(headerLayout);
        pnlHeader.Controls.Add(pnlHeaderBorder);
        pnlHeader.Dock = DockStyle.Fill;
        pnlHeader.Location = new Point(0, 0);
        pnlHeader.Margin = new Padding(0);
        pnlHeader.Name = "pnlHeader";
        pnlHeader.Size = new Size(960, 84);
        pnlHeader.TabIndex = 0;
        // 
        // headerLayout
        // 
        headerLayout.BackColor = Theme.CardBackground;
        headerLayout.ColumnCount = 3;
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 56F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 190F));
        headerLayout.Controls.Add(brandMarkHeader, 0, 0);
        headerLayout.Controls.Add(headerText, 1, 0);
        headerLayout.Controls.Add(picBanner, 2, 0);
        headerLayout.Dock = DockStyle.Fill;
        headerLayout.Location = new Point(0, 0);
        headerLayout.Margin = new Padding(0);
        headerLayout.Name = "headerLayout";
        headerLayout.Padding = new Padding(24, 0, 0, 0);
        headerLayout.RowCount = 1;
        headerLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        headerLayout.Size = new Size(960, 83);
        headerLayout.TabIndex = 0;
        // 
        // brandMarkHeader
        // 
        brandMarkHeader.Anchor = AnchorStyles.Left;
        brandMarkHeader.BackColor = Color.Transparent;
        brandMarkHeader.CornerRadius = 12;
        brandMarkHeader.GlyphColor = Color.White;
        brandMarkHeader.Location = new Point(24, 19);
        brandMarkHeader.Margin = new Padding(0, 0, 12, 0);
        brandMarkHeader.MarkColor = Theme.Primary;
        brandMarkHeader.MinimumSize = new Size(32, 32);
        brandMarkHeader.Name = "brandMarkHeader";
        brandMarkHeader.Size = new Size(44, 44);
        brandMarkHeader.TabIndex = 0;
        // 
        // headerText
        // 
        headerText.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        headerText.AutoSize = true;
        headerText.AutoSizeMode = AutoSizeMode.GrowAndShrink;
        headerText.BackColor = Theme.CardBackground;
        headerText.ColumnCount = 1;
        headerText.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerText.Controls.Add(lblClinicName, 0, 0);
        headerText.Controls.Add(lblWelcome, 0, 1);
        headerText.Location = new Point(80, 17);
        headerText.Margin = new Padding(0);
        headerText.Name = "headerText";
        headerText.RowCount = 2;
        headerText.RowStyles.Add(new RowStyle(SizeType.Absolute, 28F));
        headerText.RowStyles.Add(new RowStyle(SizeType.Absolute, 20F));
        headerText.Size = new Size(670, 48);
        headerText.TabIndex = 1;
        // 
        // lblClinicName
        // 
        lblClinicName.AutoEllipsis = true;
        lblClinicName.AutoSize = false;
        lblClinicName.Dock = DockStyle.Fill;
        lblClinicName.Font = new Font("Segoe UI", 16F, FontStyle.Bold);
        lblClinicName.ForeColor = Theme.Text;
        lblClinicName.Location = new Point(0, 0);
        lblClinicName.Margin = new Padding(0);
        lblClinicName.Name = "lblClinicName";
        lblClinicName.Size = new Size(670, 28);
        lblClinicName.TabIndex = 0;
        lblClinicName.Text = "Paws & Pulse Medical Care";
        lblClinicName.TextAlign = ContentAlignment.MiddleLeft;
        lblClinicName.UseMnemonic = false;
        // 
        // lblWelcome
        // 
        lblWelcome.AutoEllipsis = true;
        lblWelcome.AutoSize = false;
        lblWelcome.Dock = DockStyle.Fill;
        lblWelcome.Font = new Font("Segoe UI", 9.5F);
        lblWelcome.ForeColor = Theme.MutedText;
        lblWelcome.Location = new Point(0, 28);
        lblWelcome.Margin = new Padding(0);
        lblWelcome.Name = "lblWelcome";
        lblWelcome.Size = new Size(670, 20);
        lblWelcome.TabIndex = 1;
        lblWelcome.Text = "Welcome";
        lblWelcome.TextAlign = ContentAlignment.MiddleLeft;
        lblWelcome.UseMnemonic = false;
        // 
        // picBanner
        // 
        picBanner.BackColor = Theme.PrimaryDeep;
        picBanner.Dock = DockStyle.Fill;
        picBanner.Location = new Point(770, 0);
        picBanner.Margin = new Padding(0);
        picBanner.Name = "picBanner";
        picBanner.OverlayColor = Color.FromArgb(90, 11, 79, 74);
        picBanner.Size = new Size(190, 83);
        picBanner.SizeMode = PictureBoxSizeMode.Zoom;
        picBanner.TabIndex = 2;
        picBanner.TabStop = false;
        // 
        // pnlHeaderBorder
        // 
        pnlHeaderBorder.BackColor = Theme.Border;
        pnlHeaderBorder.Dock = DockStyle.Bottom;
        pnlHeaderBorder.Location = new Point(0, 83);
        pnlHeaderBorder.Margin = new Padding(0);
        pnlHeaderBorder.Name = "pnlHeaderBorder";
        pnlHeaderBorder.Size = new Size(960, 1);
        pnlHeaderBorder.TabIndex = 1;
        // 
        // pnlContent
        // 
        pnlContent.BackColor = Theme.PageBackground;
        pnlContent.Dock = DockStyle.Fill;
        pnlContent.Location = new Point(0, 84);
        pnlContent.Margin = new Padding(0);
        pnlContent.Name = "pnlContent";
        pnlContent.Padding = new Padding(24);
        pnlContent.Size = new Size(960, 636);
        pnlContent.TabIndex = 1;
        // 
        // AdminMainForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Theme.PageBackground;
        ClientSize = new Size(1200, 720);
        Controls.Add(rootLayout);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 10F);
        MinimumSize = new Size(1180, 720);
        Name = "AdminMainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "Paws & Pulse Medical Care - Admin";
        WindowState = FormWindowState.Maximized;
        Load += AdminMainForm_Load;
        rootLayout.ResumeLayout(false);
        pnlSidebar.ResumeLayout(false);
        sidebarLayout.ResumeLayout(false);
        sidebarLayout.PerformLayout();
        sidebarBrand.ResumeLayout(false);
        sidebarBrandText.ResumeLayout(false);
        pnlNav.ResumeLayout(false);
        pnlNav.PerformLayout();
        navLayout.ResumeLayout(false);
        navLayout.PerformLayout();
        workspaceLayout.ResumeLayout(false);
        pnlHeader.ResumeLayout(false);
        headerLayout.ResumeLayout(false);
        headerLayout.PerformLayout();
        headerText.ResumeLayout(false);
        ((System.ComponentModel.ISupportInitialize)picBanner).EndInit();
        ResumeLayout(false);
    }
}
