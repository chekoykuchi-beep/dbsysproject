namespace PawsAndPulseMedicalCare.Controls;

partial class PetsControl
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle, lblSearch, l1, l2, l3, l4, l5, l6, l7;
    private TextBox txtSearch, txtName, txtSpecies, txtBreed;
    private ComboBox cmbOwner, cmbSex; private DateTimePicker dtpBirth; private NumericUpDown numWeight;
    private DataGridView dgv; private Panel pnlForm; private Button btnAdd, btnEdit, btnDelete, btnClear;
    protected override void Dispose(bool d) { if (d && components != null) components.Dispose(); base.Dispose(d); }
    private void InitializeComponent()
    {
        lblTitle = new Label(); lblSearch = new Label(); txtSearch = new TextBox(); dgv = new DataGridView(); pnlForm = new Panel();
        l1 = new Label(); l2 = new Label(); l3 = new Label(); l4 = new Label(); l5 = new Label(); l6 = new Label(); l7 = new Label();
        cmbOwner = new ComboBox(); txtName = new TextBox(); txtSpecies = new TextBox(); txtBreed = new TextBox(); cmbSex = new ComboBox(); dtpBirth = new DateTimePicker(); numWeight = new NumericUpDown();
        btnAdd = new Button(); btnEdit = new Button(); btnDelete = new Button(); btnClear = new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit(); ((System.ComponentModel.ISupportInitialize)numWeight).BeginInit(); pnlForm.SuspendLayout(); SuspendLayout();
        lblTitle.AutoSize = true; lblTitle.Font = new Font("Segoe UI", 20F, FontStyle.Bold); lblTitle.ForeColor = Color.FromArgb(0, 128, 128); lblTitle.Location = new Point(10, 10); lblTitle.Text = "Pets";
        lblSearch.AutoSize = true; lblSearch.Location = new Point(12, 60); lblSearch.Text = "Search:";
        txtSearch.Location = new Point(70, 57); txtSearch.Size = new Size(300, 23); txtSearch.TextChanged += txtSearch_TextChanged;
        dgv.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Left | AnchorStyles.Right; dgv.Location = new Point(10, 95); dgv.Size = new Size(700, 500); dgv.ReadOnly = true; dgv.MultiSelect = false; dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect; dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill; dgv.BackgroundColor = Color.White; dgv.BorderStyle = BorderStyle.None; dgv.RowHeadersVisible = false; dgv.AllowUserToAddRows = false; dgv.SelectionChanged += dgv_SelectionChanged;
        pnlForm.Anchor = AnchorStyles.Top | AnchorStyles.Bottom | AnchorStyles.Right; pnlForm.BackColor = Color.FromArgb(245, 247, 250); pnlForm.Location = new Point(720, 95); pnlForm.Size = new Size(320, 500);
        int y = 10;
        void AddL(Label l, string t) { l.Text = t; l.Location = new Point(12, y); l.AutoSize = true; y += 22; pnlForm.Controls.Add(l); }
        AddL(l1, "Owner"); cmbOwner.Location = new Point(12, y); cmbOwner.Size = new Size(280, 23); cmbOwner.DropDownStyle = ComboBoxStyle.DropDownList; y += 38; pnlForm.Controls.Add(cmbOwner);
        AddL(l2, "Name"); txtName.Location = new Point(12, y); txtName.Size = new Size(280, 23); y += 38; pnlForm.Controls.Add(txtName);
        AddL(l3, "Species"); txtSpecies.Location = new Point(12, y); txtSpecies.Size = new Size(280, 23); y += 38; pnlForm.Controls.Add(txtSpecies);
        AddL(l4, "Breed"); txtBreed.Location = new Point(12, y); txtBreed.Size = new Size(280, 23); y += 38; pnlForm.Controls.Add(txtBreed);
        AddL(l5, "Sex"); cmbSex.Location = new Point(12, y); cmbSex.Size = new Size(280, 23); cmbSex.DropDownStyle = ComboBoxStyle.DropDownList; cmbSex.Items.AddRange(new object[] { "Male", "Female", "Unknown" }); y += 38; pnlForm.Controls.Add(cmbSex);
        AddL(l6, "Birth Date"); dtpBirth.Location = new Point(12, y); dtpBirth.Size = new Size(280, 23); dtpBirth.Format = DateTimePickerFormat.Short; y += 38; pnlForm.Controls.Add(dtpBirth);
        AddL(l7, "Weight (kg)"); numWeight.Location = new Point(12, y); numWeight.Size = new Size(280, 23); numWeight.DecimalPlaces = 2; numWeight.Maximum = 500; numWeight.Minimum = 0.01m; numWeight.Value = 0.1m; y += 45; pnlForm.Controls.Add(numWeight);
        void Btn(Button b, string text, Color bg, Color fg, int bx, EventHandler clk) { b.Text = text; b.Location = new Point(bx, y); b.Size = new Size(135, 34); b.FlatStyle = FlatStyle.Flat; b.FlatAppearance.BorderSize = bg == Color.White ? 1 : 0; b.FlatAppearance.BorderColor = Color.FromArgb(0, 128, 128); b.BackColor = bg; b.ForeColor = fg; b.Click += clk; pnlForm.Controls.Add(b); }
        Btn(btnAdd, "Add", Color.FromArgb(0, 128, 128), Color.White, 12, btnAdd_Click); Btn(btnEdit, "Edit", Color.White, Color.FromArgb(0, 128, 128), 157, btnEdit_Click); y += 42;
        Btn(btnDelete, "Delete", Color.FromArgb(180, 50, 50), Color.White, 12, btnDelete_Click); Btn(btnClear, "Clear", Color.White, Color.FromArgb(0, 128, 128), 157, btnClear_Click);
        AutoScaleDimensions = new SizeF(7F, 15F); AutoScaleMode = AutoScaleMode.Font; BackColor = Color.White; Controls.Add(pnlForm); Controls.Add(dgv); Controls.Add(txtSearch); Controls.Add(lblSearch); Controls.Add(lblTitle);
        Name = "PetsControl"; Size = new Size(1050, 620); Load += PetsControl_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit(); ((System.ComponentModel.ISupportInitialize)numWeight).EndInit(); pnlForm.ResumeLayout(false); pnlForm.PerformLayout(); ResumeLayout(false); PerformLayout();
    }
}