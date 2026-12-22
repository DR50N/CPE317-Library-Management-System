using System;
using System.Collections.Generic;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// The lending desk: hand a book to a member, and take it back again.
    /// Both actions change two tables at once, so the work itself is done
    /// inside a transaction in DbHelper and this form only collects the
    /// choices and reports the result.
    /// </summary>
    public partial class BorrowReturnForm : Form
    {
        private List<Loan> loans = new List<Loan>();

        public BorrowReturnForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
        }

        public void FocusLoanSearch()
        {
            txtFindLoan.Focus();
        }

        private void BorrowReturnForm_Load(object sender, EventArgs e)
        {
            GridStyle.Apply(dgvLoans);

            // A book cannot be due before it is borrowed, so today is the
            // earliest the picker will offer. MinDate has to be set before
            // Value, because a value under MinDate would be refused.
            dtpDueDate.MinDate = DateTime.Today;
            dtpDueDate.Value = DateTime.Today.AddDays(Loan.DEFAULT_LOAN_DAYS);
            lblBorrowHint.Text = "Standard loan: " + Loan.DEFAULT_LOAN_DAYS +
                " days. Late fee: " + Loan.LATE_FEE_PER_DAY + " TL per day. Select a loan below to return it.";

            LoadEverything();
        }

        /// <summary>
        /// Reads the two ComboBoxes and the grid again. Called after every
        /// borrow and return, because both of them change what is available.
        /// </summary>
        private void LoadEverything()
        {
            dtpDueDate.MinDate = DateTime.Today;
            try
            {
                Member previous = cmbMember.SelectedItem as Member;
                cmbMember.DataSource = DbHelper.GetAllMembers();
                ReselectMember(previous);
                cmbBook.DataSource = DbHelper.GetAvailableBooks();
                cmbBook.SelectedIndex = -1;
                bool anyAvailable = cmbBook.Items.Count > 0;
                UpdateBorrowButton();
                lblMember.Text = cmbMember.Items.Count > 0 ? "Member:" : "Member: none available";
                lblBook.Text = anyAvailable ? "Available book" : "No books available";
            }
            catch (Exception ex)
            {
                cmbMember.DataSource = null;
                cmbBook.DataSource = null;
                LibraryStyle.Action(btnBorrow, false);
                ClearLoans();
                ShowDatabaseError(ex);
                return;
            }
            LoadLoans();
        }

        // ----------------------------------------------------------------
        //  Filling the lists
        // ----------------------------------------------------------------

        private void ReselectMember(Member previous)
        {
            cmbMember.SelectedIndex = -1;
            if (previous == null)
            {
                return;
            }

            for (int i = 0; i < cmbMember.Items.Count; i++)
            {
                Member member = cmbMember.Items[i] as Member;
                if (member != null && member.Id == previous.Id)
                {
                    cmbMember.SelectedIndex = i;
                    return;
                }
            }
        }

        private void ClearLoans()
        {
            loans.Clear();
            dgvLoans.DataSource = null;
            txtFindLoan.Enabled = false;
            btnClearFind.Enabled = false;
            lblLoanCount.Text = "Loans unavailable";
            LibraryStyle.Action(btnReturn, false);
        }

        private void LoadLoans()
        {
            try
            {
                loans = chkShowReturned.Checked ? DbHelper.GetAllLoans() : DbHelper.GetActiveLoans();
                txtFindLoan.Enabled = true;
                FilterLoans();
            }
            catch (Exception ex)
            {
                ClearLoans();
                ShowDatabaseError(ex);
            }
        }

        private void txtFindLoan_TextChanged(object sender, EventArgs e)
        {
            FilterLoans();
        }

        private void btnClearFind_Click(object sender, EventArgs e)
        {
            txtFindLoan.Clear();
            txtFindLoan.Focus();
        }

        // Filter the loaded list so each keystroke avoids a database round trip.
        private void FilterLoans()
        {
            string term = txtFindLoan.Text.Trim();
            bool exactId = term.StartsWith("#", StringComparison.Ordinal);
            string id = exactId ? term.Substring(1) : term;
            List<Loan> matches = new List<Loan>();
            foreach (Loan loan in loans)
            {
                if (loan.LoanId.ToString(CultureInfo.InvariantCulture) == id ||
                    (!exactId && (loan.BookTitle.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0 ||
                                  loan.MemberName.IndexOf(term, StringComparison.OrdinalIgnoreCase) >= 0)))
                {
                    matches.Add(loan);
                }
            }

            dgvLoans.DataSource = matches;
            ColourRows();
            dgvLoans.ClearSelection();
            UpdateReturnButton();
            btnClearFind.Enabled = txtFindLoan.TextLength > 0;
            string scope = chkShowReturned.Checked ? "total" : "open";
            scope += loans.Count == 1 ? " loan" : " loans";
            lblLoanCount.Text = term.Length == 0 ? loans.Count + " " + scope :
                (matches.Count == 0 ? "No matching loans" : matches.Count + " of " + loans.Count + " " + scope);
        }

        /// <summary>
        /// Paints the rows so the state can be seen at a glance: late status and fee
        /// in red, finished ones in grey. The colour is decided from the
        /// Loan object behind each row, never from the text in the cells.
        /// </summary>
        private void ColourRows()
        {
            if (SystemInformation.HighContrast)
            {
                return;
            }
            for (int i = 0; i < dgvLoans.Rows.Count; i++)
            {
                Loan loan = dgvLoans.Rows[i].DataBoundItem as Loan;
                if (loan == null)
                {
                    continue;
                }

                if (loan.IsOverdue)
                {
                    DataGridViewRow row = dgvLoans.Rows[i];
                    row.Cells[colStatus.Index].Style.ForeColor = LibraryStyle.Red;
                    row.Cells[colStatus.Index].Style.SelectionForeColor = Color.White;
                    row.Cells[colStatus.Index].Style.BackColor = Color.FromArgb(57, 32, 31);
                    row.Cells[colLateFee.Index].Style.ForeColor = LibraryStyle.Red;
                    row.Cells[colLateFee.Index].Style.SelectionForeColor = Color.White;
                }
                else if (loan.IsReturned)
                {
                    dgvLoans.Rows[i].DefaultCellStyle.ForeColor = LibraryStyle.Muted;
                }
            }
        }

        private void chkShowReturned_CheckedChanged(object sender, EventArgs e)
        {
            LoadLoans();
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            LoadEverything();
        }

        // ----------------------------------------------------------------
        //  Borrowing
        // ----------------------------------------------------------------

        private void cmbBorrow_SelectionChanged(object sender, EventArgs e)
        {
            UpdateBorrowButton();
        }

        private void UpdateBorrowButton()
        {
            LibraryStyle.Action(btnBorrow, cmbBook.SelectedItem is Book && cmbMember.SelectedItem is Member);
        }

        private void btnBorrow_Click(object sender, EventArgs e)
        {
            Member member = cmbMember.SelectedItem as Member;
            Book book = cmbBook.SelectedItem as Book;

            if (member == null)
            {
                Warn("Please choose the member who is borrowing.");
                return;
            }

            if (book == null)
            {
                Warn("Please choose the book that is being borrowed.");
                return;
            }

            DateTime dueDate = dtpDueDate.Value.Date;
            if (dueDate < DateTime.Today)
            {
                Warn("The due date cannot be in the past.");
                return;
            }

            try
            {
                DbHelper.BorrowBook(book.BookId, member.Id, dueDate, book, member);

                MessageBox.Show(
                    "\"" + book.Title + "\" was given to " + member.FullName + "." +
                    Environment.NewLine + "It is due back on " + FormatDate(dueDate) + ".",
                    "Borrowed", MessageBoxButtons.OK, MessageBoxIcon.Information);

                txtFindLoan.Clear();
                LoadEverything();
            }
            catch (LibraryRuleException ex)
            {
                // A broken rule, not a broken database: for example the last
                // copy went out between loading the list and pressing the
                // button. The message from DbHelper already explains it.
                MessageBox.Show(ex.Message, "Cannot borrow",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadEverything();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        // ----------------------------------------------------------------
        //  Returning
        // ----------------------------------------------------------------

        private void dgvLoans_SelectionChanged(object sender, EventArgs e)
        {
            UpdateReturnButton();
        }

        private void UpdateReturnButton()
        {
            Loan loan = GetSelectedLoan();
            LibraryStyle.Action(btnReturn, loan != null && !loan.IsReturned);
        }

        private void btnReturn_Click(object sender, EventArgs e)
        {
            Loan loan = GetSelectedLoan();

            if (loan == null)
            {
                Warn("Click the loan you want to take back in the list first.");
                return;
            }

            if (loan.IsReturned)
            {
                Warn("\"" + loan.BookTitle + "\" has already been returned on " +
                     FormatDate(loan.ReturnDate.Value) + ".");
                return;
            }

            if (!ConfirmReturn(loan))
            {
                return;
            }

            try
            {
                // The fee is worked out and stored inside DbHelper, in the
                // same transaction as the return, and handed back so it can
                // be shown here.
                double lateFee = DbHelper.ReturnBook(loan.LoanId, loan);

                MessageBox.Show(
                    "\"" + loan.BookTitle + "\" was taken back from " + loan.MemberName + "." +
                    Environment.NewLine + Environment.NewLine + DescribeFee(loan, lateFee),
                    "Returned", MessageBoxButtons.OK, MessageBoxIcon.Information);

                LoadEverything();
            }
            catch (LibraryRuleException ex)
            {
                MessageBox.Show(ex.Message, "Cannot return",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                LoadEverything();
            }
            catch (Exception ex)
            {
                ShowDatabaseError(ex);
            }
        }

        private bool ConfirmReturn(Loan loan)
        {
            string question = "Return loan #" + loan.LoanId + "?" + Environment.NewLine +
                "Book " + loan.BookDisplay + Environment.NewLine +
                "Member " + loan.MemberDisplay + Environment.NewLine +
                "Due " + FormatDate(loan.DueDate);

            if (loan.IsOverdue)
            {
                question += Environment.NewLine + Environment.NewLine +
                            "It is " + loan.DaysLate + " day(s) late, so there will be a fee of " +
                            FormatMoney(loan.EstimatedLateFee) + " TL.";
            }

            return MessageBox.Show(question, "Confirm return", MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }

        /// <summary>
        /// Shows the arithmetic and not only the total, so the member can see
        /// where the number came from.
        /// </summary>
        private static string DescribeFee(Loan loan, double lateFee)
        {
            if (lateFee <= 0)
            {
                return "It came back on time, so there is nothing to pay.";
            }

            return "Late fee:  " + loan.DaysLate + " day(s) x " +
                   FormatMoney(Loan.LATE_FEE_PER_DAY) + " TL  =  " +
                   FormatMoney(lateFee) + " TL";
        }

        /// <summary>
        /// Only an explicitly highlighted row can be returned.
        /// </summary>
        private Loan GetSelectedLoan()
        {
            if (dgvLoans.SelectedRows.Count != 1)
            {
                return null;
            }
            return dgvLoans.SelectedRows[0].DataBoundItem as Loan;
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
            return value.ToString("N2", CultureInfo.CurrentCulture);
        }

        private static void Warn(string message)
        {
            MessageBox.Show(message, "Borrow and return",
                MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static void ShowDatabaseError(Exception ex)
        {
            UserMessages.DatabaseError(ex, "The loans could not be read or changed.");
        }
    }
}
