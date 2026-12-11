namespace PawsAndPulseMedicalCare.Controls;

partial class ServicesControl
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle, lblSearch, l1, l2, l3;
    private TextBox txtSearch, txtName, txtDescription;
    private NumericUpDown numPrice;
    private DataGridView dgv; private Panel pnlForm;
    private Button btnAdd, btnEdit, btnDelete, btnClear;
    protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
    private void InitializeComponent()
    {
        lblTitle = new Label(); lblSearch = new Label(); txtSearch = new TextBox(); dgv = new DataGridView(); pnlForm = new Panel();
        l1 = new Label(); l2 = new Label(); l3 = new Label(); txtName = new TextBox(); txtDescription = new TextBox(); numPrice = new NumericUpDown();
        btnAdd = new Button(); btnEdit = new Button(); btnDelete = new Button(); btnClear = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit(); ((System.ComponentModel.ISupportInitialize)numPrice).BeginInit(); pnlForm.SuspendLayout(); SuspendLayout();
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitle.ForeColor = Color.FromArgb(0, 128, 128); lblTitle.Location = new Point(10, 10); lblTitle.Text = "Services";
        lblSearch.AutoSize = true; lblSearch.Location = new Point(12, 60); lblSearch.Text = "Search:";
        txtSearch.Location = new Point(70, 57); txtSearch.Size = new Size(300, 23); txtSearch.TextChanged += txtSearch_TextChanged;
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgv.Location = new Point(10, 95); dgv.Size = new Size(700, 500); dgv.ReadOnly = true; dgv.MultiSelect = false; dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.BackgroundColor = Color.White; dgv.BorderStyle = BorderStyle.None; dgv.RowHeadersVisible = false; dgv.AllowUserToAddRows = false; dgv.SelectionChanged += dgv_SelectionChanged;
        pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right; pnlForm.BackColor = Color.FromArgb(245, 247, 250); pnlForm.Location = new Point(720, 95); pnlForm.Size = new Size(320, 500);
        int y = 10;
        l1.Text = "Service Name"; l1.Location = new Point(12, y); l1.AutoSize = true; y += 22; txtName.Location = new Point(12, y); txtName.Size = new Size(280, 23); y += 38;
        l2.Text = "Description"; l2.Location = new Point(12, y); l2.AutoSize = true; y += 22; txtDescription.Location = new Point(12, y); txtDescription.Size = new Size(280, 80); txtDescription.Multiline = true; y += 92;
        l3.Text = "Price"; l3.Location = new Point(12, y); l3.AutoSize = true; y += 22; numPrice.Location = new Point(12, y); numPrice.Size = new Size(280, 23); numPrice.DecimalPlaces = 2; numPrice.Maximum = 1000000; numPrice.ThousandsSeparator = true; y += 45;
        pnlForm.Controls.AddRange(new Control[] { l1, txtName, l2, txtDescription, l3, numPrice });
        void Btn(Button b, string text, Color bg, Color fg, int bx, EventHandler clk) { b.Text = text; b.Location = new Point(bx, y); b.Size = new Size(135, 34); b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = bg == Color.White ? 1 : 0; b.FlatAppearance.BorderColor = Color.FromArgb(0, 128, 128); b.BackColor = bg; b.ForeColor = fg; b.Click += clk; pnlForm.Controls.Add(b); }
        Btn(btnAdd, "Add", Color.FromArgb(0, 128, 128), Color.White, 12, btnAdd_Click); Btn(btnEdit, "Edit", Color.White, Color.FromArgb(0, 128, 128), 157, btnEdit_Click); y += 42;
        Btn(btnDelete, "Delete", Color.FromArgb(180, 50, 50), Color.White, 12, btnDelete_Click); Btn(btnClear, "Clear", Color.White, Color.FromArgb(0, 128, 128), 157, btnClear_Click);
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.White; Controls.Add(pnlForm); Controls.Add(dgv); Controls.Add(txtSearch); Controls.Add(lblSearch); Controls.Add(lblTitle);
        Name = "ServicesControl"; Size = new Size(1050, 620); Load += ServicesControl_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit(); ((System.ComponentModel.ISupportInitialize)numPrice).EndInit(); pnlForm.ResumeLayout(false); pnlForm.PerformLayout(); ResumeLayout(false); PerformLayout();
    }
}