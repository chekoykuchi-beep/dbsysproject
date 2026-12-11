using System.Runtime.CompilerServices;

namespace PawsAndPulseMedicalCare.Controls;

/// <summary>
/// DataGridView with the app's flat table styling. Existing grids can use
/// StyledDataGridView.Apply(grid) without changing their declared type.
/// </summary>
public class StyledDataGridView : DataGridView
{
    private static readonly ConditionalWeakTable<DataGridView, GridState> States = new();

    public StyledDataGridView()
    {
        DoubleBuffered = true;
        Apply(this);
    }

    /// <summary>Applies the shared table style. Safe to call on existing grids.</summary>
    public static void Apply(DataGridView grid)
    {
        grid.SuspendLayout();
        try
        {
            grid.BackgroundColor = Theme.CardBackground;
            grid.BorderStyle = BorderStyle.None;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.None;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.GridColor = Theme.Border;
            grid.RowHeadersVisible = false;
            grid.AllowUserToAddRows = false;
            grid.AllowUserToDeleteRows = false;
            grid.AllowUserToResizeRows = false;
            grid.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            grid.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            grid.MultiSelect = false;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            grid.ColumnHeadersHeight = Theme.Scale(grid, 42);
            grid.RowTemplate.Height = Theme.Scale(grid, 40);

            DataGridViewCellStyle cells = grid.DefaultCellStyle;
            cells.BackColor = Theme.CardBackground;
            cells.ForeColor = Theme.Text;
            cells.SelectionBackColor = Theme.TealTintStrong;
            cells.SelectionForeColor = Theme.Text;
            cells.Font = Theme.BodyFont;
            cells.Padding = new Padding(Theme.Scale(grid, 8), 0, Theme.Scale(grid, 8), 0);
            cells.WrapMode = DataGridViewTriState.False;

            DataGridViewCellStyle alternating = grid.AlternatingRowsDefaultCellStyle;
            alternating.BackColor = Theme.AlternateRow;
            alternating.ForeColor = Theme.Text;
            alternating.SelectionBackColor = Theme.TealTintStrong;
            alternating.SelectionForeColor = Theme.Text;
            alternating.Font = Theme.BodyFont;
            alternating.Padding = new Padding(Theme.Scale(grid, 8), 0, Theme.Scale(grid, 8), 0);
            alternating.WrapMode = DataGridViewTriState.False;

            DataGridViewCellStyle headers = grid.ColumnHeadersDefaultCellStyle;
            headers.BackColor = Theme.HeaderBackground;
            headers.ForeColor = Theme.MutedText;
            headers.SelectionBackColor = Theme.HeaderBackground;
            headers.SelectionForeColor = Theme.MutedText;
            headers.Font = Theme.TableHeaderFont;
            headers.Alignment = DataGridViewContentAlignment.MiddleLeft;
            headers.Padding = new Padding(Theme.Scale(grid, 8), 0, Theme.Scale(grid, 8), 0);
            headers.WrapMode = DataGridViewTriState.False;

            GridState state = GetState(grid);
            if (!state.EventsAttached)
            {
                state.EventsAttached = true;
                grid.CellPainting += (_, e) => PaintStatusCell(grid, state, e);
                grid.CellMouseEnter += (_, e) => OnCellMouseEnter(grid, state, e);
                grid.CellMouseLeave += (_, e) => OnCellMouseLeave(grid, state);
            }
        }
        finally
        {
            grid.ResumeLayout();
        }
    }

    /// <summary>Draws rounded status chips in the named columns.</summary>
    public void EnableStatusChips(params string[] columnNames) =>
        EnableStatusChips(this, columnNames);

    /// <summary>Draws rounded status chips in the named columns of an existing grid.</summary>
    public static void EnableStatusChips(DataGridView grid, params string[] columnNames)
    {
        GridState state = GetState(grid);
        foreach (string name in columnNames)
        {
            if (!string.IsNullOrWhiteSpace(name))
            {
                state.StatusColumns.Add(name);
            }
        }

        grid.Invalidate();
    }

    private static GridState GetState(DataGridView grid) => States.GetOrCreateValue(grid);

    private static void PaintStatusCell(DataGridView grid, GridState state, DataGridViewCellPaintingEventArgs e)
    {
        if (e.RowIndex < 0 || e.ColumnIndex < 0) return;

        DataGridViewColumn? column = grid.Columns[e.ColumnIndex];
        if (column is null || !state.StatusColumns.Contains(column.Name)) return;

        Graphics? graphics = e.Graphics;
        if (graphics is null) return;

        e.PaintBackground(e.ClipBounds, true);

        string text = Convert.ToString(e.FormattedValue) ?? string.Empty;
        if (string.IsNullOrWhiteSpace(text))
        {
            e.Handled = true;
            return;
        }

        Theme.StatusPalette palette = Theme.GetStatusPalette(text);
        Size measured = TextRenderer.MeasureText(
            text,
            Theme.ChipFont,
            new Size(int.MaxValue, int.MaxValue),
            TextFormatFlags.NoPadding | TextFormatFlags.NoPrefix);

        int horizontalPadding = Theme.Scale(grid, 10);
        int verticalPadding = Theme.Scale(grid, 6);
        int chipWidth = Math.Min(
            measured.Width + horizontalPadding * 2,
            Math.Max(0, e.CellBounds.Width - Theme.Scale(grid, 12)));
        int chipHeight = Math.Min(
            Math.Max(measured.Height + verticalPadding * 2, Theme.Scale(grid, 24)),
            Math.Max(0, e.CellBounds.Height - Theme.Scale(grid, 8)));

        if (chipWidth <= 0 || chipHeight <= 0)
        {
            e.Handled = true;
            return;
        }

        Rectangle chip = new(
            e.CellBounds.Left + Theme.Scale(grid, 8),
            e.CellBounds.Top + (e.CellBounds.Height - chipHeight) / 2,
            chipWidth,
            chipHeight);

        Theme.DrawRounded(
            graphics,
            chip,
            chipHeight / 2,
            palette.Background,
            palette.Border);

        TextRenderer.DrawText(
            graphics,
            text,
            Theme.ChipFont,
            chip,
            palette.Foreground,
            TextFormatFlags.HorizontalCenter |
            TextFormatFlags.VerticalCenter |
            TextFormatFlags.EndEllipsis |
            TextFormatFlags.NoPrefix);

        e.Handled = true;
    }

    private static void OnCellMouseEnter(DataGridView grid, GridState state, DataGridViewCellEventArgs e)
    {
        if (e.RowIndex < 0 || e.RowIndex >= grid.Rows.Count) return;
        if (state.HoverRow == e.RowIndex) return;

        RestoreHoverRow(grid, state);
        state.HoverRow = e.RowIndex;

        DataGridViewRow row = grid.Rows[e.RowIndex];
        if (!row.Selected)
        {
            row.DefaultCellStyle.BackColor = Theme.HoverRow;
        }

        grid.InvalidateRow(e.RowIndex);
    }

    private static void OnCellMouseLeave(DataGridView grid, GridState state)
    {
        RestoreHoverRow(grid, state);
        state.HoverRow = -1;
    }

    private static void RestoreHoverRow(DataGridView grid, GridState state)
    {
        if (state.HoverRow < 0 || state.HoverRow >= grid.Rows.Count) return;

        DataGridViewRow row = grid.Rows[state.HoverRow];
        row.DefaultCellStyle.BackColor = state.HoverRow % 2 == 0
            ? Theme.CardBackground
            : Theme.AlternateRow;

        grid.InvalidateRow(state.HoverRow);
    }

    private sealed class GridState
    {
        public bool EventsAttached { get; set; }
        public int HoverRow { get; set; } = -1;
        public HashSet<string> StatusColumns { get; } = new(StringComparer.OrdinalIgnoreCase);
    }
}
