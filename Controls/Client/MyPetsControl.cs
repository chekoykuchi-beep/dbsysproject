using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;

namespace PawsAndPulseMedicalCare.Controls.Client;

public class MyPetsControl : UserControl
{
    private List<Pet> _all = new();
    private long? _selectedId;

    private readonly StyledDataGridView _dgv = new();
    private readonly SearchBox _txtSearch = new();
    private readonly TextBox _txtName = new();
    private readonly TextBox _txtSpecies = new();
    private readonly TextBox _txtBreed = new();
    private readonly ComboBox _cmbSex = new();
    private readonly DateTimePicker _dtpBirth = new();
    private readonly NumericUpDown _numWeight = new();
    private readonly Label _lblStatus = new();
    private readonly RoundedPanel _pnlForm = new();
    private readonly Button _btnAdd = new PrimaryButton();
    private readonly Button _btnEdit = new SecondaryButton();
    private readonly Button _btnDelete = new DangerButton();
    private readonly Button _btnClear = new SecondaryButton();
    private readonly Panel _pnlStatusHost = new();

    public MyPetsControl()
    {
        InitializeUi();
    }

    private void InitializeUi()
    {
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        Dock = DockStyle.Fill;
        BackColor = Theme.PageBackground;
        Font = Theme.BodyFont;
        Size = new Size(1050, 620);
        DoubleBuffered = true;

        TableLayoutPanel rootLayout = new()
        {
            BackColor = Theme.PageBackground,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = "rootLayout",
            RowCount = 2
        };
        rootLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        rootLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        TableLayoutPanel headerLayout = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoSize = true,
            AutoSizeMode = AutoSizeMode.GrowAndShrink,
            BackColor = Theme.PageBackground,
            ColumnCount = 1,
            Margin = new Padding(0, 0, 0, 12),
            Name = "headerLayout",
            RowCount = 2
        };
        headerLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
        headerLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));

        Label lblTitle = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoSize = true,
            Font = Theme.PageTitleFont,
            ForeColor = Theme.Text,
            Margin = new Padding(0),
            Text = "My Pets",
            UseMnemonic = false
        };

        Label lblInfo = new()
        {
            Anchor = AnchorStyles.Left | AnchorStyles.Right,
            AutoSize = true,
            Font = Theme.BodyFont,
            ForeColor = Theme.MutedText,
            Margin = new Padding(0, 2, 0, 0),
            Text = "Keep your pets' profiles complete so bookings and records stay accurate.",
            UseMnemonic = false
        };

        headerLayout.Controls.Add(lblTitle, 0, 0);
        headerLayout.Controls.Add(lblInfo, 0, 1);

        TableLayoutPanel contentLayout = new()
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = "contentLayout",
            RowCount = 1
        };
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 66F));
        contentLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 34F));
        contentLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));

        RoundedPanel cardList = new()
        {
            BackColor = Theme.CardBackground,
            BorderColor = Theme.Border,
            BorderWidth = 1,
            CornerRadius = 12,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 0, 12, 0),
            Name = "cardList",
            Padding = new Padding(20)
        };

        TableLayoutPanel listLayout = new()
        {
            BackColor = Theme.CardBackground,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = "listLayout",
            RowCount = 3
        };
        listLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 46F));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        listLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 24F));

        _txtSearch.BackColor = Theme.CardBackground;
        _txtSearch.Dock = DockStyle.Fill;
        _txtSearch.Name = "txtSearch";
        _txtSearch.Margin = new Padding(0, 0, 0, 8);
        _txtSearch.PlaceholderText = "Search pets by name, species, or breed...";
        _txtSearch.TextChanged += (_, _) => ApplyFilter();

        _dgv.AllowUserToAddRows = false;
        _dgv.AllowUserToDeleteRows = false;
        _dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        _dgv.Dock = DockStyle.Fill;
        _dgv.Margin = new Padding(0);
        _dgv.MultiSelect = false;
        _dgv.Name = "dgv";
        _dgv.ReadOnly = true;
        _dgv.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        _dgv.SelectionChanged += Dgv_SelectionChanged;

        _pnlStatusHost.BackColor = Theme.CardBackground;
        _pnlStatusHost.Dock = DockStyle.Fill;
        _pnlStatusHost.Margin = new Padding(0);
        _pnlStatusHost.Name = "pnlStatusHost";
        _lblStatus.AutoSize = true;
        _lblStatus.Font = Theme.CaptionFont;
        _lblStatus.ForeColor = Theme.MutedText;
        _lblStatus.Location = new Point(0, 4);
        _lblStatus.UseMnemonic = false;
        _pnlStatusHost.Controls.Add(_lblStatus);

        listLayout.Controls.Add(_txtSearch, 0, 0);
        listLayout.Controls.Add(_dgv, 0, 1);
        listLayout.Controls.Add(_pnlStatusHost, 0, 2);
        cardList.Controls.Add(listLayout);

        _pnlForm.BackColor = Theme.CardBackground;
        _pnlForm.BorderColor = Theme.Border;
        _pnlForm.BorderWidth = 1;
        _pnlForm.CornerRadius = 12;
        _pnlForm.Dock = DockStyle.Fill;
        _pnlForm.Margin = new Padding(0);
        _pnlForm.Name = "pnlForm";
        _pnlForm.Padding = new Padding(16);

        TableLayoutPanel formLayout = new()
        {
            BackColor = Theme.CardBackground,
            ColumnCount = 1,
            Dock = DockStyle.Fill,
            Margin = new Padding(0),
            Name = "formLayout",
            RowCount = 13
        };
        formLayout.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));

        void AddField(string labelText, Control input)
        {
            int row = formLayout.RowStyles.Count;
            formLayout.RowStyles.Add(new RowStyle(SizeType.AutoSize));
            formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 36F));
            formLayout.Controls.Add(new Label
            {
                Anchor = AnchorStyles.Left | AnchorStyles.Right,
                AutoSize = true,
                Font = Theme.FieldLabelFont,
                ForeColor = Theme.Text,
                Margin = new Padding(0, 0, 0, 2),
                Text = labelText,
                UseMnemonic = false
            }, 0, row);
            input.Anchor = AnchorStyles.Left | AnchorStyles.Right;
            input.Margin = new Padding(0, 2, 0, 4);
            formLayout.Controls.Add(input, 0, row + 1);
        }

        foreach (TextBox textBox in new[] { _txtName, _txtSpecies, _txtBreed })
        {
            textBox.BackColor = Theme.CardBackground;
            textBox.BorderStyle = BorderStyle.FixedSingle;
            textBox.Font = Theme.BodyFont;
            textBox.ForeColor = Theme.Text;
        }

        _cmbSex.BackColor = Theme.CardBackground;
        _cmbSex.DropDownStyle = ComboBoxStyle.DropDownList;
        _cmbSex.FlatStyle = FlatStyle.Flat;
        _cmbSex.Font = Theme.BodyFont;
        _cmbSex.ForeColor = Theme.Text;
        _cmbSex.Items.AddRange(new object[] { "Male", "Female", "Unknown" });

        _dtpBirth.Font = Theme.BodyFont;
        _dtpBirth.Format = DateTimePickerFormat.Short;

        _numWeight.BackColor = Theme.CardBackground;
        _numWeight.BorderStyle = BorderStyle.FixedSingle;
        _numWeight.DecimalPlaces = 2;
        _numWeight.Font = Theme.BodyFont;
        _numWeight.ForeColor = Theme.Text;
        _numWeight.Increment = 0.1m;
        _numWeight.Maximum = 500m;
        _numWeight.Minimum = 0.01m;
        _numWeight.Value = 1m;

        AddField("Name", _txtName);
        AddField("Species", _txtSpecies);
        AddField("Breed", _txtBreed);
        AddField("Sex", _cmbSex);
        AddField("Birth Date", _dtpBirth);
        AddField("Weight (kg)", _numWeight);

        TableLayoutPanel actions = new()
        {
            ColumnCount = 2,
            Dock = DockStyle.Fill,
            Margin = new Padding(0, 4, 0, 0),
            Name = "pnlActions",
            RowCount = 2
        };
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actions.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        actions.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));

        _btnAdd.Text = "Add";
        _btnEdit.Text = "Update";
        _btnDelete.Text = "Delete";
        _btnClear.Text = "Clear";
        _btnAdd.Dock = DockStyle.Fill;
        _btnEdit.Dock = DockStyle.Fill;
        _btnDelete.Dock = DockStyle.Fill;
        _btnClear.Dock = DockStyle.Fill;
        _btnAdd.Margin = new Padding(0, 0, 4, 4);
        _btnEdit.Margin = new Padding(4, 0, 0, 4);
        _btnDelete.Margin = new Padding(0, 4, 4, 0);
        _btnClear.Margin = new Padding(4, 4, 0, 0);
        _btnAdd.Click += BtnAdd_Click;
        _btnEdit.Click += BtnEdit_Click;
        _btnDelete.Click += BtnDelete_Click;
        _btnClear.Click += (_, _) => ClearForm();
        actions.Controls.Add(_btnAdd, 0, 0);
        actions.Controls.Add(_btnEdit, 1, 0);
        actions.Controls.Add(_btnDelete, 0, 1);
        actions.Controls.Add(_btnClear, 1, 1);

        int actionRow = formLayout.RowStyles.Count;
        formLayout.RowStyles.Add(new RowStyle(SizeType.Absolute, 84F));
        formLayout.Controls.Add(actions, 0, actionRow);
        _pnlForm.Controls.Add(formLayout);

        contentLayout.Controls.Add(cardList, 0, 0);
        contentLayout.Controls.Add(_pnlForm, 1, 0);
        rootLayout.Controls.Add(headerLayout, 0, 0);
        rootLayout.Controls.Add(contentLayout, 0, 1);
        Controls.Add(rootLayout);

        Load += MyPetsControl_Load;
    }

    private async void MyPetsControl_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async Task LoadDataAsync()
    {
        var ownerId = Session.OwnerId;
        if (ownerId == null)
        {
            _lblStatus.Text = "Client owner profile not found. Please sign in again.";
            return;
        }

        try
        {
            SetBusy(true);
            var res = await SupabaseService.Instance.Client.From<Pet>().Where(p => p.OwnerId == ownerId.Value).Get();
            _all = res.Models.OrderBy(p => p.Name).ToList();
            ApplyFilter();
            _lblStatus.Text = _all.Count == 0 ? "No pets yet. Add your first pet." : $"Last updated: {DateTime.Now:HH:mm:ss}";
        }
        catch (Exception ex)
        {
            _lblStatus.Text = "Failed to load pets.";
            MessageBox.Show($"Failed to load pets: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally { SetBusy(false); }
    }

    private void ApplyFilter()
    {
        var q = _txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q)
            ? _all
            : _all.Where(p =>
                p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Species.Contains(q, StringComparison.OrdinalIgnoreCase) ||
                p.Breed.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();

        _dgv.DataSource = null;
        _dgv.DataSource = filtered.Select(p => new
        {
            p.PetId,
            p.Name,
            p.Species,
            p.Breed,
            p.Sex,
            BirthDate = p.BirthDate.ToString("yyyy-MM-dd"),
            Weight = p.WeightKg
        }).ToList();
        if (_dgv.Columns["PetId"] is { } c)
        {
            c.HeaderText = "ID";
            c.Visible = false;
        }
    }

    private void Dgv_SelectionChanged(object? sender, EventArgs e)
    {
        if (_dgv.CurrentRow?.Cells["PetId"].Value is long id)
        {
            var p = _all.FirstOrDefault(x => x.PetId == id);
            if (p == null) return;
            _selectedId = p.PetId;
            _txtName.Text = p.Name;
            _txtSpecies.Text = p.Species;
            _txtBreed.Text = p.Breed;
            _cmbSex.SelectedItem = p.Sex;
            _dtpBirth.Value = p.BirthDate == default ? DateTime.Today : p.BirthDate;
            _numWeight.Value = p.WeightKg > 0 ? p.WeightKg : 0.01m;
        }
    }

    private void ClearForm()
    {
        _selectedId = null;
        _txtName.Clear();
        _txtSpecies.Clear();
        _txtBreed.Clear();
        _cmbSex.SelectedIndex = -1;
        _dtpBirth.Value = DateTime.Today;
        _numWeight.Value = 1m;
        _dgv.ClearSelection();
    }

    private bool ValidateInputs(out string message)
    {
        if (string.IsNullOrWhiteSpace(_txtName.Text)) { message = "Pet name is required."; return false; }
        if (string.IsNullOrWhiteSpace(_txtSpecies.Text)) { message = "Species is required."; return false; }
        if (string.IsNullOrWhiteSpace(_txtBreed.Text)) { message = "Breed is required."; return false; }
        if (_cmbSex.SelectedItem is not string) { message = "Select sex."; return false; }
        if (_dtpBirth.Value.Date > DateTime.Today) { message = "Birth date cannot be in the future."; return false; }
        if (_numWeight.Value <= 0) { message = "Weight must be greater than 0."; return false; }
        message = string.Empty;
        return true;
    }

    private async void BtnAdd_Click(object? sender, EventArgs e)
    {
        var ownerId = Session.OwnerId;
        if (ownerId == null) { MessageBox.Show("Client session not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            SetBusy(true);
            var pet = new Pet
            {
                OwnerId = ownerId.Value,
                Name = _txtName.Text.Trim(),
                Species = _txtSpecies.Text.Trim(),
                Breed = _txtBreed.Text.Trim(),
                Sex = (string)_cmbSex.SelectedItem!,
                BirthDate = _dtpBirth.Value.Date,
                WeightKg = _numWeight.Value
            };
            await SupabaseService.Instance.Client.From<Pet>().Insert(pet);
            await LoadDataAsync();
            ClearForm();
            MessageBox.Show("Pet added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to add pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private async void BtnEdit_Click(object? sender, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select a pet to update.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }

        try
        {
            SetBusy(true);
            var pet = _all.First(p => p.PetId == _selectedId.Value);
            pet.Name = _txtName.Text.Trim();
            pet.Species = _txtSpecies.Text.Trim();
            pet.Breed = _txtBreed.Text.Trim();
            pet.Sex = (string)_cmbSex.SelectedItem!;
            pet.BirthDate = _dtpBirth.Value.Date;
            pet.WeightKg = _numWeight.Value;
            await SupabaseService.Instance.Client.From<Pet>().Update(pet);
            await LoadDataAsync();
            MessageBox.Show("Pet updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to update pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private async void BtnDelete_Click(object? sender, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select a pet to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete this pet? Related records may block deletion.", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;

        try
        {
            SetBusy(true);
            await SupabaseService.Instance.Client.From<Pet>().Delete(_all.First(p => p.PetId == _selectedId.Value));
            await LoadDataAsync();
            ClearForm();
            MessageBox.Show("Pet deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex) { MessageBox.Show($"Failed to delete pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private void SetBusy(bool busy)
    {
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        _pnlForm.Enabled = !busy;
        _dgv.Enabled = !busy;
        _txtSearch.Enabled = !busy;
    }
}
