using PawsAndPulseMedicalCare.Models;
using PawsAndPulseMedicalCare.Services;
using ClientRequest = PawsAndPulseMedicalCare.Models.Request;

namespace PawsAndPulseMedicalCare.Controls;

public partial class RequestsControl : UserControl
{
    private List<ClientRequest> _all = new();
    private List<Owner> _owners = new();
    private List<Pet> _pets = new();
    private long? _selectedId;
    private bool _busy;

    public RequestsControl()
    {
        InitializeComponent();
        dgvRequests.EnableStatusChips("Status");
        cmbStatusFilter.SelectedIndex = 0;
    }

    private async void RequestsControl_Load(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadDataAsync();
    }

    private void txtSearch_TextChanged(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private void cmbStatusFilter_SelectedIndexChanged(object? sender, EventArgs e)
    {
        ApplyFilter();
    }

    private async Task LoadDataAsync()
    {
        SetBusy(true);
        lblSubtitle.Text = "Refreshing requests...";
        lblSubtitle.ForeColor = Theme.MutedText;

        try
        {
            var requestsTask = SupabaseService.Instance.Client.From<ClientRequest>().Get();
            var ownersTask = SupabaseService.Instance.Client.From<Owner>().Get();
            var petsTask = SupabaseService.Instance.Client.From<Pet>().Get();
            await Task.WhenAll(requestsTask, ownersTask, petsTask);

            _all = (await requestsTask).Models.OrderByDescending(r => r.CreatedAt).ToList();
            _owners = (await ownersTask).Models.ToList();
            _pets = (await petsTask).Models.ToList();

            ApplyFilter();

            int pending = _all.Count(r => string.Equals(r.Status, "Pending", StringComparison.OrdinalIgnoreCase));
            lblSubtitle.Text = $"Updated {DateTime.Now:h:mm tt} · {pending} pending of {_all.Count} requests.";
            lblSubtitle.ForeColor = Theme.MutedText;
        }
        catch (Exception ex)
        {
            lblSubtitle.Text = "Failed to load requests.";
            lblSubtitle.ForeColor = Theme.Danger;
            lblStatus.Text = "Failed to load requests.";
            lblStatus.ForeColor = Theme.Danger;
            MessageBox.Show($"Failed to load requests: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void ApplyFilter()
    {
        string query = txtSearch.Text.Trim();
        string? statusFilter = cmbStatusFilter.SelectedItem as string;
        bool allStatuses = string.IsNullOrWhiteSpace(statusFilter) ||
            string.Equals(statusFilter, "All statuses", StringComparison.OrdinalIgnoreCase);

        var filtered = _all
            .Where(r => allStatuses || string.Equals(r.Status, statusFilter, StringComparison.OrdinalIgnoreCase))
            .Where(r => MatchesSearch(r, query))
            .ToList();

        long? preferredId = _selectedId;

        dgvRequests.DataSource = null;
        dgvRequests.DataSource = filtered.Select(r => new
        {
            r.RequestId,
            Owner = OwnerName(r.OwnerId),
            Pet = PetName(r.PetId),
            Type = r.RequestType,
            r.Status,
            Created = r.CreatedAt == default ? "" : r.CreatedAt.ToLocalTime().ToString("MMM d, h:mm tt"),
            r.Details,
            Response = r.AdminResponse ?? ""
        }).ToList();

        SetEmptyState(filtered.Count == 0);
        string totalNoun = _all.Count == 1 ? "request" : "requests";
        lblFilterCount.Text = $"{filtered.Count} of {_all.Count} {totalNoun}";

        if (filtered.Count == 0)
        {
            ClearEditor();
            return;
        }

        ClientRequest target = filtered.FirstOrDefault(r => r.RequestId == preferredId) ?? filtered[0];
        if (!SelectRowById(target.RequestId))
        {
            PopulateEditor(target);
        }
    }

    private bool MatchesSearch(ClientRequest request, string query)
    {
        if (string.IsNullOrWhiteSpace(query))
        {
            return true;
        }

        return OwnerName(request.OwnerId).Contains(query, StringComparison.OrdinalIgnoreCase) ||
            PetName(request.PetId).Contains(query, StringComparison.OrdinalIgnoreCase) ||
            request.RequestType.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            request.Details.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            request.Status.Contains(query, StringComparison.OrdinalIgnoreCase) ||
            (request.AdminResponse ?? string.Empty).Contains(query, StringComparison.OrdinalIgnoreCase);
    }

    private void dgvRequests_SelectionChanged(object? sender, EventArgs e)
    {
        if (dgvRequests.CurrentRow?.Cells["RequestId"].Value is long id)
        {
            ClientRequest? request = _all.FirstOrDefault(r => r.RequestId == id);
            if (request is not null)
            {
                PopulateEditor(request);
            }
        }
    }

    private bool SelectRowById(long requestId)
    {
        foreach (DataGridViewRow row in dgvRequests.Rows)
        {
            if (row.Cells["RequestId"].Value is long rowId && rowId == requestId)
            {
                dgvRequests.CurrentCell = row.Cells["Owner"];
                row.Selected = true;
                return true;
            }
        }

        return false;
    }

    private void PopulateEditor(ClientRequest request)
    {
        _selectedId = request.RequestId;
        lblSelected.Text = $"Request #{request.RequestId} · {OwnerName(request.OwnerId)}";

        string created = request.CreatedAt == default
            ? "Unknown date"
            : request.CreatedAt.ToLocalTime().ToString("MMM d, yyyy h:mm tt");
        txtDetails.Text = $"{request.RequestType} · {PetName(request.PetId)}\r\nCreated {created}\r\n\r\n{request.Details}";
        txtResponse.Text = request.AdminResponse ?? string.Empty;

        cmbStatus.SelectedItem = request.Status;
        if (cmbStatus.SelectedIndex < 0 && !string.IsNullOrWhiteSpace(request.Status))
        {
            cmbStatus.Items.Add(request.Status);
            cmbStatus.SelectedItem = request.Status;
        }

        lblStatus.Text = $"Reviewing request #{request.RequestId}.";
        lblStatus.ForeColor = Theme.MutedText;
        UpdateEditorState();
    }

    private void ClearEditor()
    {
        _selectedId = null;
        lblSelected.Text = "Select a request";
        txtDetails.Clear();
        txtResponse.Clear();
        cmbStatus.SelectedIndex = -1;
        lblStatus.Text = "No request selected.";
        lblStatus.ForeColor = Theme.MutedText;
        UpdateEditorState();
    }

    private async void btnSave_Click(object? sender, EventArgs e)
    {
        if (_selectedId == null)
        {
            MessageBox.Show("Select a request first.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        if (cmbStatus.SelectedItem is not string status)
        {
            MessageBox.Show("Select a status.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        ClientRequest? request = _all.FirstOrDefault(r => r.RequestId == _selectedId.Value);
        if (request is null)
        {
            MessageBox.Show("The selected request is no longer available.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Warning);
            return;
        }

        try
        {
            SetBusy(true);
            request.Status = status;
            request.AdminResponse = string.IsNullOrWhiteSpace(txtResponse.Text) ? null : txtResponse.Text.Trim();
            if (!string.Equals(status, "Pending", StringComparison.OrdinalIgnoreCase))
            {
                request.RespondedAt = DateTime.UtcNow;
                request.RespondedBy = Session.Current?.UserId;
            }

            await SupabaseService.Instance.Client.From<ClientRequest>().Update(request);
            await LoadDataAsync();
            lblStatus.Text = "Request updated.";
            lblStatus.ForeColor = Theme.Success;
            MessageBox.Show("Request updated.", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
        catch (Exception ex)
        {
            lblStatus.Text = "Failed to update request.";
            lblStatus.ForeColor = Theme.Danger;
            MessageBox.Show($"Failed to update request: {ex.Message}", AppConfig.AppName, MessageBoxButtons.OK, MessageBoxIcon.Error);
        }
        finally
        {
            SetBusy(false);
        }
    }

    private void SetEmptyState(bool isEmpty)
    {
        dgvRequests.Visible = !isEmpty;
        lblEmpty.Visible = isEmpty;

        if (isEmpty && lblEmpty.Parent is not null)
        {
            lblEmpty.Bounds = lblEmpty.Parent.ClientRectangle;
            lblEmpty.BringToFront();
        }
        else if (!isEmpty && dgvRequests.Parent is not null)
        {
            dgvRequests.Bounds = dgvRequests.Parent.ClientRectangle;
            dgvRequests.BringToFront();
        }
    }

    private void SetBusy(bool busy)
    {
        _busy = busy;
        Cursor = busy ? Cursors.WaitCursor : Cursors.Default;
        txtSearch.Enabled = !busy;
        cmbStatusFilter.Enabled = !busy;
        dgvRequests.Enabled = !busy;
        btnRefresh.Enabled = !busy;
        btnRefresh.Text = busy ? "Loading..." : "Refresh";
        UpdateEditorState();
    }

    private void UpdateEditorState()
    {
        bool canEdit = _selectedId.HasValue && !_busy;
        cmbStatus.Enabled = canEdit;
        txtResponse.ReadOnly = !canEdit;
        txtResponse.BackColor = canEdit ? Theme.CardBackground : Theme.HeaderBackground;
        btnSave.Enabled = canEdit;
    }

    private string OwnerName(long id) => _owners.FirstOrDefault(o => o.OwnerId == id)?.FullName ?? $"Owner {id}";

    private string PetName(long? id) => id.HasValue
        ? _pets.FirstOrDefault(p => p.PetId == id.Value)?.Name ?? $"Pet {id.Value}"
        : "-";
}
