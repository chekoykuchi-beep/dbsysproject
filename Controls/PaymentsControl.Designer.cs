namespace PawsAndPulseMedicalCare.Controls;

partial class PaymentsControl
{
    private System.ComponentModel.IContainer components = null;
    private Label lblTitle,lblSearch,l1,l2,l3,l4; private TextBox txtSearch; private ComboBox cmbAppointment,cmbMethod,cmbStatus; private NumericUpDown numAmount; private CheckBox chkDate; private DateTimePicker dtpDate;
    private DataGridView dgv; private Panel pnlForm; private Button btnAdd,btnEdit,btnDelete,btnClear;
    protected override void Dispose(bool d){ if(d&&components!=null) components.Dispose(); base.Dispose(d); }
    private void InitializeComponent()
    {
        lblTitle=new Label(); lblSearch=new Label(); txtSearch=new TextBox(); dgv=new DataGridView(); pnlForm=new Panel();
        l1=new Label(); l2=new Label(); l3=new Label(); l4=new Label(); cmbAppointment=new ComboBox(); numAmount=new NumericUpDown(); cmbMethod=new ComboBox(); cmbStatus=new ComboBox(); chkDate=new CheckBox(); dtpDate=new DateTimePicker();
        btnAdd=new Button(); btnEdit=new Button(); btnDelete=new Button(); btnClear=new Button();
        ((System.ComponentModel.ISupportInitialize)dgv).BeginInit(); ((System.ComponentModel.ISupportInitialize)numAmount).BeginInit(); pnlForm.SuspendLayout(); SuspendLayout();
        lblTitle.AutoSize=true; lblTitle.Font=new Font("Segoe UI",20F,FontStyle.Bold); lblTitle.ForeColor=Color.FromArgb(0,128,128); lblTitle.Location=new Point(10,10); lblTitle.Text="Payments";
        lblSearch.AutoSize=true; lblSearch.Location=new Point(12,60); lblSearch.Text="Search:"; txtSearch.Location=new Point(70,57); txtSearch.Size=new Size(300,23); txtSearch.TextChanged+=txtSearch_TextChanged;
        dgv.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Left|AnchorStyles.Right; dgv.Location=new Point(10,95); dgv.Size=new Size(700,500); dgv.ReadOnly=true; dgv.MultiSelect=false; dgv.SelectionMode=DataGridViewSelectionMode.FullRowSelect; dgv.AutoSizeColumnsMode=DataGridViewAutoSizeColumnsMode.Fill; dgv.BackgroundColor=Color.White; dgv.BorderStyle=BorderStyle.None; dgv.RowHeadersVisible=false; dgv.AllowUserToAddRows=false; dgv.SelectionChanged+=dgv_SelectionChanged;
        pnlForm.Anchor=AnchorStyles.Top|AnchorStyles.Bottom|AnchorStyles.Right; pnlForm.BackColor=Color.FromArgb(245,247,250); pnlForm.Location=new Point(720,95); pnlForm.Size=new Size(320,500);
        int y=10; void AddL(Label l,string t){ l.Text=t; l.Location=new Point(12,y); l.AutoSize=true; y+=22; pnlForm.Controls.Add(l); }
        AddL(l1,"Appointment"); cmbAppointment.Location=new Point(12,y); cmbAppointment.Size=new Size(280,23); cmbAppointment.DropDownStyle=ComboBoxStyle.DropDownList; y+=38; pnlForm.Controls.Add(cmbAppointment);
        AddL(l2,"Amount"); numAmount.Location=new Point(12,y); numAmount.Size=new Size(280,23); numAmount.DecimalPlaces=2; numAmount.Maximum=1000000; numAmount.ThousandsSeparator=true; y+=38; pnlForm.Controls.Add(numAmount);
        AddL(l3,"Payment Method"); cmbMethod.Location=new Point(12,y); cmbMethod.Size=new Size(280,23); cmbMethod.DropDownStyle=ComboBoxStyle.DropDownList; cmbMethod.Items.AddRange(new object[]{"Cash","Card","GCash","Bank Transfer","Other"}); y+=38; pnlForm.Controls.Add(cmbMethod);
        AddL(l4,"Payment Status"); cmbStatus.Location=new Point(12,y); cmbStatus.Size=new Size(280,23); cmbStatus.DropDownStyle=ComboBoxStyle.DropDownList; cmbStatus.Items.AddRange(new object[]{"Paid","Unpaid","Refunded","Partial"}); y+=38; pnlForm.Controls.Add(cmbStatus);
        chkDate.Text="Has Payment Date"; chkDate.Location=new Point(12,y); chkDate.AutoSize=true; chkDate.CheckedChanged+=chkDate_CheckedChanged; y+=28; pnlForm.Controls.Add(chkDate);
        dtpDate.Location=new Point(12,y); dtpDate.Size=new Size(280,23); dtpDate.Format=DateTimePickerFormat.Custom; dtpDate.CustomFormat="yyyy-MM-dd HH:mm"; dtpDate.ShowUpDown=true; dtpDate.Enabled=false; y+=45; pnlForm.Controls.Add(dtpDate);
        void Btn(Button b,string t,Color bg,Color fg,int bx,EventHandler clk){ b.Text=t; b.Location=new Point(bx,y); b.Size=new Size(135,34); b.FlatStyle=FlatStyle.Flat; b.FlatAppearance.BorderSize= bg==Color.White?1:0; b.FlatAppearance.BorderColor=Color.FromArgb(0,128,128); b.BackColor=bg; b.ForeColor=fg; b.Click+=clk; pnlForm.Controls.Add(b); }
        Btn(btnAdd,"Add",Color.FromArgb(0,128,128),Color.White,12,btnAdd_Click); Btn(btnEdit,"Edit",Color.White,Color.FromArgb(0,128,128),157,btnEdit_Click); y+=42;
        Btn(btnDelete,"Delete",Color.FromArgb(180,50,50),Color.White,12,btnDelete_Click); Btn(btnClear,"Clear",Color.White,Color.FromArgb(0,128,128),157,btnClear_Click);
        AutoScaleDimensions=new SizeF(7F,15F); AutoScaleMode=AutoScaleMode.Font; BackColor=Color.White; Controls.Add(pnlForm); Controls.Add(dgv); Controls.Add(txtSearch); Controls.Add(lblSearch); Controls.Add(lblTitle);
        Name="PaymentsControl"; Size=new Size(1050,620); Load+=PaymentsControl_Load;
        ((System.ComponentModel.ISupportInitialize)dgv).EndInit(); ((System.ComponentModel.ISupportInitialize)numAmount).EndInit(); pnlForm.ResumeLayout(false); pnlForm.PerformLayout(); ResumeLayout(false); PerformLayout();
    }
}