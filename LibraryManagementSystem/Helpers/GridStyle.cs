using System.Drawing;
using System.Windows.Forms;

namespace LibraryManagementSystem.Helpers
{
    internal static class GridStyle
    {
        public static void Apply(DataGridView grid)
        {
            grid.AutoGenerateColumns = false;
            grid.AutoSizeRowsMode = DataGridViewAutoSizeRowsMode.DisplayedCellsExceptHeaders;
            grid.RowTemplate.MinimumHeight = 42;
            grid.DefaultCellStyle.Padding = new Padding(4, 5, 4, 5);
            grid.DefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.ColumnHeadersDefaultCellStyle.Padding = new Padding(4, 9, 4, 9);
            grid.ColumnHeadersDefaultCellStyle.WrapMode = DataGridViewTriState.True;
            grid.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            grid.BorderStyle = BorderStyle.None;

            if (SystemInformation.HighContrast) return;
            grid.BackgroundColor = LibraryStyle.Ink;
            grid.EnableHeadersVisualStyles = false;
            grid.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            grid.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI Semibold", 9F);
            grid.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(33, 40, 49);
            grid.ColumnHeadersDefaultCellStyle.ForeColor = LibraryStyle.Muted;
            grid.ColumnHeadersDefaultCellStyle.SelectionBackColor = grid.ColumnHeadersDefaultCellStyle.BackColor;
            grid.ColumnHeadersDefaultCellStyle.SelectionForeColor = LibraryStyle.Paper;
            grid.DefaultCellStyle.BackColor = LibraryStyle.Ink;
            grid.DefaultCellStyle.ForeColor = LibraryStyle.Paper;
            grid.DefaultCellStyle.SelectionBackColor = LibraryStyle.Focus;
            grid.DefaultCellStyle.SelectionForeColor = Color.White;
            grid.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(18, 23, 30);
            grid.GridColor = LibraryStyle.Line;
        }
    }
}
