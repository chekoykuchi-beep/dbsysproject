using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class PetsControl : UserControl
{
    private List<Pet> _all = new();
    private List<Owner> _owners = new();
    private long? _selectedId;
    public PetsControl() { InitializeComponent(); }
    private async void PetsControl_Load(object? s, EventArgs e)
    {
        ApplyRolePermissions();
        await LoadDataAsync();
    }

    private void ApplyRolePermissions()
    {
        var isAdmin = Session.IsAdmin;
        btnDelete.Visible = isAdmin;
        btnDelete.Enabled = isAdmin;
    }

    private async Task LoadOwnersAsync()
    {
        var res = await SupabaseService.Instance.Client.From<Owner>().Get();
        _owners = res.Models.OrderBy(o => o.LastName).ThenBy(o => o.FirstName).ToList();
        cmbOwner.DataSource = _owners.Select(o => new { Id = o.OwnerId, Name = o.FullName }).ToList();
        cmbOwner.DisplayMember = "Name"; cmbOwner.ValueMember = "Id"; cmbOwner.SelectedIndex = -1;
    }

    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            await LoadOwnersAsync();
            var res = await SupabaseService.Instance.Client.From<Pet>().Get();
            _all = res.Models.OrderBy(p => p.Name).ToList();
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load pets: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }

    private string OwnerName(long id) => _owners.FirstOrDefault(o => o.OwnerId == id)?.FullName ?? id.ToString();
    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(p =>
            p.Name.Contains(q, StringComparison.OrdinalIgnoreCase) || p.Species.Contains(q, StringComparison.OrdinalIgnoreCase) ||
            p.Breed.Contains(q, StringComparison.OrdinalIgnoreCase) || OwnerName(p.OwnerId).Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(p => new { p.PetId, Pet = p.Name, Owner = OwnerName(p.OwnerId), p.Species, p.Breed, p.Sex, BirthDate = p.BirthDate.ToString("yyyy-MM-dd"), WeightKg = p.WeightKg }).ToList();
        if (dgv.Columns["PetId"] is { } c) c.HeaderText = "ID";
    }

    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["PetId"].Value is long id)
        {
            var p = _all.FirstOrDefault(x => x.PetId == id); if (p == null) return;
            _selectedId = p.PetId; cmbOwner.SelectedValue = p.OwnerId; txtName.Text = p.Name; txtSpecies.Text = p.Species; txtBreed.Text = p.Breed;
            cmbSex.SelectedItem = p.Sex; dtpBirth.Value = p.BirthDate == default ? DateTime.Today : p.BirthDate; numWeight.Value = p.WeightKg > 0 ? p.WeightKg : 0.1m;
        }
    }
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; cmbOwner.SelectedIndex = -1; txtName.Clear(); txtSpecies.Clear(); txtBreed.Clear(); cmbSex.SelectedIndex = -1; dtpBirth.Value = DateTime.Today; numWeight.Value = 0.1m; dgv.ClearSelection(); }
    private bool ValidateInputs(out string msg)
    {
        if (cmbOwner.SelectedValue is not long) { msg = "Select an owner."; return false; }
        if (string.IsNullOrWhiteSpace(txtName.Text)) { msg = "Pet name is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtSpecies.Text)) { msg = "Species is required."; return false; }
        if (string.IsNullOrWhiteSpace(txtBreed.Text)) { msg = "Breed is required."; return false; }
        if (cmbSex.SelectedItem is not string) { msg = "Select sex."; return false; }
        if (dtpBirth.Value.Date > DateTime.Today) { msg = "Birth date cannot be in the future."; return false; }
        if (numWeight.Value <= 0) { msg = "Weight must be greater than 0."; return false; }
        msg = ""; return true;
    }
    private Pet Build() => new() { OwnerId = (long)cmbOwner.SelectedValue!, Name = txtName.Text.Trim(), Species = txtSpecies.Text.Trim(), Breed = txtBreed.Text.Trim(), Sex = cmbSex.SelectedItem!.ToString()!, BirthDate = dtpBirth.Value.Date, WeightKg = numWeight.Value };
    private async void btnAdd_Click(object? s, EventArgs e)
    {
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Pet>().Insert(Build()); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Pet added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to add pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnEdit_Click(object? s, EventArgs e)
    {
        if (_selectedId == null) { MessageBox.Show("Select a pet to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        try { SetBusy(true); var p = _all.First(x => x.PetId == _selectedId.Value); var b = Build(); p.OwnerId = b.OwnerId; p.Name = b.Name; p.Species = b.Species; p.Breed = b.Breed; p.Sex = b.Sex; p.BirthDate = b.BirthDate; p.WeightKg = b.WeightKg; await SupabaseService.Instance.Client.From<Pet>().Update(p); await LoadDataAsync(); MessageBox.Show("Pet updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to update pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private async void btnDelete_Click(object? s, EventArgs e)
    {
        if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete records.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (_selectedId == null) { MessageBox.Show("Select a pet to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; }
        if (MessageBox.Show("Delete selected pet? Related records may block deletion.", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return;
        try { SetBusy(true); await SupabaseService.Instance.Client.From<Pet>().Delete(_all.First(x => x.PetId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Pet deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); }
        catch (Exception ex) { MessageBox.Show($"Failed to delete pet: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}