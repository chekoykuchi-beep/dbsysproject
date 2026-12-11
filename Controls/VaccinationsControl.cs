using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;


namespace PawsAndPulseMedicalCare.Controls;

public partial class VaccinationsControl : UserControl
{
    private List<Vaccination> _all = new(); private List<Pet> _pets = new(); private List<Veterinarian> _vets = new();
    private long? _selectedId;
    public VaccinationsControl() { InitializeComponent(); }
    private async void VaccinationsControl_Load(object? s, EventArgs e)
    {
        ApplyRolePermissions();
        await LoadDataAsync();
    }

    private void ApplyRolePermissions()
    {
        var isAdmin = Session.IsAdmin;
        var isVet = Session.IsVeterinarian;

        btnAdd.Visible = isAdmin || isVet;
        btnEdit.Visible = isAdmin || isVet;
        btnDelete.Visible = isAdmin;
        btnDelete.Enabled = isAdmin;
        cmbVet.Enabled = isAdmin;
    }
    private async Task LoadLookupsAsync(IReadOnlyList<Vaccination> visibleVaccinations)
    {
        var pets = await SupabaseService.Instance.Client.From<Pet>().Get();
        var vets = await SupabaseService.Instance.Client.From<Veterinarian>().Get();

        var petModels = pets.Models;
        var vetModels = vets.Models;

        if (Session.IsVeterinarian)
        {
            var appts = await SupabaseService.Instance.Client.From<Appointment>().Get();
            var petIds = appts.Models
                .Where(a => a.VetId == Session.VeterinarianId)
                .Select(a => a.PetId)
                .ToHashSet();
            petIds.UnionWith(visibleVaccinations.Select(v => v.PetId));

            petModels = petModels.Where(p => petIds.Contains(p.PetId)).ToList();
            vetModels = vetModels.Where(v => v.VetId == Session.VeterinarianId).ToList();
        }

        _pets = petModels.OrderBy(x => x.Name).ToList();
        _vets = vetModels.OrderBy(x => x.LastName).ToList();
        cmbPet.DataSource = _pets.Select(x => new { Id = x.PetId, Name = x.Name }).ToList(); cmbPet.DisplayMember = "Name"; cmbPet.ValueMember = "Id"; cmbPet.SelectedIndex = -1;
        cmbVet.DataSource = _vets.Select(x => new { Id = x.VetId, Name = x.FullName }).ToList(); cmbVet.DisplayMember = "Name"; cmbVet.ValueMember = "Id"; cmbVet.SelectedIndex = -1;
        if (Session.IsVeterinarian && Session.VeterinarianId.HasValue)
            cmbVet.SelectedValue = Session.VeterinarianId.Value;
    }
    private string PetName(long id) => _pets.FirstOrDefault(x => x.PetId == id)?.Name ?? id.ToString();
    private string VetName(long id) => _vets.FirstOrDefault(x => x.VetId == id)?.FullName ?? id.ToString();
    private async Task LoadDataAsync()
    {
        try
        {
            SetBusy(true);
            var res = await SupabaseService.Instance.Client.From<Vaccination>().Get();
            var visible = Session.IsVeterinarian
                ? res.Models.Where(v => v.VetId == Session.VeterinarianId)
                : res.Models;
            _all = visible.OrderByDescending(x => x.DateGiven).ToList();
            await LoadLookupsAsync(_all);
            ApplyFilter();
        }
        catch (Exception ex) { MessageBox.Show($"Failed to load vaccinations: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); }
        finally { SetBusy(false); }
    }
    private void ApplyFilter()
    {
        var q = txtSearch.Text.Trim();
        var filtered = string.IsNullOrWhiteSpace(q) ? _all : _all.Where(v => PetName(v.PetId).Contains(q, StringComparison.OrdinalIgnoreCase) || VetName(v.VetId).Contains(q, StringComparison.OrdinalIgnoreCase) || v.VaccineName.Contains(q, StringComparison.OrdinalIgnoreCase)).ToList();
        dgv.DataSource = null;
        dgv.DataSource = filtered.Select(v => new { v.VaccinationId, Pet = PetName(v.PetId), Veterinarian = VetName(v.VetId), v.VaccineName, DateGiven = v.DateGiven.ToString("yyyy-MM-dd"), NextDue = v.NextDueDate?.ToString("yyyy-MM-dd") }).ToList();
        if (dgv.Columns["VaccinationId"] is { } c) c.HeaderText = "ID";
    }
    private void txtSearch_TextChanged(object? s, EventArgs e) => ApplyFilter();
    private void dgv_SelectionChanged(object? s, EventArgs e)
    {
        if (dgv.CurrentRow?.Cells["VaccinationId"].Value is long id)
        {
            var v = _all.FirstOrDefault(x => x.VaccinationId == id); if (v == null) return;
            _selectedId = v.VaccinationId; cmbPet.SelectedValue = v.PetId; cmbVet.SelectedValue = v.VetId; txtVaccine.Text = v.VaccineName;
            dtpGiven.Value = v.DateGiven == default ? DateTime.Today : v.DateGiven; chkNextDue.Checked = v.NextDueDate.HasValue; dtpNextDue.Value = v.NextDueDate ?? DateTime.Today;
        }
    }
    private void chkNextDue_CheckedChanged(object? s, EventArgs e) => dtpNextDue.Enabled = chkNextDue.Checked;
    private void btnClear_Click(object? s, EventArgs e) { _selectedId = null; cmbPet.SelectedIndex = -1; cmbVet.SelectedIndex = -1; txtVaccine.Clear(); dtpGiven.Value = DateTime.Today; chkNextDue.Checked = false; dtpNextDue.Value = DateTime.Today; dgv.ClearSelection(); if (Session.IsVeterinarian && Session.VeterinarianId.HasValue) cmbVet.SelectedValue = Session.VeterinarianId.Value; }
    private bool ValidateInputs(out string msg)
    {
        if (Session.IsVeterinarian && !Session.VeterinarianId.HasValue) { msg = "Your account is not linked to a veterinarian record."; return false; }
        if (cmbPet.SelectedValue is not long) { msg = "Select a pet."; return false; }
        if (!Session.IsVeterinarian && cmbVet.SelectedValue is not long) { msg = "Select a veterinarian."; return false; }
        if (string.IsNullOrWhiteSpace(txtVaccine.Text)) { msg = "Vaccine name is required."; return false; }
        if (dtpGiven.Value.Date > DateTime.Today) { msg = "Date given cannot be in the future."; return false; }
        if (chkNextDue.Checked && dtpNextDue.Value.Date < dtpGiven.Value.Date) { msg = "Next due date cannot be before date given."; return false; }
        msg = ""; return true;
    }
    private Vaccination Build() => new() { PetId = (long)cmbPet.SelectedValue!, VetId = Session.IsVeterinarian ? Session.VeterinarianId!.Value : (long)cmbVet.SelectedValue!, VaccineName = txtVaccine.Text.Trim(), DateGiven = dtpGiven.Value.Date, NextDueDate = chkNextDue.Checked ? dtpNextDue.Value.Date : null };
    private async void btnAdd_Click(object? s, EventArgs e) { if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } try { SetBusy(true); await SupabaseService.Instance.Client.From<Vaccination>().Insert(Build()); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Vaccination added.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to add vaccination: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private async void btnEdit_Click(object? s, EventArgs e) { if (_selectedId == null) { MessageBox.Show("Select a vaccination to edit.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (!ValidateInputs(out var msg)) { MessageBox.Show(msg, AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } try { SetBusy(true); var v = _all.FirstOrDefault(x => x.VaccinationId == _selectedId.Value); if (v == null) { MessageBox.Show("Selected vaccination was not found.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (Session.IsVeterinarian && v.VetId != Session.VeterinarianId) { MessageBox.Show("You can only update your own vaccinations.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } var b = Build(); v.PetId = b.PetId; v.VetId = b.VetId; v.VaccineName = b.VaccineName; v.DateGiven = b.DateGiven; v.NextDueDate = b.NextDueDate; await SupabaseService.Instance.Client.From<Vaccination>().Update(v); await LoadDataAsync(); MessageBox.Show("Vaccination updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to update vaccination: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private async void btnDelete_Click(object? s, EventArgs e) { if (!Session.IsAdmin) { MessageBox.Show("Only administrators can delete vaccinations.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (_selectedId == null) { MessageBox.Show("Select a vaccination to delete.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning); return; } if (MessageBox.Show("Delete selected vaccination?", AppConfig.AppName, MessageBoxButtons.YesNo, MessageBoxIcon.Question) != DialogResult.Yes) return; try { SetBusy(true); await SupabaseService.Instance.Client.From<Vaccination>().Delete(_all.First(x => x.VaccinationId == _selectedId.Value)); await LoadDataAsync(); btnClear_Click(null, EventArgs.Empty); MessageBox.Show("Vaccination deleted.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information); } catch (Exception ex) { MessageBox.Show($"Failed to delete vaccination: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error); } finally { SetBusy(false); } }
    private void SetBusy(bool b) { Cursor = b ? Cursors.WaitCursor : Cursors.Default; pnlForm.Enabled = !b; dgv.Enabled = !b; txtSearch.Enabled = !b; }
}