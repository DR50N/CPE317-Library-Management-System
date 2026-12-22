using System;
using System.Collections.Generic;
using System.Diagnostics;
using System.Drawing;
using System.IO;
using System.Reflection;
using System.Threading;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Forms;
using LibraryManagementSystem.Models;

// Exercise the built WinForms assembly without clicking the desktop or using a live library.
internal static partial class LibraryChecks
{
    private static Control Find(Form form, string name)
    {
        return form.Controls.Find(name, true)[0];
    }

    private static object Call(Form form, string name, params object[] args)
    {
        MethodInfo method = form.GetType().GetMethod(name, BindingFlags.NonPublic | BindingFlags.Instance);
        if (method == null) throw new CheckFailure("Handler missing: " + name);
        return method.Invoke(form, args);
    }

    private static void Load(Form form)
    {
        // A child window creates real control handles without opening a top-level desktop window.
        form.TopLevel = false;
        form.BindingContext = new BindingContext();
        form.Visible = true;
        Application.DoEvents();
        form.PerformLayout();
    }

    private static void WaitForWorker(Form form)
    {
        Stopwatch watch = Stopwatch.StartNew();
        while (form.DialogResult == DialogResult.None && watch.Elapsed.TotalSeconds < 45)
        {
            Application.DoEvents();
            Thread.Sleep(10);
        }
        Check(form.Enabled && form.DialogResult == DialogResult.OK, "background job for " + form.Name +
            " ended with " + form.DialogResult + " after " + watch.ElapsedMilliseconds + " ms. Enabled = " + form.Enabled);
    }

    private static void SetupUsingForm(string[] names, string[] passwords)
    {
        using (AccountsForm form = new AccountsForm())
        {
            Check(form.CancelButton == Find(form, "btnCancel"), "setup cancel available");
            FillTeam(form, names, passwords);
            Load(form);
            ((Button)Find(form, "btnSave")).PerformClick();
            Check(!form.Enabled, "cannot submit setup twice");
            WaitForWorker(form);
            Check(Find(form, "txtPassword1").Text == "" && Find(form, "txtConfirm4").Text == "", "password boxes cleared");
        }
    }

    private static void FillTeam(AccountsForm form, string[] names, string[] passwords)
    {
        for (int i = 0; i < 4; i++)
        {
            Find(form, "txtName" + (i + 1)).Text = names[i];
            TextBox password = (TextBox)Find(form, "txtPassword" + (i + 1));
            TextBox confirmation = (TextBox)Find(form, "txtConfirm" + (i + 1));
            Check(password.UseSystemPasswordChar && confirmation.UseSystemPasswordChar, "masked team passwords");
            password.Text = confirmation.Text = passwords[i];
        }
    }

    private static void CheckReplacement(string current, string[] names)
    {
        Stage("Original account conversion on a disposable database");
        int books = DbHelper.GetTotalBooks();
        int loans = DbHelper.GetAllLoans().Count;
        int members = DbHelper.GetTotalMembers();
        // Simulate the exact two shared accounts in the earlier version.
        Execute("DELETE FROM Users WHERE UserId > 2;");
        Execute("UPDATE Users SET Username = lower(Role);");
        Check(DbHelper.HasOriginalAccounts(), "detected old sign-ins");
        // Random classroom-style inputs with leading zeros. No actual student data.
        string[] fresh = new string[4];
        for (int i = 0; i < fresh.Length; i++)
        {
            int suffix = (int)(BitConverter.ToUInt32(Guid.NewGuid().ToByteArray(), 0) % 100000000);
            fresh[i] = "0" + i.ToString() + suffix.ToString("D8");
        }
        foreach (string invalid in new[] { fresh[0].Substring(1), fresh[0] + "0", fresh[0].Substring(1) + "A" })
            Expect<LibraryRuleException>(() => PasswordHasher.ValidateTeam(names,
                new[] { invalid, fresh[1], fresh[2], fresh[3] }, false), "invalid classroom password");
        using (AccountsForm cancel = AccountsForm.ForReplacement())
        {
            Load(cancel);
            Check(cancel.AcceptButton == null && ((TextBox)Find(cancel, "txtCurrent")).UseSystemPasswordChar,
                "no accidental replacement");
            SaveView(cancel, "-replace");
            ((Button)cancel.CancelButton).PerformClick();
            Check(cancel.DialogResult == DialogResult.Cancel && DbHelper.HasOriginalAccounts(), "cancel preserves sign-ins");
        }
        Expect<LibraryRuleException>(() => DbHelper.ReplaceOriginalAccounts(fresh[1], names, fresh), "no password reuse");
        Expect<LibraryRuleException>(() => DbHelper.ReplaceOriginalAccounts(Guid.NewGuid().ToString(), names, fresh),
            "wrong current password rejected");
        Check(DbHelper.HasOriginalAccounts(), "failure preserves sign-ins");
        Execute("CREATE TRIGGER StopRemoval BEFORE DELETE ON Users BEGIN SELECT RAISE(ABORT, 'test'); END;");
        Expect<System.Data.SQLite.SQLiteException>(() => DbHelper.ReplaceOriginalAccounts(current, names, fresh), "failed final delete");
        Execute("DROP TRIGGER StopRemoval;");
        Check(DbHelper.GetTotalUsers() == 2 && DbHelper.HasOriginalAccounts(), "late failure rolled back all inserts");
        using (AccountsForm change = AccountsForm.ForReplacement())
        {
            Load(change);
            FillTeam(change, names, fresh);
            Find(change, "txtCurrent").Text = current;
            ((Button)Find(change, "btnSave")).PerformClick();
            WaitForWorker(change);
        }
        Check(DbHelper.GetTotalUsers() == 4 && !DbHelper.HasOriginalAccounts() &&
            DbHelper.Login("admin", current) == null && DbHelper.Login("librarian", current) == null,
            "two original logins removed");
        for (int i = 0; i < 4; i++)
        {
            User person = DbHelper.Login(names[i], fresh[i]);
            Check(person != null && person.IsAdmin == (i == 0), "new participant role");
            Check(DbHelper.Login(names[i], fresh[i].Substring(1)) == null, "leading zero matters");
        }
        Check(LoginUsingForm(names[0], fresh[0]).IsAdmin, "classroom sign-in still works on repeat use");
        Check(Scalar("SELECT COUNT(*) FROM Users WHERE PasswordHash LIKE 'pbkdf2-sha256$%';") == "4",
            "all classroom passwords stored as salted hashes");
        Expect<LibraryRuleException>(() => DbHelper.ReplaceOriginalAccounts(current, names, fresh),
            "cannot replace an existing team");
        Check(DbHelper.GetTotalBooks() == books && DbHelper.GetAllLoans().Count == loans &&
            DbHelper.GetTotalMembers() == members, "replacement preserved library");
        CheckStock();
    }

    private static User LoginUsingForm(string username, string password)
    {
        using (LoginForm form = new LoginForm())
        {
            Check(((TextBox)Find(form, "txtPassword")).UseSystemPasswordChar, "masked login");
            foreach (string name in new[] { "lblUsername", "txtUsername", "lblPassword", "txtPassword", "btnLogin", "btnCancel" })
            {
                Control field = Find(form, name);
                Check(field.Left >= Find(form, "pnlHeader").Right && field.Top >= Find(form, "pnlFooter").Bottom &&
                    form.ClientRectangle.Contains(field.Bounds), name + " clear of the illustrated panel and heading");
            }
            Find(form, "txtUsername").Text = username;
            Find(form, "txtPassword").Text = password;
            Load(form);
            ((Button)Find(form, "btnLogin")).PerformClick();
            Check(!form.Enabled && Find(form, "txtPassword").Text == "", "login busy state");
            WaitForWorker(form);
            return form.LoggedInUser;
        }
    }

    private static void CheckClassDemo(User admin)
    {
        Stage("Rehearsal data and seven form layouts");
        List<Loan> late = DbHelper.GetOverdueLoans();
        Check(late[0].LoanId == 5 && late[0].DaysLate == 12 && late[0].EstimatedLateFee == 24 &&
            late[1].DaysLate == 7 && late[1].EstimatedLateFee == 14, "class demo fee arithmetic");
        Book title = DbHelper.GetBookById(1);
        Check(title.Title == "Clean Code" && title.TotalCopies == 4 && title.AvailableCopies == 3, "demo shelf");
        Check(DbHelper.GetMemberById(2).FullName == "Demo Reader 2", "fictional rehearsal member");
        using (AccountsForm setup = new AccountsForm(true)) Render(setup);
        using (LoginForm login = new LoginForm()) Render(login);
        using (MainForm dashboard = new MainForm(admin))
        {
            Render(dashboard);
            Check(Find(dashboard, "lblActiveValue").Text == "5", "active total");
            Check(Find(dashboard, "lblLateFee1").Text == "24 TL" && Find(dashboard, "lblLateFee2").Text == "14 TL",
                "overdue preview fees");
            Check(((PictureBox)Find(dashboard, "picLate1")).Image != null &&
                ((PictureBox)Find(dashboard, "picLate2")).Image != null, "overdue book covers");
        }
        using (BooksForm books = new BooksForm()) Render(books);
        using (MembersForm members = new MembersForm()) Render(members);
        using (BorrowReturnForm desk = new BorrowReturnForm()) Render(desk);
        using (ReportsForm report = new ReportsForm()) Render(report);
    }

    // Only the new synthetic library is loaded here. No live screen pixels are captured.
    private static void Render(Form form)
    {
        Load(form);
        Size original = form.Size;
        if (form.MinimumSize.Width > 0)
        {
            form.Size = form.MinimumSize;
            form.PerformLayout();
            if (form is MainForm)
            {
                Check(Find(form, "lblLateTitle1").Height >= Find(form, "lblLateTitle1").Font.Height &&
                    Find(form, "lblLateTitle2").Height >= Find(form, "lblLateTitle2").Font.Height,
                    "both overdue titles visible at minimum size");
            }
            SaveView(form, "-minimum");
            form.Size = new Size(1366, 768);
            form.PerformLayout();
            SaveView(form, "-wide");
            form.Size = original;
            form.PerformLayout();
        }
        SaveView(form, "");
    }

    private static void SaveView(Form form, string suffix)
    {
        using (Bitmap image = new Bitmap(form.Width, form.Height))
        {
            form.DrawToBitmap(image, new Rectangle(Point.Empty, image.Size));
            image.Save(Path.Combine(Root, form.Name + suffix + ".png"), System.Drawing.Imaging.ImageFormat.Png);
        }
        Check(form.Controls.Count > 0 && form.ClientSize.Width > 0, form.Name + " controls rendered " + suffix);
    }

    private static void CheckForms(User admin, User staff)
    {
        Stage("WinForms controls and event handlers");
        using (AccountsForm settings = new AccountsForm(admin, true))
        {
            Load(settings);
            Check(Find(settings, "txtCurrent").Enabled && settings.CancelButton != null && settings.AcceptButton == null,
                "reset requests current password and has no default submit");
            SaveView(settings, "-reset");
            int count = DbHelper.GetTotalBooks();
            ((Button)settings.CancelButton).PerformClick();
            Check(settings.DialogResult == DialogResult.Cancel && DbHelper.GetTotalBooks() == count,
                "cancelled reset leaves library intact");
        }

        using (AccountsForm edit = new AccountsForm(admin, false))
        {
            Load(edit);
            Check(((TextBox)Find(edit, "txtName1")).ReadOnly &&
                Find(edit, "txtName4").Text.Length > 0, "four account settings");
            SaveView(edit, "-edit");
        }
        using (MainForm main = new MainForm(admin))
        {
            Load(main);
            Check(main.MainMenuStrip.Items.Find("mnuAccountPasswords", true)[0].Available, "Admin account menu");
            Check(Find(main, "btnResetData").Visible, "Admin sees reset");
            Check(main.MainMenuStrip.Items.Find("mnuAddClassics", true)[0].Available, "Admin can add classics");
            foreach (string name in new[] { "lblBooksCaption", "lblMembersCaption", "lblActiveCaption", "lblOverdueCaption" })
            {
                LinkLabel link = (LinkLabel)Find(main, name);
                Check(link.CanSelect && link.TabStop && link.Links.Count == 1, "dashboard link " + name);
            }
            Check(Find(main, "lblBooksValue").Text == DbHelper.GetTotalBooks().ToString(), "dashboard matches library");
            Chart chart = (Chart)Find(main, "chartTopBooks");
            Check(chart.Series[0].Points.Count == 5, "five chart points");
            foreach (DataPoint point in chart.Series[0].Points)
            {
                Check(point.AxisLabel.StartsWith("#") && point.ToolTip.StartsWith("#"), "chart identifies each title by ID");
            }
            Call(main, "btnRefresh_Click", null, EventArgs.Empty);
            Check(chart.Series[0].Points.Count == 5, "chart refresh replaces points");
            main.Size = main.MinimumSize;
            main.PerformLayout();
            Check(Find(main, "lblWelcome").Bottom < Find(main, "btnOpenDesk").Top &&
                Find(main, "btnOpenDesk").Right < Find(main, "btnOpenReturns").Left &&
                Find(main, "lblLateHeading").Right < Find(main, "btnOpenOverdue").Left,
                "dashboard actions fit at minimum size");
            MenuStrip menu = (MenuStrip)Find(main, "menuStripMain");
            Check(((ToolStripMenuItem)menu.Items.Find("mnuCatalogBooks", true)[0]).ShortcutKeys == (Keys.Control | Keys.B) &&
                ((ToolStripMenuItem)menu.Items.Find("mnuCatalogMembers", true)[0]).ShortcutKeys == (Keys.Control | Keys.M) &&
                ((ToolStripMenuItem)menu.Items.Find("mnuTransactionsBorrow", true)[0]).ShortcutKeys == (Keys.Control | Keys.L) &&
                ((ToolStripMenuItem)menu.Items.Find("mnuReportsOverdue", true)[0]).ShortcutKeys == (Keys.Control | Keys.R),
                "all four desk shortcuts wired");
        }
        using (MainForm main = new MainForm(staff))
        {
            Load(main);
            Check(!main.MainMenuStrip.Items.Find("mnuAccountPasswords", true)[0].Available, "Librarian has no account menu");
            Check(!Find(main, "btnResetData").Visible, "Librarian cannot see reset");
            Check(!main.MainMenuStrip.Items.Find("mnuAddClassics", true)[0].Available, "no bulk import for Librarian");
        }

        using (BooksForm books = new BooksForm())
        {
            Load(books);
            CheckEditor(books, "Books", "txtTitle");
            NumericUpDown total = (NumericUpDown)Find(books, "nudTotalCopies");
            total.Value++;
            Check(!Find(books, "btnShowAll").Enabled, "copy count changes count as a draft");
            total.Value--;
            Check(Find(books, "btnShowAll").Enabled, "undo copy count");
            Check(((DataGridView)Find(books, "dgvBooks")).Columns["colCover"].DisplayIndex == 0, "cover first in catalogue");
            Check(!Find(books, "btnRemoveImage").Enabled, "no empty cover to remove");
            Check(((TextBox)Find(books, "txtAvailableCopies")).ReadOnly &&
                Find(books, "txtAvailableCopies").Text == "1", "one available copy in blank preview");
            ((Button)Find(books, "btnShowAll")).PerformClick();
            DataGridView catalogue = (DataGridView)Find(books, "dgvBooks");
            foreach (DataGridViewRow row in catalogue.Rows)
            {
                Book item = (Book)row.DataBoundItem;
                if (item.BookId != 1) continue;
                row.Selected = true;
                total.Value = 1;
                Check(Find(books, "txtAvailableCopies").Text == "Check total", "preview flags an impossible count");
                total.Value = item.TotalCopies + 1;
                Check(Find(books, "txtAvailableCopies").Text == (item.AvailableCopies + 1).ToString() &&
                    DbHelper.GetBookById(item.BookId).AvailableCopies == item.AvailableCopies,
                    "live preview leaves stored copies alone");
                total.Value = item.TotalCopies;
                break;
            }
            books.Size = books.MinimumSize;
            books.PerformLayout();
            Check(!Find(books, "picCover").Bounds.IntersectsWith(Find(books, "btnAdd").Bounds),
                "book cover clears actions at minimum size");
        }
        using (MembersForm members = new MembersForm())
        {
            Load(members);
            CheckEditor(members, "Members", "txtFullName");
            DateTimePicker joined = (DateTimePicker)Find(members, "dtpJoinDate");
            joined.Value = DateTime.Today.AddDays(-1);
            Check(!Find(members, "btnShowAll").Enabled, "join date changes count as a draft");
            joined.Value = DateTime.Today;
            Check(Find(members, "btnShowAll").Enabled, "undo date edit");
            ErrorProvider errors = (ErrorProvider)typeof(MembersForm).GetField("inputErrors",
                BindingFlags.Instance | BindingFlags.NonPublic).GetValue(members);
            Control email = Find(members, "txtEmail");
            Control phone = Find(members, "txtPhone");
            email.Text = "reader@";
            phone.Text = "123letters";
            Call(members, "ContactValidated", email, EventArgs.Empty);
            Call(members, "ContactValidated", phone, EventArgs.Empty);
            Check(errors.GetError(email) != "" && errors.GetError(phone) != "", "invalid contact fields marked");
            email.Text = "demo@example.invalid";
            phone.Text = new string('0', 10);
            Check(errors.GetError(email) == "" && errors.GetError(phone) == "", "contact warnings clear on correction");
        }
        using (BorrowReturnForm desk = new BorrowReturnForm())
        {
            Load(desk);
            ComboBox member = (ComboBox)Find(desk, "cmbMember");
            ComboBox book = (ComboBox)Find(desk, "cmbBook");
            Check(member.Items.Count == DbHelper.GetTotalMembers() && member.DisplayMember == "DisplayText", "member picker and IDs");
            Check(book.Items.Count == DbHelper.GetAvailableBooks().Count, "available picker count");
            Check(!Find(desk, "btnBorrow").Enabled, "no lending before a selection");
            member.SelectedIndex = 1;
            book.SelectedIndex = 0;
            Check(Find(desk, "btnBorrow").Enabled && member.Text == ((Member)member.SelectedItem).DisplayText &&
                book.Text == ((Book)book.SelectedItem).DisplayText && book.Text.Contains("available"),
                "picker shows IDs, author and stock count");
            ((Button)Find(desk, "btnRefresh")).PerformClick();
            Check(member.SelectedIndex == 1 && book.SelectedIndex == -1 && !Find(desk, "btnBorrow").Enabled,
                "refresh keeps the member and requires an explicit book");
            foreach (Book option in book.Items) Check(option.IsAvailable, "picker excludes unavailable books");
            Check(((DateTimePicker)Find(desk, "dtpDueDate")).Value.Date == DateTime.Today.AddDays(Loan.DEFAULT_LOAN_DAYS),
                "default due date");
            DataGridView grid = (DataGridView)Find(desk, "dgvLoans");
            Check(grid.Rows.Count == DbHelper.GetActiveLoanCount(), "active loans grid");
            Check(!Find(desk, "btnReturn").Enabled, "no automatic return target");
            grid.Rows[0].Selected = true;
            Check(Find(desk, "btnReturn").Enabled, "return enabled on an active loan");
            Loan choice = (Loan)grid.Rows[0].DataBoundItem;
            Check(grid.Rows[0].Cells["colBookTitle"].Value.ToString() == choice.BookDisplay &&
                grid.Rows[0].Cells["colMemberName"].Value.ToString() == choice.MemberDisplay, "desk displays both IDs");
            Control find = Find(desk, "txtFindLoan");
            find.Text = "#" + choice.LoanId;
            Check(grid.Rows.Count == 1 && ((Loan)grid.Rows[0].DataBoundItem).LoanId == choice.LoanId &&
                !Find(desk, "btnReturn").Enabled, "exact loan filter clears return target");
            find.Text = "Unmatched test row";
            Check(grid.Rows.Count == 0 && !Find(desk, "btnReturn").Enabled &&
                Find(desk, "lblLoanCount").Text.Contains("No matching"), "empty loan search");
            find.Text = choice.MemberName;
            Check(grid.Rows.Count > 0 && ((Loan)grid.Rows[0].DataBoundItem).MemberName == choice.MemberName, "find by member");
            find.Text = choice.BookTitle.ToUpperInvariant();
            Check(grid.Rows.Count > 0 && ((Loan)grid.Rows[0].DataBoundItem).BookTitle == choice.BookTitle, "find by title");
            ((Button)Find(desk, "btnClearFind")).PerformClick();
            Check(grid.Rows.Count == DbHelper.GetActiveLoanCount() && !Find(desk, "btnClearFind").Enabled,
                "clear loan filter");
            desk.Size = desk.MinimumSize;
            desk.PerformLayout();
            Check(Find(desk, "lblFind").Right < find.Left && find.Right < Find(desk, "btnClearFind").Left &&
                Find(desk, "btnClearFind").Right < Find(desk, "chkShowReturned").Left &&
                Find(desk, "pnlFind").Bottom <= grid.Top, "filter fits at minimum width");
            ((CheckBox)Find(desk, "chkShowReturned")).Checked = true;
            Check(grid.Rows.Count == DbHelper.GetAllLoans().Count && grid.Columns["colLateFee"].DataPropertyName == "DisplayFee",
                "history and actual fee binding");
            foreach (DataGridViewRow row in grid.Rows)
            {
                if (((Loan)row.DataBoundItem).IsReturned)
                {
                    row.Selected = true;
                    Check(!Find(desk, "btnReturn").Enabled, "history row is read-only");
                    break;
                }
            }
        }
        using (ReportsForm report = new ReportsForm())
        {
            Load(report);
            Check(Find(report, "lblHint").Text.Length > 0, "report instructions visible");
            RadioButton loansOnly = (RadioButton)Find(report, "rdoLoans");
            RadioButton contacts = (RadioButton)Find(report, "rdoContacts");
            DataGridView overdue = (DataGridView)Find(report, "dgvOverdue");
            Check(loansOnly.Checked && !contacts.Checked && !overdue.Columns["colMemberName"].Visible &&
                !overdue.Columns["colMemberPhone"].Visible && !overdue.Columns["colMemberEmail"].Visible,
                "report opens without member details");
            List<string[]> rows = (List<string[]>)Call(report, "BuildReportRows");
            Check(rows.Count == DbHelper.GetOverdueLoanCount() + 1 && rows[0].Length == 6 &&
                rows[1].Length == 6 && rows[0][2] == "Borrowed on", "six-column loan export");
            Loan first = (Loan)overdue.Rows[0].DataBoundItem;
            Check(first.MemberName == "" && first.MemberEmail == "" && first.MemberPhone == "",
                "loan-only query omits display and contact fields");
            string summary = Find(report, "lblSummary").Text;
            double totalFee = 0;
            foreach (Loan late in DbHelper.GetOverdueLoans(false)) totalFee += late.EstimatedLateFee;
            Check(summary.Contains(totalFee.ToString("N2")) &&
                rows[1][5] == first.EstimatedLateFee.ToString("F2", System.Globalization.CultureInfo.InvariantCulture),
                "local display amount and invariant CSV price");
            contacts.Checked = true;
            Check(!loansOnly.Checked && overdue.Columns["colMemberName"].Visible &&
                overdue.Columns["colMemberPhone"].Visible && overdue.Columns["colMemberEmail"].Visible,
                "contact view shows the three additional columns");
            rows = (List<string[]>)Call(report, "BuildReportRows");
            Loan contact = (Loan)overdue.Rows[0].DataBoundItem;
            Check(rows.Count == DbHelper.GetOverdueLoanCount() + 1 && rows[0].Length == 9 &&
                rows[1].Length == 9 && rows[1][2] == contact.MemberName && rows[1][3] == contact.MemberPhone &&
                rows[1][4] == contact.MemberEmail && contact.MemberName != "" && contact.MemberEmail != "",
                "nine-column contact export matches the selected view");
            loansOnly.Checked = true;
            rows = (List<string[]>)Call(report, "BuildReportRows");
            Check(!contacts.Checked && Find(report, "lblSummary").Text == summary &&
                !overdue.Columns["colMemberName"].Visible && rows[1].Length == 6 &&
                !Array.Exists(rows[1], x => x == contact.MemberPhone || x == contact.MemberEmail || x == contact.MemberName),
                "returning to loan view keeps fees and drops contact fields");
            Check(Find(report, "btnExport").Enabled, "nonempty export");
            Call(report, "ClearReport");
            Check(!Find(report, "btnExport").Enabled && ((DataGridView)Find(report, "dgvOverdue")).Rows.Count == 0,
                "invalidated report cannot be exported");
            foreach (Loan late in DbHelper.GetOverdueLoans(true)) DbHelper.ReturnBook(late.LoanId, late);
            Call(report, "btnRefresh_Click", null, EventArgs.Empty);
            Check(Find(report, "lblSummary").Text.Contains("Nothing") && !Find(report, "btnExport").Enabled, "empty report");
            report.Size = report.MinimumSize;
            report.PerformLayout();
            Check(Find(report, "lblTitle").Bottom <= Find(report, "lblSummary").Top, "report heading clears summary");
            Check(Find(report, "lblHint").Right < Find(report, "grpColumns").Left &&
                Find(report, "lblSummary").Right < Find(report, "grpColumns").Left &&
                loansOnly.Right < contacts.Left, "report options and hints fit at minimum size");
        }
    }

    private static void CheckEditor(Form form, string entity, string editor)
    {
        DataGridView grid = (DataGridView)Find(form, "dgv" + entity);
        Check(grid.Rows.Count > 1 && !grid.AutoGenerateColumns && grid.ReadOnly, entity + " grid");
        Check(!Find(form, "btnUpdate").Enabled && !Find(form, "btnDelete").Enabled, entity + " starts in add mode");
        Control field = Find(form, editor);
        field.Text = "Unsaved draft";
        ((Button)Find(form, "btnShowAll")).PerformClick();
        Check(field.Text == "Unsaved draft" && !grid.Enabled && !Find(form, "btnSearch").Enabled &&
            Find(form, "btnAdd").Enabled, entity + " cannot lose a new draft to navigation");
        field.Text = "";
        Check(grid.Enabled && Find(form, "btnSearch").Enabled, entity + " undo draft");
        grid.CurrentCell = grid.Rows[1].Cells[1];
        grid.Rows[1].Selected = true;
        Check(Find(form, editor).Text.Length > 0 && Find(form, "btnUpdate").Enabled, entity + " selection binding");
        string original = field.Text;
        field.Text = "Edited draft";
        ((Button)Find(form, "btnShowAll")).PerformClick();
        Check(!Find(form, "btnAdd").Enabled && Find(form, "btnUpdate").Enabled &&
            !Find(form, "btnDelete").Enabled && !grid.Enabled && field.Text == "Edited draft",
            entity + " cannot replace, duplicate or delete a draft");
        field.Text = original;
        Check(grid.Enabled && Find(form, "btnDelete").Enabled, entity + " restoring original unlocks browsing");
        grid.CurrentCell = grid.Rows[0].Cells[1];
        grid.Rows[0].Selected = true;
        Check(Find(form, editor).Text == Convert.ToString(grid.Rows[0].Cells[1].Value), entity + " changed selection");
        Find(form, "txtSearch").Text = Convert.ToString(grid.Rows[1].Cells[1].Value);
        ((Button)Find(form, "btnSearch")).PerformClick();
        Check(Find(form, editor).Text == "" && !Find(form, "btnDelete").Enabled &&
            !Find(form, "btnUpdate").Enabled && grid.SelectedRows.Count == 0, entity + " search cleared selection and editor");
        Find(form, "txtSearch").Text = "NoSuchRecord-XYZ";
        ((Button)Find(form, "btnSearch")).PerformClick();
        Check(grid.Rows.Count == 0 && Find(form, "btnShowAll").Enabled && !Find(form, "btnDelete").Enabled,
            entity + " empty results do not retain a target");
        ((Button)Find(form, "btnShowAll")).PerformClick();
        Check(grid.Rows.Count > 1 && grid.SelectedRows.Count == 0, entity + " recovery from empty search");
    }
}
