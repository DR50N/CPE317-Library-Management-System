using System;
using System.Collections.Generic;
using System.Globalization;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// The overdue report. This screen only reads: it lists every book that
    /// is late and writes the same columns to a CSV file. Staff can opt in
    /// to member details when contacting a borrower.
    /// </summary>
    public partial class ReportsForm : Form
    {
        // The rows behind the grid are kept here, because the export builds
        // the file from these Loan objects and never from the text that
        // happens to be showing in the cells.
        private List<Loan> overdueLoans = new List<Loan>();
        private DateTime reportDate;

        public ReportsForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
        }

        private void ReportsForm_Load(object sender, EventArgs e)
        {
            GridStyle.Apply(dgvOverdue);
            LoadOverdueLoans();
        }

        private void rdoContacts_CheckedChanged(object sender, EventArgs e)
        {
            // One radio button changes in both directions. Reload only once per switch.
            LoadOverdueLoans();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadOverdueLoans();
        }

        // ----------------------------------------------------------------
        //  Reading the report
        // ----------------------------------------------------------------

        private void LoadOverdueLoans()
        {
            bool contacts = rdoContacts.Checked;
            colMemberName.Visible = colMemberPhone.Visible = colMemberEmail.Visible = contacts;
            lblHint.Text = "Estimated fee per late day is " + Loan.LATE_FEE_PER_DAY + " TL. " +
                (contacts ? "The CSV includes names, phones and emails. Keep it private."
                          : "This view omits names, phones and emails.");
            try
            {
                reportDate = DateTime.Today;
                overdueLoans = DbHelper.GetOverdueLoans(contacts);
                dgvOverdue.DataSource = overdueLoans;
                dgvOverdue.ClearSelection();
                UpdateSummary();
            }
            catch (Exception ex)
            {
                ClearReport();
                UserMessages.DatabaseError(ex, "The overdue loans could not be read.");
            }
        }

        private void ClearReport()
        {
            dgvOverdue.DataSource = null;
            overdueLoans.Clear();
            LibraryStyle.Action(btnExport, false);
            lblSummary.Text = "Report unavailable. Refresh to try again.";
            lblReportDate.Text = string.Empty;
        }

        /// <summary>
        /// Fills the label above the grid with how bad the situation is and
        /// the label below it with the day the list was taken on. It also
        /// switches the export button off when there is nothing to write.
        /// </summary>
        private void UpdateSummary()
        {
            double totalOwed = 0;
            for (int i = 0; i < overdueLoans.Count; i++)
            {
                totalOwed += overdueLoans[i].EstimatedLateFee;
            }

            if (overdueLoans.Count == 0)
            {
                lblSummary.Text = "Nothing is overdue today.";
            }
            else
            {
                string label = overdueLoans.Count == 1 ? " overdue loan" : " overdue loans";
                lblSummary.Text = overdueLoans.Count + label + "    |    " + FormatMoney(totalOwed) + " TL estimated";
            }

            lblReportDate.Text = "Report date  " + FormatDate(reportDate);
            LibraryStyle.Action(btnExport, overdueLoans.Count > 0);
        }

        // ----------------------------------------------------------------
        //  Exporting to CSV
        // ----------------------------------------------------------------

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (reportDate != DateTime.Today)
            {
                LoadOverdueLoans();
                MessageBox.Show(this, "The date changed. Check the refreshed report before exporting again.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }
            if (overdueLoans.Count == 0)
            {
                MessageBox.Show("There is nothing to export, because no book is late today.",
                    "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                return;
            }

            // The dialog is a disposable resource like any other, so it goes
            // in a using block and is cleaned up even if the user cancels.
            using (SaveFileDialog dialog = new SaveFileDialog())
            {
                dialog.Title = rdoContacts.Checked
                    ? "Save member contact details to a private folder" : "Save overdue loans";
                dialog.Filter = CsvExporter.FILE_DIALOG_FILTER;
                dialog.DefaultExt = "csv";

                // Puts .csv back on the end when the user types a name without it.
                dialog.AddExtension = true;

                // Windows asks the "replace it?" question for us.
                dialog.OverwritePrompt = true;

                string prefix = rdoContacts.Checked ? "overdue-contacts-" : "overdue-loans-";
                dialog.FileName = prefix + FormatDate(DateTime.Today) + ".csv";
                dialog.InitialDirectory =
                    Environment.GetFolderPath(Environment.SpecialFolder.MyDocuments);

                try
                {
                    if (dialog.ShowDialog(this) != DialogResult.OK)
                    {
                        return;
                    }
                    if (reportDate != DateTime.Today)
                    {
                        LoadOverdueLoans();
                        MessageBox.Show("The date changed. Check the refreshed report before exporting again.",
                            "Export", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        return;
                    }
                    SaveReport(dialog.FileName);
                }
                catch (Exception)
                {
                    MessageBox.Show("The report could not be saved. Check the folder, file name and free space, " +
                        "and close any open copy of the file.", "Export failed",
                        MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void SaveReport(string filePath)
        {
            if (!string.Equals(System.IO.Path.GetExtension(filePath), ".csv", StringComparison.OrdinalIgnoreCase))
            {
                MessageBox.Show("Choose a file name ending in .csv.", "Export",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            CsvExporter.Save(filePath, BuildReportRows());
            AskToOpen(filePath);
        }

        private void AskToOpen(string filePath)
        {
            string message =
                overdueLoans.Count + " row(s) were written to:" + Environment.NewLine +
                filePath + Environment.NewLine + Environment.NewLine +
                "Do you want to open the file now?";

            if (MessageBox.Show(message, "Export finished", MessageBoxButtons.YesNo,
                MessageBoxIcon.Information, MessageBoxDefaultButton.Button2) != DialogResult.Yes)
            {
                return;
            }

            try
            {
                // Hands the file to whichever program Windows uses for .csv.
                using (System.Diagnostics.Process process = System.Diagnostics.Process.Start(
                    new System.Diagnostics.ProcessStartInfo(filePath) { UseShellExecute = true, Verb = "open" }))
                {
                    // Disposing the process handle leaves the user's viewer running.
                }
            }
            catch (Exception)
            {
                // The file is already safely on disk, so this is only a
                // warning: the computer simply has nothing to open it with.
                MessageBox.Show("The report was saved. Open it from your chosen folder with a CSV viewer.",
                    "Cannot open the file", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        /// <summary>
        /// The report as plain text rows: the column headers first, then one
        /// row for each overdue loan in the same order as the grid. Every
        /// number and date is turned into text here, so the file does not
        /// change shape on a computer with different regional settings.
        /// </summary>
        private List<string[]> BuildReportRows()
        {
            List<string[]> rows = new List<string[]>();

            bool contacts = rdoContacts.Checked;
            List<string> headers = new List<string> { "Loan id", "Book" };
            if (contacts)
            {
                headers.AddRange(new[] { "Member", "Phone", "Email" });
            }
            headers.AddRange(new[] { "Borrowed on", "Due on", "Days late", "Fee so far (TL)" });
            rows.Add(headers.ToArray());

            for (int i = 0; i < overdueLoans.Count; i++)
            {
                Loan loan = overdueLoans[i];

                List<string> fields = new List<string>
                {
                    loan.LoanId.ToString(CultureInfo.InvariantCulture),
                    loan.BookTitle
                };
                if (contacts)
                {
                    fields.Add(loan.MemberName);
                    fields.Add(loan.MemberPhone);
                    fields.Add(loan.MemberEmail);
                }
                fields.Add(FormatDate(loan.LoanDate));
                fields.Add(FormatDate(loan.DueDate));
                fields.Add(loan.DaysLate.ToString(CultureInfo.InvariantCulture));
                fields.Add(loan.EstimatedLateFee.ToString("F2", CultureInfo.InvariantCulture));
                rows.Add(fields.ToArray());
            }

            return rows;
        }

        // ----------------------------------------------------------------
        //  Helpers
        // ----------------------------------------------------------------

        private static string FormatDate(DateTime value)
        {
            return value.ToString(DbHelper.DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        private static string FormatMoney(double value)
        {
            // Match the grid's local decimal separator. CSV values stay invariant.
            return value.ToString("N2", CultureInfo.CurrentCulture);
        }
    }
}
