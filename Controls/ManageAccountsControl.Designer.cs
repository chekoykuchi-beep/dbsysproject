namespace PawsAndPulseMedicalCare.Controls;

partial class ManageAccountsControl
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle;
    private Label lblSearch;
    private TextBox txtSearch;
    private DataGridView dgv;
    private Panel pnlForm;
    private Label lblFullName;
    private TextBox txtFullName;
    private Label lblRole;
    private ComboBox cmbRole;
    private Label lblVet;
    private ComboBox cmbVet;
    private Button btnUpdateRole;
    private Button btnRefresh;
    private Label lblSelectedUser;

    protected override void Dispose(bool disposing)
    {
        if (disposing && (components != null)) components.Dispose();
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        lblTitle = new Label();
        lblSearch = new Label();
        txtSearch = new TextBox();
        dgv = new DataGridView();
        pnlForm = new Panel();
        lblFullName = new Label();
        txtFullName = new TextBox();
        lblRole = new Label();
        cmbRole = new ComboBox();
        lblVet = new Label();
        cmbVet = new ComboBox();
        btnUpdateRole = new Button();
        btnRefresh = new Button();
        lblSelectedUser = new Label();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit();
        pnlForm.SuspendLayout();
        SuspendLayout();
        // 
        // lblTitle
        // 
        lblTitle.AutoSize = true;
        lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold);
        lblTitle.ForeColor = Color.FromArgb(0, 128, 128);
        lblTitle.Location = new Point(10, 10);
        lblTitle.Name = "lblTitle";
        lblTitle.Size = new Size(235, 37);
        lblTitle.TabIndex = 0;
        lblTitle.Text = "Manage Accounts";
        // 
        // lblSearch
        // 
        lblSearch.AutoSize = true;
        lblSearch.Location = new Point(12, 60);
        lblSearch.Name = "lblSearch";
        lblSearch.Size = new Size(45, 15);
        lblSearch.TabIndex = 1;
        lblSearch.Text = "Search:";
        // 
        // txtSearch
        // 
        txtSearch.Location = new Point(70, 57);
        txtSearch.Name = "txtSearch";
        txtSearch.Size = new Size(300, 23);
        txtSearch.TabIndex = 2;
        txtSearch.TextChanged += txtSearch_TextChanged;
        // 
        // dgv
        // 
        dgv.AllowUserToAddRows = false;
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right;
        dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        dgv.BackgroundColor = Color.White;
        dgv.BorderStyle = BorderStyle.None;
        dgv.Location = new Point(10, 95);
        dgv.MultiSelect = false;
        dgv.Name = "dgv";
        dgv.ReadOnly = true;
        dgv.RowHeadersVisible = false;
        dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        dgv.Size = new Size(700, 500);
        dgv.TabIndex = 3;
        dgv.SelectionChanged += dgv_SelectionChanged;
        // 
        // pnlForm
        // 
        pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right;
        pnlForm.BackColor = Color.FromArgb(245, 247, 250);
        pnlForm.Controls.Add(lblSelectedUser);
        pnlForm.Controls.Add(btnRefresh);
        pnlForm.Controls.Add(btnUpdateRole);
        pnlForm.Controls.Add(cmbVet);
        pnlForm.Controls.Add(lblVet);
        pnlForm.Controls.Add(cmbRole);
        pnlForm.Controls.Add(lblRole);
        pnlForm.Controls.Add(txtFullName);
        pnlForm.Controls.Add(lblFullName);
        pnlForm.Location = new Point(720, 95);
        pnlForm.Name = "pnlForm";
        pnlForm.Padding = new Padding(12);
        pnlForm.Size = new Size(320, 500);
        pnlForm.TabIndex = 4;
        // 
        // lblFullName
        // 
        lblFullName.AutoSize = true;
        lblFullName.Location = new Point(12, 15);
        lblFullName.Name = "lblFullName";
        lblFullName.Size = new Size(61, 15);
        lblFullName.TabIndex = 0;
        lblFullName.Text = "Full Name";
        // 
        // txtFullName
        // 
        txtFullName.Location = new Point(12, 35);
        txtFullName.Name = "txtFullName";
        txtFullName.Size = new Size(280, 23);
        txtFullName.TabIndex = 1;
        // 
        // lblRole
        // 
        lblRole.AutoSize = true;
        lblRole.Location = new Point(12, 75);
        lblRole.Name = "lblRole";
        lblRole.Size = new Size(30, 15);
        lblRole.TabIndex = 2;
        lblRole.Text = "Role";
        // 
        // cmbRole
        // 
        cmbRole.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbRole.FormattingEnabled = true;
        cmbRole.Items.AddRange(new object[] { "admin", "user", "veterinarian" });
        cmbRole.Location = new Point(12, 95);
        cmbRole.Name = "cmbRole";
        cmbRole.Size = new Size(280, 23);
        cmbRole.TabIndex = 3;
        // 
        // lblVet
        // 
        lblVet.AutoSize = true;
        lblVet.Location = new Point(12, 125);
        lblVet.Name = "lblVet";
        lblVet.Size = new Size(142, 15);
        lblVet.TabIndex = 4;
        lblVet.Text = "Linked Veterinarian";
        // 
        // cmbVet
        // 
        cmbVet.DropDownStyle = ComboBoxStyle.DropDownList;
        cmbVet.FormattingEnabled = true;
        cmbVet.Location = new Point(12, 145);
        cmbVet.Name = "cmbVet";
        cmbVet.Size = new Size(280, 23);
        cmbVet.TabIndex = 5;
        // 
        // btnUpdateRole
        // 
        btnUpdateRole.BackColor = Color.FromArgb(0, 128, 128);
        btnUpdateRole.FlatAppearance.BorderSize = 0;
        btnUpdateRole.FlatStyle = FlatStyle.Flat;
        btnUpdateRole.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnUpdateRole.ForeColor = Color.White;
        btnUpdateRole.Location = new Point(12, 190);
        btnUpdateRole.Name = "btnUpdateRole";
        btnUpdateRole.Size = new Size(135, 36);
        btnUpdateRole.TabIndex = 6;
        btnUpdateRole.Text = "Update Role";
        btnUpdateRole.UseVisualStyleBackColor = false;
        btnUpdateRole.Click += btnUpdateRole_Click;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = Color.White;
        btnRefresh.FlatAppearance.BorderColor = Color.FromArgb(0, 128, 128);
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F);
        btnRefresh.ForeColor = Color.FromArgb(0, 128, 128);
        btnRefresh.Location = new Point(157, 190);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(135, 36);
        btnRefresh.TabIndex = 7;
        btnRefresh.Text = "Refresh";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // lblSelectedUser
        // 
        lblSelectedUser.AutoSize = true;
        lblSelectedUser.ForeColor = Color.FromArgb(90, 90, 90);
        lblSelectedUser.Location = new Point(12, 245);
        lblSelectedUser.MaximumSize = new Size(280, 0);
        lblSelectedUser.Name = "lblSelectedUser";
        lblSelectedUser.Size = new Size(84, 15);
        lblSelectedUser.TabIndex = 8;
        lblSelectedUser.Text = "Selected: none";
        // 
        // ManageAccountsControl
        // 
        AutoScaleDimensions = new SizeF(7F, 15F);
        AutoScaleMode = AutoScaleMode.Font;
        BackColor = Color.White;
        Controls.Add(pnlForm);
        Controls.Add(dgv);
        Controls.Add(txtSearch);
        Controls.Add(lblSearch);
        Controls.Add(lblTitle);
        Name = "ManageAccountsControl";
        Size = new Size(1050, 620);
        Load += ManageAccountsControl_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit();
        pnlForm.ResumeLayout(false);
        pnlForm.PerformLayout();
        ResumeLayout(false);
        PerformLayout();
    }
}