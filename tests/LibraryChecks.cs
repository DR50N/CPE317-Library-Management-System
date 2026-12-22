using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Drawing;
using System.Drawing.Imaging;
using System.Globalization;
using System.IO;
using System.Security.Cryptography;
using System.Text;
using System.Threading;
using System.Windows.Forms;
using LibraryManagementSystem.Data;
using LibraryManagementSystem.Forms;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

// This executable lives only in a freshly built test folder. Never use an existing database.
internal static partial class LibraryChecks
{
    private static readonly string Root = AppDomain.CurrentDomain.BaseDirectory;
    private static int checks;
    private static string stage;

    [STAThread]
    private static int Main()
    {
        Guid runId;
        string folder = new DirectoryInfo(Root).Name;
        if (!folder.StartsWith("check-") || !Guid.TryParseExact(folder.Substring(6), "N", out runId)
            || File.Exists(DbHelper.DatabasePath) || !BundledImagesOnly())
        {
            Console.Error.WriteLine("Refusing to test outside a new check folder.");
            return 2;
        }
        try
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Thread.CurrentThread.CurrentCulture = CultureInfo.GetCultureInfo("tr-TR");
            string adminPassword = Guid.NewGuid().ToString();
            string staffPassword = Guid.NewGuid().ToString();

            string[] names = { "Alex", "Sam", "Morgan", "Robin" };
            string[] team = { adminPassword, staffPassword, Guid.NewGuid().ToString(), Guid.NewGuid().ToString() };

            Stage("First run and account setup");
            Check(!DbInitializer.EnsureCreated(), "new library requests setup");
            Check(!DbInitializer.EnsureCreated() && DbHelper.GetTotalUsers() == 0, "cancelled setup is recoverable");
            Expect<LibraryRuleException>(() => DbInitializer.CreateSampleData(names, new[] {adminPassword, adminPassword, team[2], team[3]}), "distinct passwords");
            Expect<LibraryRuleException>(() => PasswordHasher.ValidateTeam(names, new[] { "", staffPassword, team[2], team[3] }, false), "empty password");
            Expect<LibraryRuleException>(() => DbInitializer.CreateSampleData(new[] { "alex", "ALEX", "C", "D" }, team),
                "case insensitive duplicates rejected");
            Expect<LibraryRuleException>(() => DbInitializer.CreateSampleData(new[] { "admin", "B", "C", "D" }, team),
                "shared logins rejected");
            SetupUsingForm(names, team);
            Check(DbInitializer.EnsureCreated(), "second launch skips seeding");
            CheckSeed();
            Expect<LibraryRuleException>(() => DbInitializer.CreateSampleData(names, team), "setup cannot repeat");
            CheckSeed();
            Check(Scalar("PRAGMA foreign_keys;") == "1" && Scalar("PRAGMA trusted_schema;") == "0", "connection protections");
            Console.WriteLine("SQLite {0}, {1}-bit process", Scalar("SELECT sqlite_version();"), IntPtr.Size * 8);
            Check(DbHelper.ToDbDate(new DateTime(2024, 2, 29)) == "2024-02-29" &&
                DbHelper.FromDbDate("2024-02-29").Day == 29, "invariant leap date");
            Expect<FormatException>(() => DbHelper.FromDbDate("31.12.2024"), "noncanonical dates rejected");

            Stage("Authentication and authorization");
            User admin = LoginUsingForm(names[0], adminPassword);
            User staff = DbHelper.Login(" " + names[1].ToUpperInvariant() + " ", staffPassword);
            Check(admin != null && admin.IsAdmin && staff != null && !staff.IsAdmin, "both roles");
            CheckClassDemo(admin);
            Check(DbHelper.Login(names[0], staffPassword) == null, "wrong password");
            Check(DbHelper.Login("", null) == null, "blank login");
            Check(typeof(User).GetProperty("PasswordHash") == null, "password hash stays out of UI");
            Check(!PasswordHasher.Verify(adminPassword, "unrecognized"), "invalid stored format");
            Check(PasswordHasher.Hash(adminPassword) != PasswordHasher.Hash(adminPassword), "random salt");
            CheckLegacyLogin(admin, adminPassword);
            Expect<LibraryRuleException>(() => DbInitializer.ResetSampleData(staff, staffPassword), "Librarian cannot reset");
            Expect<LibraryRuleException>(() => DbHelper.ChangeAccountPasswords(staff, staffPassword, names, team), "Librarian cannot manage passwords");
            CheckSeed();

            Stage("Catalogue, members and loans");
            CheckRecords();
            CheckLoans();
            CheckSimultaneousLoans();
            CheckFiles();
            CheckForms(admin, staff);

            Stage("Credential changes and sample reset");
            string newAdmin = Guid.NewGuid().ToString();
            string newStaff = Guid.NewGuid().ToString();
            int books = DbHelper.GetTotalBooks();
            int loans = DbHelper.GetAllLoans().Count;
            DbHelper.ChangeAccountPasswords(admin, adminPassword, names, new[] { newAdmin, newStaff, "", "" });
            Check(DbHelper.Login(names[2], team[2]) != null, "blank fields keep a password");
            Check(DbHelper.GetTotalBooks() == books && DbHelper.GetAllLoans().Count == loans, "rotation preserves library");
            Check(DbHelper.Login(names[0], adminPassword) == null, "old password replaced");
            Check(DbHelper.Login(names[1].ToUpperInvariant(), newStaff) != null, "Librarian password replaced");
            Expect<LibraryRuleException>(() => DbInitializer.ResetSampleData(admin, adminPassword), "old credentials cannot reset");
            Check(DbHelper.GetTotalBooks() == books && DbHelper.GetAllLoans().Count == loans, "failed reset changed nothing");
            DbInitializer.ResetSampleData(admin, newAdmin);
            adminPassword = newAdmin;
            Check(DbHelper.Login(names[3], team[3]) != null, "fourth participant preserved after reset");
            CheckSeed();
            Check(DbHelper.Login(names[0], adminPassword) != null, "new Admin can sign in after reset");
            CheckDemoSequence();
            Stage("Expanded catalogue, duplicate import and cover loading");
            Check(DbHelper.AddClassics() == 100 && DbHelper.AddClassics() == 0, "repeat import preserves stock");
            Check(DbHelper.GetTotalBooks() == 110 && DbHelper.GetAllLoans().Count == 11, "catalogue preserves loans");
            Check(DbHelper.SearchBooks("Jane Austen").Count > 0, "find collection author");
            foreach (Book book in DbHelper.GetAllBooks())
            {
                using (Image image = ImageStore.LoadImage(book.CoverImagePath))
                {
                    Check(image != null && image.Height > image.Width, "portrait cover " + book.BookId);
                }
            }
            using (BooksForm expanded = new BooksForm())
            {
                Load(expanded);
                DataGridView expandedGrid = (DataGridView)Find(expanded, "dgvBooks");
                Check(expandedGrid.RowCount == 110, "expanded grid");
                expandedGrid.Rows[0].Selected = true;
                Check(((PictureBox)Find(expanded, "picCover")).Image != null, "selected classic opens a cover");
                SaveView(expanded, "-collection");
                expandedGrid.FirstDisplayedScrollingRowIndex = 96;
                Application.DoEvents();
                Check(expandedGrid.Rows[96].Cells["colCover"].FormattedValue is Image, "covers after scrolling");
            }
            using (MainForm fullDashboard = new MainForm(DbHelper.Login(names[0], adminPassword)))
            {
                Load(fullDashboard);
                Check(Find(fullDashboard, "lblBooksValue").Text == "110", "expanded dashboard title count");
                Check(Find(fullDashboard, "lblLateFee1").Text == "14 TL" &&
                    Find(fullDashboard, "lblLateFee2").Text == "", "single remaining fee clears unused row");
                SaveView(fullDashboard, "-after-return");
            }
            CheckStock();
            Check(Scalar("PRAGMA integrity_check;") == "ok" && Scalar("PRAGMA foreign_key_check;") == "", "database integrity");

            CheckReplacement(newAdmin, names);
            Stage("Recovery on a partial database");
            Execute("DELETE FROM Users;");
            Expect<LibraryRuleException>(() => DbInitializer.EnsureCreated(), "missing users block automatic reseeding");
            Check(DbHelper.GetTotalBooks() == 110 && DbHelper.GetAllLoans().Count == 11 &&
                DbHelper.GetTotalUsers() == 0, "partial records preserved");
            // A missing table must not be silently recreated in an existing file.
            Execute("ALTER TABLE Users RENAME TO SavedAccounts;");
            Expect<LibraryRuleException>(() => DbInitializer.EnsureCreated(), "missing table detected");
            Check(Scalar("SELECT COUNT(*) FROM sqlite_master WHERE name = 'Users';") == "0", "no partial repair");
            Console.WriteLine("PASS: {0} checks", checks);
            return 0;
        }
        catch (Exception error)
        {
            Console.Error.WriteLine("FAIL in {0} after {1} checks ({2})", stage, checks, error.GetBaseException().GetType().Name);
            if (error is CheckFailure)
            {
                Console.Error.WriteLine(error.Message);
            }
            Console.Error.WriteLine(error.GetBaseException().StackTrace);
            return 1;
        }
    }

    private static bool BundledImagesOnly()
    {
        if (!Directory.Exists(ImageStore.ImagesFolderPath)) return false;
        string[] files = Directory.GetFiles(ImageStore.ImagesFolderPath);
        foreach (string file in files)
        {
            string name = Path.GetFileName(file);
            if (!name.StartsWith("cover_se_") && !name.StartsWith("cover_course_")) return false;
        }
        return files.Length == 110;
    }

    private static void Stage(string title)
    {
        stage = title;
        Console.WriteLine("-- " + title);
    }

    private sealed class CheckFailure : Exception
    {
        public CheckFailure(string name) : base(name) { }
    }

    private static void Check(bool passed, string name)
    {
        if (!passed) throw new CheckFailure(name);
        checks++;
    }

    private static void Expect<T>(Action action, string name, string words = null) where T : Exception
    {
        try
        {
            action();
        }
        catch (T ex)
        {
            Check(words == null || ex.Message.Contains(words), name);
            return;
        }
        throw new CheckFailure(name);
    }

    // Only test-fixture setup and direct assertions use these fixed SQL statements.
    private static string Scalar(string sql)
    {
        using (SQLiteConnection connection = DbHelper.GetConnection())
        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
        {
            return Convert.ToString(command.ExecuteScalar(), CultureInfo.InvariantCulture);
        }
    }

    private static void Execute(string sql)
    {
        using (SQLiteConnection connection = DbHelper.GetConnection())
        using (SQLiteCommand command = new SQLiteCommand(sql, connection))
        {
            command.ExecuteNonQuery();
        }
    }

    private static void CheckSeed()
    {
        Check(DbHelper.GetTotalUsers() == 4 && DbHelper.GetTotalBooks() == 10 && DbHelper.GetTotalMembers() == 5, "seed counts");
        Check(DbHelper.GetAllLoans().Count == 10 && DbHelper.GetActiveLoanCount() == 5, "seed loans");
        Check(DbHelper.GetOverdueLoanCount() == 2 && DbHelper.GetOverdueLoans().Count == 2, "seed overdue");
        Check(DbHelper.GetAllLoans()[0].MemberEmail == "" && DbHelper.GetActiveLoans()[0].MemberPhone == "",
            "lending desk does not fetch contact details");
        Loan summary = DbHelper.GetOverdueLoans()[0];
        Check(summary.MemberEmail == "" && summary.MemberPhone == "" && summary.MemberName == "",
            "default overdue query omits personal details");
        Check(DbHelper.GetOverdueLoans(true)[0].MemberEmail != "" && DbHelper.GetOverdueLoans(true)[0].MemberPhone != "",
            "overdue report receives contact details");
        List<BorrowStat> stats = DbHelper.GetTopBorrowedBooks(5);
        Check(stats.Count == 5 && stats[0].TimesBorrowed == 3 && stats[0].BookId == 1, "top five");
        CheckStock();
    }

    private static void CheckDemoSequence()
    {
        Stage("Ten-minute demo sequence on a freshly reset library");
        DbHelper.InsertBook(new Book("Desk Atlas", "Course Team", "Test", DateTime.Today.Year, 1));
        Book atlas = DbHelper.SearchBooks("Atlas")[0];
        atlas.TotalCopies = 2;
        DbHelper.UpdateBook(atlas);
        Check(DbHelper.GetBookById(atlas.BookId).AvailableCopies == 2, "practice book edited");
        DbHelper.DeleteBook(atlas.BookId);
        Check(DbHelper.SearchBooks("Atlas").Count == 0, "unused practice book removed");

        DbHelper.BorrowBook(1, 2, DateTime.Today.AddDays(Loan.DEFAULT_LOAN_DAYS));
        Loan recent = DbHelper.GetAllLoans()[0];
        Check(recent.LoanId == 11 && recent.BookId == 1 && recent.MemberId == 2 &&
            DbHelper.GetBookById(1).AvailableCopies == 2, "demo checkout");
        Check(DbHelper.ReturnBook(recent.LoanId, recent) == 0 && DbHelper.GetBookById(1).AvailableCopies == 3 &&
            DbHelper.GetTopBorrowedBooks(5)[0].TimesBorrowed == 4, "demo return and chart history");

        using (ReportsForm report = new ReportsForm())
        {
            Load(report);
            string file = Path.Combine(Root, "demo-loans.csv");
            CsvExporter.Save(file, (List<string[]>)Call(report, "BuildReportRows"));
            string[] rows = File.ReadAllLines(file);
            Check(rows.Length == 3 && rows[0].Split(',').Length == 6 && rows[1].EndsWith(",12,24.00") &&
                rows[2].EndsWith(",7,14.00") && !File.ReadAllText(file).Contains("Demo Reader"), "loan-only CSV on disk");
            ((RadioButton)Find(report, "rdoContacts")).Checked = true;
            file = Path.Combine(Root, "demo-contacts.csv");
            CsvExporter.Save(file, (List<string[]>)Call(report, "BuildReportRows"));
            rows = File.ReadAllLines(file);
            Check(rows.Length == 3 && rows[0].Split(',').Length == 9 && rows[1].Contains("Demo Reader 4") &&
                rows[2].Contains("Demo Reader 1"), "contact CSV on disk with fictional rows");
        }
        Loan late = DbHelper.GetActiveLoans()[0];
        Check(late.LoanId == 5 && DbHelper.ReturnBook(5, late) == 24, "loan five charged 24 TL");
        Check(DbInitializer.EnsureCreated() && DbHelper.GetOverdueLoanCount() == 1 &&
            DbHelper.GetOverdueLoans()[0].DisplayFee == 14, "one 14 TL estimate after reopening");
        CheckStock();
    }

    private static void CheckStock()
    {
        Check(Scalar(@"SELECT COUNT(*) FROM Books b WHERE b.AvailableCopies != b.TotalCopies -
            (SELECT COUNT(*) FROM Loans l WHERE l.BookId = b.BookId AND l.ReturnDate IS NULL);") == "0",
            "all stored copy counts agree with open loans");
    }

    private static void CheckLegacyLogin(User user, string password)
    {
        // Simulate an older course account with a fresh random password.
        using (SHA256 sha = SHA256.Create())
        using (SQLiteConnection connection = DbHelper.GetConnection())
        using (SQLiteCommand command = new SQLiteCommand("UPDATE Users SET PasswordHash = @hash WHERE UserId = @id;", connection))
        {
            byte[] bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
            command.Parameters.AddWithValue("@hash", BitConverter.ToString(bytes).Replace("-", "").ToLowerInvariant());
            command.Parameters.AddWithValue("@id", user.Id);
            command.ExecuteNonQuery();
        }
        User old = DbHelper.Login(user.Username, password);
        Check(old != null && old.IsAdmin && old.Id == user.Id, "legacy SHA-256 account compatibility");
    }

    private static void CheckRecords()
    {
        Check(Validation.IsValidEmail("reader+test@example.invalid") && !Validation.IsValidEmail("bad..format@example.invalid")
            && !Validation.IsValidEmail("reader@"), "email validation");
        Check(Validation.IsValidPhone(new string('0', 10)) && !Validation.IsValidPhone(new string('0', 16))
            && !Validation.IsValidPhone("1234 567890") && !Validation.IsValidPhone("123456789a"), "phone validation");
        Expect<LibraryRuleException>(() => DbHelper.InsertMember(new Member()), "empty member");
        Expect<LibraryRuleException>(() => DbHelper.InsertBook(new Book()), "empty book");
        Book book = new Book("Reader's 100%_!", "Test author", "Test", 2020, 2);
        book.AvailableCopies = 0;
        DbHelper.InsertBook(book);
        List<Book> found = DbHelper.SearchBooks("%_!");
        Check(found.Count == 1 && found[0].AvailableCopies == 2, "literal search and copies on insert");
        Check(DbHelper.SearchBooks("Reader's").Count == 1, "apostrophe search");
        int id = found[0].BookId;
        Book edit = DbHelper.GetBookById(id);
        edit.Title = "Revised title";
        DbHelper.UpdateBook(edit, found[0]);
        Check(DbHelper.GetBookById(id).Title == edit.Title, "book update");
        Expect<LibraryRuleException>(() => DbHelper.UpdateBook(edit, found[0]), "stale book edit");
        Expect<LibraryRuleException>(() => DbHelper.DeleteBook(id, found[0]), "stale book deletion");
        DbHelper.DeleteBook(id, edit);
        Check(DbHelper.GetBookById(id) == null, "book removal");
        Expect<LibraryRuleException>(() => DbHelper.UpdateBook(edit), "missing book cannot be updated");
        Expect<LibraryRuleException>(() => DbHelper.DeleteBook(id), "missing book cannot be deleted twice");

        Member member = new Member(0, "Desk_100%", "demo@example.invalid", new string('0', 10));
        member.JoinDate = DateTime.Today.AddDays(1);
        Expect<LibraryRuleException>(() => DbHelper.InsertMember(member), "future join date");
        member.JoinDate = DateTime.Today;
        DbHelper.InsertMember(member);
        List<Member> members = DbHelper.SearchMembers("_100%");
        Check(members.Count == 1, "literal member search");
        member = DbHelper.GetMemberById(members[0].Id);
        member.Address = "Desk";
        DbHelper.UpdateMember(member, members[0]);
        Check(DbHelper.GetMemberById(member.Id).Address == member.Address, "member update");
        Expect<LibraryRuleException>(() => DbHelper.UpdateMember(member, members[0]), "stale member edit");
        Expect<LibraryRuleException>(() => DbHelper.DeleteMember(member.Id, members[0]), "stale member deletion");
        DbHelper.DeleteMember(member.Id, member);
        Check(DbHelper.GetMemberById(member.Id) == null, "member removal");
        Expect<LibraryRuleException>(() => DbHelper.UpdateMember(member), "missing member cannot be updated");
        Expect<LibraryRuleException>(() => DbHelper.DeleteMember(member.Id), "missing member cannot be deleted twice");
        Expect<LibraryRuleException>(() => DbHelper.DeleteBook(1), "active book message", "still borrowed");
        Expect<LibraryRuleException>(() => DbHelper.DeleteBook(5), "historical book message", "history");
        Expect<LibraryRuleException>(() => DbHelper.DeleteMember(1), "active member message", "still borrowed");
        Expect<LibraryRuleException>(() => DbHelper.DeleteMember(2), "historical member message", "history");
    }

    private static void CheckLoans()
    {
        DateTime today = DateTime.Today;
        Check(new Loan { DueDate = today }.Status == "Due today", "due today is still on time");
        Member member = DbHelper.GetMemberById(2);
        DateTime originalJoinDate = member.JoinDate;
        member.JoinDate = today;
        Expect<LibraryRuleException>(() => DbHelper.UpdateMember(member), "join date after returned history", "first loan");
        Check(DbHelper.GetMemberById(2).JoinDate == originalJoinDate, "join date preserved on refusal");
        member.JoinDate = today.AddDays(-45);
        DbHelper.UpdateMember(member);
        Check(DbHelper.GetMemberById(2).JoinDate == member.JoinDate, "joining on the first loan day is valid");

        Loan pending = DbHelper.GetActiveLoans()[0];
        Member borrower = DbHelper.GetMemberById(pending.MemberId);
        string name = borrower.FullName;
        borrower.FullName = "Corrected name";
        DbHelper.UpdateMember(borrower);
        Expect<LibraryRuleException>(() => DbHelper.ReturnBook(pending.LoanId, pending), "member changed during confirmation");
        borrower.FullName = name;
        DbHelper.UpdateMember(borrower);
        Book renamed = DbHelper.GetBookById(pending.BookId);
        renamed.Title = "Corrected title";
        DbHelper.UpdateBook(renamed);
        Expect<LibraryRuleException>(() => DbHelper.ReturnBook(pending.LoanId, pending), "book changed during confirmation");
        renamed.Title = pending.BookTitle;
        DbHelper.UpdateBook(renamed);
        Check(DbHelper.GetActiveLoanCount() == 5, "stale confirmations leave loans open");
        CheckStock();
        Check(Loan.CalculateLateFee(today, today) == 0 && Loan.CalculateLateFee(today, today.AddDays(-1)) == 0,
            "on time or early");
        Loan historical = new Loan { DueDate = today.AddDays(-1).AddHours(23), ReturnDate = today, LateFee = 7 };
        Check(historical.DaysLate == 1 && historical.DisplayFee == 7 && !historical.IsOverdue, "calendar days and charged fee");
        Expect<LibraryRuleException>(() => DbHelper.BorrowBook(1, 1, today.AddDays(-1)), "past due date");
        Expect<LibraryRuleException>(() => DbHelper.BorrowBook(1, 0, today), "missing member");
        Expect<LibraryRuleException>(() => DbHelper.BorrowBook(0, 1, today), "missing book");

        Book before = DbHelper.GetBookById(1);
        DbHelper.BorrowBook(1, 1, today);
        DbHelper.UpdateBook(before);
        Check(DbHelper.GetBookById(1).AvailableCopies == 2, "stale inventory recalculated in transaction");
        before.TotalCopies = 1;
        Expect<LibraryRuleException>(() => DbHelper.UpdateBook(before), "cannot reduce total below outstanding copies");
        CheckStock();

        DbHelper.InsertBook(new Book("Single copy", "Test author", "QA", 2020, 1));
        Book single = DbHelper.SearchBooks("Single copy")[0];
        DbHelper.BorrowBook(single.BookId, 1, today);
        Check(DbHelper.GetBookById(single.BookId).AvailableCopies == 0 && DbHelper.GetOverdueLoanCount() == 2,
            "last copy borrowed and due today");
        Expect<LibraryRuleException>(() => DbHelper.BorrowBook(single.BookId, 1, today), "last copy protected");
        Check(DbHelper.GetActiveLoanCountForBook(single.BookId) == 1, "no duplicate loan");
        Loan lastLoan = DbHelper.GetAllLoans()[0];
        Check(lastLoan.BookId == single.BookId && DbHelper.ReturnBook(lastLoan.LoanId, lastLoan) == 0, "return today");
        Expect<LibraryRuleException>(() => DbHelper.ReturnBook(lastLoan.LoanId), "cannot return twice");
        CheckStock();

        Loan overdue = DbHelper.GetOverdueLoans(true)[0];
        Check(DbHelper.ReturnBook(overdue.LoanId, overdue) == overdue.DaysLate * 2, "2 TL per missed day");
        Check(DbHelper.GetOverdueLoanCount() == 1 && DbHelper.GetOverdueLoans().Count == 1, "overdue report updated");
        CheckStock();

        // In an isolated fixture, a full shelf prevents the second half of the return.
        Execute("UPDATE Books SET AvailableCopies = TotalCopies WHERE BookId = 1;");
        Expect<LibraryRuleException>(() => DbHelper.BorrowBook(1, 1, today), "inconsistent stock blocks lending");
        int activeBefore = DbHelper.GetActiveLoanCount();
        int loanId = int.Parse(Scalar("SELECT MIN(LoanId) FROM Loans WHERE BookId = 1 AND ReturnDate IS NULL;"));
        Expect<LibraryRuleException>(() => DbHelper.ReturnBook(loanId), "inconsistent shelf blocks return");
        Check(DbHelper.GetActiveLoanCount() == activeBefore, "failed return rolls back loan stamp");
        DbHelper.UpdateBook(DbHelper.GetBookById(1));
        CheckStock();
    }

    private static void CheckSimultaneousLoans()
    {
        Stage("Two borrowers requesting the last copy");
        DbHelper.InsertBook(new Book("Shared copy", "Test author", "QA", 2020, 1));
        Book book = DbHelper.SearchBooks("Shared copy")[0];
        int succeeded = 0;
        int refused = 0;
        Exception unexpected = null;
        using (ManualResetEvent start = new ManualResetEvent(false))
        {
            ThreadStart request = delegate
            {
                start.WaitOne();
                try
                {
                    DbHelper.BorrowBook(book.BookId, 1, DateTime.Today, book);
                    Interlocked.Increment(ref succeeded);
                }
                catch (LibraryRuleException)
                {
                    Interlocked.Increment(ref refused);
                }
                catch (Exception ex)
                {
                    unexpected = ex;
                }
            };
            Thread first = new Thread(request);
            Thread second = new Thread(request);
            first.Start();
            second.Start();
            start.Set();
            first.Join();
            second.Join();
        }
        if (unexpected != null) throw unexpected;
        Check(succeeded == 1 && refused == 1 && DbHelper.GetActiveLoanCountForBook(book.BookId) == 1,
            "exactly one borrower receives the last copy");
        CheckStock();
    }

    private static void CheckFiles()
    {
        Stage("Images and CSV");
        string source = Path.Combine(Root, "picture.png");
        using (Bitmap bitmap = new Bitmap(1600, 800))
        {
            bitmap.Save(source, ImageFormat.Png);
        }
        string relative;
        using (Image preview = ImageStore.ReadPicture(source))
        {
            Check(preview.Width == 1200 && preview.Height == 600, "large cover rescaled proportionally");
            Check(BundledImagesOnly(), "preview writes nothing");
            relative = ImageStore.SaveCover(preview);
        }
        Check(!Path.IsPathRooted(relative) && File.Exists(ImageStore.GetFullPath(relative)), "relative cover saved");
        using (Image cover = ImageStore.LoadImage(relative))
        {
            Check(cover != null && cover.Width == 1200, "cover loads");
            using (File.Open(ImageStore.GetFullPath(relative), FileMode.Open, FileAccess.ReadWrite, FileShare.None))
            {
                Check(true, "cover file released");
            }
        }
        Check(ImageStore.GetFullPath("other.png") == null && ImageStore.GetFullPath(source) == null &&
            ImageStore.GetFullPath(@"Images\nested\cover.png") == null, "non-cover paths rejected before disk access");
        Check(ImageStore.LoadImage(@"Images\cover_missing.jpg") == null, "missing cover tolerated");
        string wrongType = Path.Combine(Root, "wrong.jpg");
        File.Copy(source, wrongType);
        Expect<InvalidDataException>(() => ImageStore.ReadPicture(wrongType), "image content and extension must match");
        using (FileStream stream = File.Create(wrongType))
        {
            stream.SetLength(ImageStore.MAX_FILE_BYTES + 1);
        }
        Expect<InvalidDataException>(() => ImageStore.ReadPicture(wrongType), "cover size limit");

        string path = Path.Combine(Root, "report.csv");
        List<string[]> rows = new List<string[]>();
        rows.Add(new[] { "I\u011fd\u0131r", "A, B", "A\"B", "line\nbreak", null });
        rows.Add(new[] { "=label", " +label", "-label", "@label", "\uff1dlabel", "a;b" });
        CsvExporter.Save(path, rows);
        byte[] bytes = File.ReadAllBytes(path);
        Check(bytes[0] == 239 && bytes[1] == 187 && bytes[2] == 191, "UTF-8 byte order mark");
        string text = File.ReadAllText(path);
        Check(text.StartsWith("I\u011fd\u0131r,\"A, B\",\"A\"\"B\",\"line\nbreak\","), "CSV quoting and Turkish text");
        Check(text.Contains("\"\t=label\",\"\t +label\",\"\t-label\",\"\t@label\",\"\t\uff1dlabel\",\"a;b\""),
            "formula-like labels exported as text");
        Expect<ArgumentException>(() => CsvExporter.Save(Path.Combine(Root, "report.txt"), rows), "CSV extension only");
        using (File.Open(path, FileMode.Open, FileAccess.Read, FileShare.None))
        {
            Expect<IOException>(() => CsvExporter.Save(path, new string[][] { new[] { "replacement" } }), "locked file");
        }
        Check(File.ReadAllText(path) == text, "failed save preserved previous CSV");
        CsvExporter.Save(path, new string[][] { new[] { "replacement" } });
        Check(File.ReadAllText(path).Trim() == "replacement", "successful overwrite");
    }
}
