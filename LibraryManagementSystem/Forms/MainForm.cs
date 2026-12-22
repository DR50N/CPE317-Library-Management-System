using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Forms
{
    /// <summary>
    /// The dashboard. It shows who is signed in, the three totals, a live
    /// clock and the chart, and it is the menu that opens every other
    /// screen.
    /// </summary>
    public partial class MainForm : Form
    {
        /// <summary>How many books the chart shows.</summary>
        private const int TOP_BOOKS_COUNT = 5;

        // The signed in user arrives through the constructor and never
        // changes while this window is open.
        private readonly User currentUser;

        // Set when the user asked to close on purpose, so the X button is
        // the only thing that still needs a confirmation question.
        private bool closeConfirmed;
        private DateTime dashboardDate;

        /// <summary>
        /// True when the window was closed by Logout, so Program knows to
        /// show the login screen again instead of ending the program.
        /// </summary>
        public bool LogoutRequested { get; private set; }

        // The Designer can construct the window without starting a login session.
        public MainForm()
        {
            InitializeComponent();
            LibraryStyle.Apply(this);
            if (!SystemInformation.HighContrast)
            {
                menuStripMain.Renderer = new LibraryMenuRenderer();
                mnuFile.Image = LibraryArt.MenuBook();
                menuStripMain.ImageScalingSize = new Size(26, 26);
                pnlMembers.Paint += LibraryArt.Divider;
                pnlActive.Paint += LibraryArt.Divider;
                pnlOverdue.Paint += LibraryArt.Divider;
                pnlLate.Paint += LibraryArt.Divider;
                pnlWelcome.Paint += LibraryArt.ReadingRoom;
                pnlWelcome.Resize += delegate { pnlWelcome.Invalidate(); };
                btnOpenOverdue.FlatAppearance.BorderSize = 0;
                btnOpenOverdue.ForeColor = LibraryStyle.Gold;
                btnOpenOverdue.BackColor = LibraryStyle.Ink;
            }
            pnlLateText1.Resize += ResizeLateRows;
            pnlLateText2.Resize += ResizeLateRows;
            ResizeLateRows(this, EventArgs.Empty);
            Disposed += delegate { ReleaseCovers(); };
        }

        public MainForm(User loggedInUser) : this()
        {
            currentUser = loggedInUser;
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            if (currentUser == null)
            {
                closeConfirmed = true;
                Close();
                return;
            }
            ApplyUserRole();
            UpdateClock();
            RefreshDashboard();
        }

        /// <summary>
        /// Shows who is signed in, and hides everything a Librarian is not
        /// allowed to touch. Throwing the data away and seeding it again is
        /// an Admin job, so a Librarian never even sees the button.
        /// </summary>
        private void ApplyUserRole()
        {
            lblWelcome.Text = "Welcome, " + currentUser.FullName;
            lblStatusUser.Text = "Signed in:  " + currentUser.GetDescription();

            btnResetData.Visible = currentUser.IsAdmin;
            mnuAccountPasswords.Visible = currentUser.IsAdmin;
            mnuAddClassics.Visible = currentUser.IsAdmin;
            LibraryStyle.Action(btnOpenDesk, true);
        }

        /// <summary>
        /// Reads everything on the dashboard again. Called on load, by the
        /// Refresh button and after any screen that could have changed the
        /// data. The two halves have their own try/catch, so a problem with
        /// the chart cannot stop the totals from showing.
        /// </summary>
        private void RefreshDashboard()
        {
            dashboardDate = DateTime.Today;
            UpdateTotals();
            UpdateTopBooksChart();
        }

        private void ResizeLateRows(object sender, EventArgs e)
        {
            lblLateDays1.Height = pnlLateText1.ClientSize.Height / 2;
            lblLateDays2.Height = pnlLateText2.ClientSize.Height / 2;
        }

        private void ReleaseCovers()
        {
            if (picLate1.Image != null) picLate1.Image.Dispose();
            if (picLate2.Image != null) picLate2.Image.Dispose();
            picLate1.Image = picLate2.Image = null;
        }

        private static void ShowLateLoan(Loan loan, PictureBox cover, Label title, Label days, Label fee)
        {
            title.Text = days.Text = fee.Text = string.Empty;
            if (loan == null) return;

            title.Text = loan.BookTitle;
            days.Text = "Loan #" + loan.LoanId + "    /    " + loan.Status;
            fee.Text = loan.EstimatedLateFee.ToString("0.##") + " TL";
            cover.AccessibleName = "Cover of " + loan.BookTitle;
            cover.Image = ImageStore.Thumbnail(loan.CoverImagePath, 144);
        }

        private void UpdateTotals()
        {
            try
            {
                lblBooksValue.Text = DbHelper.GetTotalBooks().ToString();
                lblMembersValue.Text = DbHelper.GetTotalMembers().ToString();
                lblActiveValue.Text = DbHelper.GetActiveLoanCount().ToString();
                List<Loan> overdue = DbHelper.GetOverdueLoans();
                lblOverdueValue.Text = overdue.Count.ToString();
                ReleaseCovers();
                ShowLateLoan(overdue.Count > 0 ? overdue[0] : null, picLate1, lblLateTitle1, lblLateDays1, lblLateFee1);
                ShowLateLoan(overdue.Count > 1 ? overdue[1] : null, picLate2, lblLateTitle2, lblLateDays2, lblLateFee2);
                lblLateHeading.Text = overdue.Count > 2 ? "Oldest overdue loans" : "Overdue loans";
                if (overdue.Count == 0) lblLateTitle1.Text = "Nothing is overdue.";
            }
            catch (Exception ex)
            {
                ReleaseCovers();
                lblBooksValue.Text = lblMembersValue.Text = lblActiveValue.Text = lblOverdueValue.Text = "-";
                lblLateTitle1.Text = "Loans unavailable. Try Refresh.";
                lblLateTitle2.Text = lblLateDays1.Text = lblLateDays2.Text = lblLateFee1.Text = lblLateFee2.Text = "";
                UserMessages.DatabaseError(ex, "The dashboard numbers could not be read.");
            }
        }

        /// <summary>
        /// Fills the chart that was built in the designer. The control, its
        /// chart area and its one series already exist; this only clears the
        /// old points and adds the new ones.
        /// </summary>
        private void UpdateTopBooksChart()
        {
            try
            {
                List<BorrowStat> topBooks = DbHelper.GetTopBorrowedBooks(TOP_BOOKS_COUNT);

                Series series = chartTopBooks.Series["seriesTimesBorrowed"];
                lblChartTitle.Text = "Top " + TOP_BOOKS_COUNT + " most borrowed books";
                // Whole-number ticks for small counts, fewer labels as the history grows.
                int maxCount = topBooks.Count == 0 ? 0 : topBooks[0].TimesBorrowed;
                chartTopBooks.ChartAreas[0].AxisY.Interval = Math.Max(1, Math.Ceiling(maxCount / 10.0));
                series.Points.Clear();

                // A bar chart draws its first point at the bottom, so the
                // list is walked backwards to put the most borrowed book at
                // the top of the picture.
                for (int i = topBooks.Count - 1; i >= 0; i--)
                {
                    string title = topBooks[i].Title;
                    string label = title.Length > 27 ? title.Substring(0, 24) + "..." : title;
                    string prefix = "#" + topBooks[i].BookId + "  ";
                    int index = series.Points.AddXY(prefix + label + "\u2002", topBooks[i].TimesBorrowed);
                    if (i == 0) series.Points[index].Color = Color.FromArgb(255, 193, 107);
                    series.Points[index].ToolTip = prefix + title + " (" + topBooks[i].TimesBorrowed + ")";
                }

                // With no loans at all there is nothing to draw, so the
                // explaining title that is switched off in the designer is
                // turned on instead.
                chartTopBooks.Titles["titleChartEmpty"].Visible = topBooks.Count == 0;
            }
            catch (Exception ex)
            {
                chartTopBooks.Series["seriesTimesBorrowed"].Points.Clear();
                chartTopBooks.Titles["titleChartEmpty"].Visible = false;
                UserMessages.DatabaseError(ex, "The chart could not be drawn.");
            }
        }

        private void timerClock_Tick(object sender, EventArgs e)
        {
            UpdateClock();
            if (Enabled && currentUser != null && dashboardDate != DateTime.Today)
            {
                RefreshDashboard();
            }
        }

        /// <summary>
        /// The clock is for the person reading the screen, so it uses the
        /// computer's own language and date order. Only dates going into
        /// the database are forced to the invariant yyyy-MM-dd format.
        /// </summary>
        private void UpdateClock()
        {
            lblStatusClock.Text = DateTime.Now.ToString("dddd, d MMMM yyyy   HH:mm:ss");
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        private void mnuViewRefresh_Click(object sender, EventArgs e)
        {
            RefreshDashboard();
        }

        /// <summary>
        /// Admin only. Restores the sample records and keeps the team,
        /// so the project can be demonstrated twice from the same starting
        /// point. It asks twice, because nothing can be undone afterwards.
        /// </summary>
        private void btnResetData_Click(object sender, EventArgs e)
        {
            // Belt and braces: the button is already hidden from a
            // Librarian, but the rule is checked here as well so it does not
            // depend on a property of a control.
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only an Admin can reset the data.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (!Confirm("Staff accounts stay. This deletes every book, member and loan, and then " +
                "writes the sample data again." + Environment.NewLine + Environment.NewLine +
                "Do you want to continue?", "Reset sample data"))
            {
                return;
            }

            // Asked a second time on purpose. The first question can be
            // clicked through by habit; this one names what is lost.
            if (!Confirm("Last chance. Every book, member and loan you added " +
                "yourself will be gone." + Environment.NewLine + Environment.NewLine +
                "Really reset the data?", "Reset sample data"))
            {
                return;
            }

            ShowAccountSettings(true);
        }

        private void mnuAddClassics_Click(object sender, EventArgs e)
        {
            if (!currentUser.IsAdmin || !Confirm("Add the classic collection? Existing books and loans will be kept.",
                "Add classic collection")) return;
            try
            {
                int count = DbHelper.AddClassics();
                MessageBox.Show(count + " new titles added. Existing titles were skipped.", "Classic collection");
                RefreshDashboard();
            }
            catch (Exception error)
            {
                UserMessages.DatabaseError(error, "The collection could not be added.");
            }
        }

        private void btnOpenReturns_Click(object sender, EventArgs e)
        {
            using (BorrowReturnForm desk = new BorrowReturnForm())
            {
                desk.Shown += delegate { desk.FocusLoanSearch(); };
                desk.ShowDialog(this);
            }
            RefreshDashboard();
        }

        private void mnuAccountPasswords_Click(object sender, EventArgs e)
        {
            ShowAccountSettings(false);
        }

        private void ShowAccountSettings(bool reset)
        {
            if (!currentUser.IsAdmin)
            {
                MessageBox.Show("Only an Admin can manage accounts.", "Not allowed",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            try
            {
                using (AccountsForm accounts = new AccountsForm(currentUser, reset))
                {
                    if (accounts.ShowDialog(this) != DialogResult.OK) return;
                }
            }
            catch (Exception ex)
            {
                UserMessages.DatabaseError(ex, "The staff list could not be read.");
                return;
            }

            // The old session must end after either a password change or a reset.
            MessageBox.Show(reset
                ? "Sample records restored. Your team accounts are unchanged."
                : "Team accounts saved. Sign in again with your own username.",
                "Accounts", MessageBoxButtons.OK, MessageBoxIcon.Information);
            LogoutRequested = true;
            closeConfirmed = true;
            Close();
        }

        private void mnuCatalogBooks_Click(object sender, EventArgs e)
        {
            // ShowDialog(this) makes the dashboard the owner, so the child
            // window opens centred on it and must be closed before the
            // dashboard can be used again.
            using (BooksForm booksForm = new BooksForm())
            {
                booksForm.ShowDialog(this);
            }

            // Books may have been added or deleted, so read the totals again.
            RefreshDashboard();
        }

        private void mnuCatalogMembers_Click(object sender, EventArgs e)
        {
            using (MembersForm membersForm = new MembersForm())
            {
                membersForm.ShowDialog(this);
            }

            RefreshDashboard();
        }

        private void mnuTransactionsBorrow_Click(object sender, EventArgs e)
        {
            using (BorrowReturnForm borrowReturnForm = new BorrowReturnForm())
            {
                borrowReturnForm.ShowDialog(this);
            }

            // Borrowing and returning both change the overdue count, so the
            // dashboard is read again as soon as the window closes.
            RefreshDashboard();
        }

        private void mnuReportsOverdue_Click(object sender, EventArgs e)
        {
            using (ReportsForm reportsForm = new ReportsForm())
            {
                reportsForm.ShowDialog(this);
            }

            // Another copy of the application may have returned a loan meanwhile.
            RefreshDashboard();
        }

        private void mnuFileLogout_Click(object sender, EventArgs e)
        {
            if (!Confirm("Do you want to log out?", "Logout"))
            {
                return;
            }

            LogoutRequested = true;
            closeConfirmed = true;
            Close();
        }

        private void mnuFileExit_Click(object sender, EventArgs e)
        {
            if (!Confirm("Do you want to close the program?", "Exit"))
            {
                return;
            }

            LogoutRequested = false;
            closeConfirmed = true;
            Close();
        }

        private void MainForm_FormClosing(object sender, FormClosingEventArgs e)
        {
            // Logout and Exit have already asked their question. This only
            // catches the X button in the corner.
            if (closeConfirmed)
            {
                return;
            }

            if (!Confirm("Do you want to close the program?", "Exit"))
            {
                e.Cancel = true;
            }
        }

        private void mnuHelpAbout_Click(object sender, EventArgs e)
        {
            MessageBox.Show(
                "Library Management System" + Environment.NewLine +
                "CPE 317 Visual Programming" + Environment.NewLine +
                "Karab\u00fck University" + Environment.NewLine + Environment.NewLine +
                "C# Windows Forms on .NET Framework 4.8" + Environment.NewLine +
                "Local data storage with SQLite",
                "About", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

        private static bool Confirm(string message, string title)
        {
            return MessageBox.Show(message, title, MessageBoxButtons.YesNo,
                MessageBoxIcon.Question, MessageBoxDefaultButton.Button2) == DialogResult.Yes;
        }
    }
}
