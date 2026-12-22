using System;
using System.Collections.Generic;
using System.Data.SQLite;
using System.Globalization;
using System.IO;
using LibraryManagementSystem.Helpers;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// The single place in the project that talks to the database.
    /// Every value that comes from the user travels as a parameter, never
    /// as text glued into the SQL.
    /// </summary>
    public static class DbHelper
    {
        // Every date is stored as text in this exact format, so comparing two
        // dates as plain strings in SQL gives the correct chronological result.
        public const string DATE_FORMAT = "yyyy-MM-dd";

        private const string DATABASE_FILE_NAME = "library.db";

        /// <summary>
        /// Full path of the database file, which lives next to the exe.
        /// </summary>
        public static string DatabasePath
        {
            get { return Path.Combine(AppDomain.CurrentDomain.BaseDirectory, DATABASE_FILE_NAME); }
        }

        /// <summary>
        /// Opens a connection and switches foreign key checking on. SQLite
        /// leaves it off by default and the setting applies per connection,
        /// so every single connection has to turn it on again.
        /// </summary>
        public static SQLiteConnection GetConnection()
        {
            return OpenConnection(false);
        }

        internal static SQLiteConnection OpenConnection(bool allowCreation)
        {
            SQLiteConnectionStringBuilder settings = new SQLiteConnectionStringBuilder();
            settings.DataSource = DatabasePath;
            settings.Version = 3;
            settings.FailIfMissing = !allowCreation;
            settings.DefaultTimeout = 5;

            SQLiteConnection connection = new SQLiteConnection(settings.ConnectionString);
            try
            {
                connection.Open();
                using (SQLiteCommand command = new SQLiteCommand(
                    "PRAGMA trusted_schema = OFF; PRAGMA foreign_keys = ON;", connection))
                {
                    command.ExecuteNonQuery();
                }
                return connection;
            }
            catch
            {
                connection.Dispose();
                throw;
            }
        }

        // ----------------------------------------------------------------
        //  Dates
        // ----------------------------------------------------------------

        public static string ToDbDate(DateTime value)
        {
            return value.ToString(DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        public static DateTime FromDbDate(string value)
        {
            return DateTime.ParseExact(value, DATE_FORMAT, CultureInfo.InvariantCulture);
        }

        // ----------------------------------------------------------------
        //  Counts for the dashboard
        // ----------------------------------------------------------------

        public static int GetTotalBooks()
        {
            return CountRows("SELECT COUNT(*) FROM Books;");
        }

        public static int GetTotalMembers()
        {
            return CountRows("SELECT COUNT(*) FROM Members;");
        }

        public static int GetTotalUsers()
        {
            return CountRows("SELECT COUNT(*) FROM Users;");
        }

        public static int GetActiveLoanCount()
        {
            return CountRows("SELECT COUNT(*) FROM Loans WHERE ReturnDate IS NULL;");
        }

        /// <summary>
        /// A loan is overdue when it has not been returned yet and its due
        /// date is already in the past.
        /// </summary>
        public static int GetOverdueLoanCount()
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                "SELECT COUNT(*) FROM Loans WHERE ReturnDate IS NULL AND DueDate < @today;", connection))
            {
                command.Parameters.AddWithValue("@today", ToDbDate(DateTime.Today));
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        // ----------------------------------------------------------------
        //  Login and account changes
        // ----------------------------------------------------------------

        /// <summary>
        /// Returns the matching user, or null when the username does not
        /// exist or the password is wrong. The typed password is hashed and
        /// only the two hashes are compared, so the real password is never
        /// read back out of the database.
        /// </summary>
        public static User Login(string username, string password)
        {
            if (!Validation.IsFilled(username) || username.Length > 50 || string.IsNullOrEmpty(password) ||
                password.Length > 128)
            {
                return null;
            }

            using (SQLiteConnection connection = GetConnection())
            {
                return Authenticate(connection, null, username.Trim(), password);
            }
        }

        private static User Authenticate(SQLiteConnection connection, SQLiteTransaction transaction,
            string username, string password)
        {
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT UserId, Username, PasswordHash, FullName, Role, CreatedAt
                FROM Users WHERE Username = @username COLLATE NOCASE;", connection, transaction))
            {
                command.Parameters.AddWithValue("@username", username);

                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    if (!reader.Read())
                    {
                        return null;
                    }

                    if (!PasswordHasher.Verify(password, ReadText(reader, "PasswordHash")))
                    {
                        return null;
                    }

                    User user = ReadUser(reader);
                    if (reader.Read() || (user.Role != User.ROLE_ADMIN && user.Role != User.ROLE_LIBRARIAN))
                    {
                        return null;
                    }
                    return user;
                }
            }
        }

        internal static void CheckAdminRole(User currentUser)
        {
            if (currentUser == null || !currentUser.IsAdmin)
            {
                throw new LibraryRuleException("Only an Admin can do this.");
            }
        }

        internal static void RequireAdmin(SQLiteConnection connection, SQLiteTransaction transaction,
            User currentUser, string currentPassword)
        {
            CheckAdminRole(currentUser);
            User verified = Authenticate(connection, transaction, currentUser.Username, currentPassword);
            if (verified == null || !verified.IsAdmin || verified.Id != currentUser.Id)
            {
                throw new LibraryRuleException("The Admin account could not be verified. Check the current password.");
            }
        }

        public static bool HasOriginalAccounts()
        {
            using (SQLiteConnection connection = GetConnection())
                return HasOriginalAccounts(connection, null);
        }

        private static bool HasOriginalAccounts(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT COUNT(*) = 2 AND SUM(Username = 'admin' COLLATE NOCASE AND Role = 'Admin') = 1
                    AND SUM(Username = 'librarian' COLLATE NOCASE AND Role = 'Librarian') = 1 FROM Users;",
                connection, transaction))
                return Convert.ToInt32(command.ExecuteScalar()) == 1;
        }

        // The old logins stay valid until every new account has been saved successfully.
        public static void ReplaceOriginalAccounts(string currentPassword, string[] names, string[] passwords)
        {
            PasswordHasher.ValidateTeam(names, passwords, false);
            if (Array.IndexOf(passwords, currentPassword) >= 0)
                throw new LibraryRuleException("Choose new passwords different from the current administrator password.");
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                if (!HasOriginalAccounts(connection, transaction))
                    throw new LibraryRuleException("The original accounts have changed. Reopen the application.");
                User admin = Authenticate(connection, transaction, "admin", currentPassword);
                if (admin == null || !admin.IsAdmin)
                    throw new LibraryRuleException("Check the current administrator password. No accounts have changed.");
                string[] hashes = PasswordHasher.HashTeam(passwords);
                DbInitializer.CreateTeam(connection, transaction, names, hashes);
                using (SQLiteCommand remove = new SQLiteCommand(@"
                    DELETE FROM Users WHERE Username COLLATE NOCASE IN ('admin','librarian');", connection, transaction))
                {
                    if (remove.ExecuteNonQuery() != 2)
                        throw new LibraryRuleException("Account replacement stopped. The original accounts were kept.");
                }
                transaction.Commit();
            }
        }

        public static string[] GetTeamNames(User currentUser)
        {
            CheckAdminRole(currentUser);
            List<string> names = new List<string>();
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand("SELECT Username FROM Users ORDER BY Role, UserId;", connection))
            using (SQLiteDataReader reader = command.ExecuteReader())
                while (reader.Read()) names.Add(reader.GetString(0));
            if (names.Count != 4 || names[0] != currentUser.Username)
                throw new LibraryRuleException("The team has changed. Close the library and sign in again.");
            return names.ToArray();
        }

        public static void ChangeAccountPasswords(User currentUser, string currentPassword,
            string[] names, string[] passwords)
        {
            CheckAdminRole(currentUser);
            PasswordHasher.ValidateTeam(names, passwords, true);
            if (Array.IndexOf(passwords, currentPassword) >= 0)
                throw new LibraryRuleException("Choose a different password from the current administrator password.");
            string[] hashes = PasswordHasher.HashTeam(passwords);
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                RequireAdmin(connection, transaction, currentUser, currentPassword);
                for (int i = 0; i < names.Length; i++)
                {
                    if (hashes[i] == null) continue;
                    using (SQLiteCommand command = new SQLiteCommand(@"
                        UPDATE Users SET PasswordHash = @hash WHERE Username = @username AND Role = @role;",
                        connection, transaction))
                    {
                        command.Parameters.AddWithValue("@hash", hashes[i]);
                        command.Parameters.AddWithValue("@username", names[i]);
                        command.Parameters.AddWithValue("@role", i == 0 ? User.ROLE_ADMIN : User.ROLE_LIBRARIAN);
                        RequireOneChange(command);
                    }
                }
                transaction.Commit();
            }
        }

        // ----------------------------------------------------------------
        //  Books
        // ----------------------------------------------------------------

        public static List<Book> GetAllBooks()
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT BookId, Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath
                 FROM Books ORDER BY Title, BookId;", connection))
            {
                return ReadBookList(command);
            }
        }

        /// <summary>
        /// Searches title, author and category at the same time. The
        /// keyword is a parameter, so a quote or a semicolon in it is just
        /// text and cannot change the query.
        /// </summary>
        public static List<Book> SearchBooks(string keyword)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT BookId, Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath
                FROM Books
                WHERE Title LIKE @keyword ESCAPE '!' OR Author LIKE @keyword ESCAPE '!'
                   OR Category LIKE @keyword ESCAPE '!'
                ORDER BY Title, BookId;", connection))
            {
                command.Parameters.AddWithValue("@keyword", SearchPattern(keyword));
                return ReadBookList(command);
            }
        }

        private static string SearchPattern(string keyword)
        {
            // A title containing 100% or an underscore should be searchable literally.
            string text = (keyword ?? string.Empty).Trim();
            return "%" + text.Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";
        }

        /// <summary>Only books that have a copy on the shelf right now.</summary>
        public static List<Book> GetAvailableBooks()
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT BookId, Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath
                 FROM Books WHERE AvailableCopies > 0 ORDER BY Title, BookId;", connection))
            {
                return ReadBookList(command);
            }
        }

        public static Book GetBookById(int bookId)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                return GetBookById(connection, null, bookId);
            }
        }

        private static Book GetBookById(SQLiteConnection connection, SQLiteTransaction transaction, int bookId)
        {
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT BookId, Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath
                 FROM Books WHERE BookId = @bookId;", connection, transaction))
            {
                command.Parameters.AddWithValue("@bookId", bookId);
                List<Book> books = ReadBookList(command);
                if (books.Count == 0)
                {
                    return null;
                }
                return books[0];
            }
        }

        public static void InsertBook(Book book)
        {
            ValidateBook(book);
            book.AvailableCopies = book.TotalCopies;
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO Books (Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath)
                 VALUES (@title, @author, @category, @year, @totalCopies, @availableCopies, @coverImagePath);",
                connection))
            {
                AddBookParameters(command, book);
                RequireOneChange(command);
            }
        }

        // A repeated import skips titles already held, including any copies currently out on loan.
        public static int AddClassics()
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                int count = AddClassics(connection, transaction);
                transaction.Commit();
                return count;
            }
        }

        internal static int AddClassics(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            int count = 0;
            const string sql = @"INSERT INTO Books (Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath)
                SELECT @title, @author, @category, @year, @totalCopies, @availableCopies, @coverImagePath
                WHERE NOT EXISTS (SELECT 1 FROM Books WHERE
                    TRIM(Title) = @title COLLATE NOCASE AND TRIM(Author) = @author COLLATE NOCASE);";
            using (Stream source = typeof(DbHelper).Assembly.GetManifestResourceStream("LibraryManagementSystem.Catalogue.tsv"))
            using (StreamReader reader = new StreamReader(source))
            {
                reader.ReadLine(); // Column names
                string line;
                while ((line = reader.ReadLine()) != null)
                {
                    string[] fields = line.Split('\t');
                    int year = int.Parse(fields[3], CultureInfo.InvariantCulture);
                    Book book = new Book(fields[0], fields[1], fields[2], year, 1);
                    book.CoverImagePath = Path.Combine(ImageStore.IMAGES_FOLDER_NAME, fields[4]);
                    ValidateBook(book);
                    if (!File.Exists(ImageStore.GetFullPath(book.CoverImagePath)))
                    {
                        throw new LibraryRuleException("A collection cover is missing. Restore the Images folder and try again.");
                    }
                    using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                    {
                        AddBookParameters(command, book);
                        count += command.ExecuteNonQuery();
                    }
                }
            }
            return count;
        }

        public static void UpdateBook(Book book, Book original = null)
        {
            ValidateBook(book);
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                CheckBook(connection, transaction, book.BookId, original);
                // Count and write under the same lock, even if the editor has been open for hours.
                int copiesOut = CountWithId(connection, transaction,
                    "SELECT COUNT(*) FROM Loans WHERE BookId = @id AND ReturnDate IS NULL;", book.BookId);
                if (book.TotalCopies < copiesOut)
                {
                    throw new LibraryRuleException("The total must be at least " + copiesOut +
                        " because that many copies are still borrowed.");
                }
                book.AvailableCopies = book.TotalCopies - copiesOut;
                using (SQLiteCommand command = new SQLiteCommand(@"
                    UPDATE Books SET Title = @title, Author = @author, Category = @category, Year = @year,
                        TotalCopies = @totalCopies, AvailableCopies = @availableCopies, CoverImagePath = @coverImagePath
                    WHERE BookId = @bookId;", connection, transaction))
                {
                    AddBookParameters(command, book);
                    command.Parameters.AddWithValue("@bookId", book.BookId);
                    RequireOneChange(command);
                }
                transaction.Commit();
            }
        }

        private static Book CheckBook(SQLiteConnection connection, SQLiteTransaction transaction,
            int bookId, Book original)
        {
            Book current = GetBookById(connection, transaction, bookId);
            // Availability changes during normal borrowing. Check only the fields edited by staff.
            if (current == null || (original != null && (original.BookId != bookId ||
                current.Title != original.Title || current.Author != original.Author ||
                current.Category != original.Category || current.Year != original.Year ||
                current.TotalCopies != original.TotalCopies || current.CoverImagePath != original.CoverImagePath)))
            {
                throw new LibraryRuleException("That book was changed or removed. Refresh the list and select it again.");
            }
            return current;
        }

        public static void DeleteBook(int bookId, Book original = null)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                CheckBook(connection, transaction, bookId, original);
                CheckLoanHistory(connection, transaction,
                    "SELECT COUNT(*), COUNT(ReturnDate) FROM Loans WHERE BookId = @id;", bookId);
                using (SQLiteCommand command = new SQLiteCommand(
                    "DELETE FROM Books WHERE BookId = @id;", connection, transaction))
                {
                    command.Parameters.AddWithValue("@id", bookId);
                    RequireOneChange(command);
                }
                transaction.Commit();
            }
        }

        /// <summary>Copies of this book that are out right now.</summary>
        public static int GetActiveLoanCountForBook(int bookId)
        {
            return CountWithId(
                "SELECT COUNT(*) FROM Loans WHERE BookId = @id AND ReturnDate IS NULL;", bookId);
        }

        /// <summary>Every loan ever recorded for this book, returned ones too.</summary>
        public static int GetLoanCountForBook(int bookId)
        {
            return CountWithId("SELECT COUNT(*) FROM Loans WHERE BookId = @id;", bookId);
        }

        // ----------------------------------------------------------------
        //  Members
        // ----------------------------------------------------------------

        public static List<Member> GetAllMembers()
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT MemberId, FullName, Email, Phone, Address, JoinDate
                 FROM Members ORDER BY FullName, MemberId;", connection))
            {
                return ReadMemberList(command);
            }
        }

        public static List<Member> SearchMembers(string keyword)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT MemberId, FullName, Email, Phone, Address, JoinDate
                FROM Members
                WHERE FullName LIKE @keyword ESCAPE '!' OR Email LIKE @keyword ESCAPE '!'
                   OR Phone LIKE @keyword ESCAPE '!'
                ORDER BY FullName, MemberId;", connection))
            {
                command.Parameters.AddWithValue("@keyword", SearchPattern(keyword));
                return ReadMemberList(command);
            }
        }

        public static Member GetMemberById(int memberId)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                return GetMemberById(connection, null, memberId);
            }
        }

        private static Member GetMemberById(SQLiteConnection connection, SQLiteTransaction transaction, int memberId)
        {
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT MemberId, FullName, Email, Phone, Address, JoinDate
                 FROM Members WHERE MemberId = @memberId;", connection, transaction))
            {
                command.Parameters.AddWithValue("@memberId", memberId);
                List<Member> members = ReadMemberList(command);
                if (members.Count == 0)
                {
                    return null;
                }
                return members[0];
            }
        }

        public static void InsertMember(Member member)
        {
            ValidateMember(member);
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"INSERT INTO Members (FullName, Email, Phone, Address, JoinDate)
                 VALUES (@fullName, @email, @phone, @address, @joinDate);", connection))
            {
                AddMemberParameters(command, member);
                RequireOneChange(command);
            }
        }

        public static void UpdateMember(Member member, Member original = null)
        {
            ValidateMember(member);
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            using (SQLiteCommand command = new SQLiteCommand(
                @"UPDATE Members SET FullName = @fullName, Email = @email, Phone = @phone,
                 Address = @address, JoinDate = @joinDate WHERE MemberId = @memberId;", connection, transaction))
            {
                CheckMember(connection, transaction, member.Id, original);
                // A returned loan is still part of this member's history.
                using (SQLiteCommand firstLoan = new SQLiteCommand(
                    "SELECT MIN(LoanDate) FROM Loans WHERE MemberId = @id;", connection, transaction))
                {
                    firstLoan.Parameters.AddWithValue("@id", member.Id);
                    string firstDate = firstLoan.ExecuteScalar() as string;
                    if (firstDate != null && member.JoinDate.Date > FromDbDate(firstDate))
                    {
                        throw new LibraryRuleException("The join date must be on or before the first loan on " + firstDate + ".");
                    }
                }
                AddMemberParameters(command, member);
                command.Parameters.AddWithValue("@memberId", member.Id);
                RequireOneChange(command);
                transaction.Commit();
            }
        }

        private static Member CheckMember(SQLiteConnection connection, SQLiteTransaction transaction,
            int memberId, Member original)
        {
            Member current = GetMemberById(connection, transaction, memberId);
            if (current == null || (original != null && (original.Id != memberId ||
                current.FullName != original.FullName || current.Phone != original.Phone ||
                current.Email != original.Email || current.Address != original.Address ||
                current.JoinDate != original.JoinDate)))
            {
                throw new LibraryRuleException("That member was changed or removed. Refresh the list and select them again.");
            }
            return current;
        }

        public static void DeleteMember(int memberId, Member original = null)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            using (SQLiteCommand command = new SQLiteCommand(
                "DELETE FROM Members WHERE MemberId = @memberId;", connection, transaction))
            {
                CheckMember(connection, transaction, memberId, original);
                CheckLoanHistory(connection, transaction,
                    "SELECT COUNT(*), COUNT(ReturnDate) FROM Loans WHERE MemberId = @id;", memberId);
                command.Parameters.AddWithValue("@memberId", memberId);
                RequireOneChange(command);
                transaction.Commit();
            }
        }

        private static void CheckLoanHistory(SQLiteConnection connection, SQLiteTransaction transaction,
            string sql, int id)
        {
            // Recheck after the confirmation dialog. COUNT(ReturnDate) ignores open loans.
            using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@id", id);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    reader.Read();
                    if (reader.GetInt64(0) > reader.GetInt64(1))
                    {
                        throw new LibraryRuleException("Cannot delete this record while a book is still borrowed.");
                    }
                    if (reader.GetInt64(1) > 0)
                    {
                        throw new LibraryRuleException("Cannot delete this record because its finished loan history must be kept.");
                    }
                }
            }
        }

        public static int GetActiveLoanCountForMember(int memberId)
        {
            return CountWithId(
                "SELECT COUNT(*) FROM Loans WHERE MemberId = @id AND ReturnDate IS NULL;", memberId);
        }

        public static int GetLoanCountForMember(int memberId)
        {
            return CountWithId("SELECT COUNT(*) FROM Loans WHERE MemberId = @id;", memberId);
        }

        // ----------------------------------------------------------------
        //  Loans
        // ----------------------------------------------------------------

        public static List<Loan> GetActiveLoans()
        {
            return ReadLoans(false, false);
        }

        public static List<Loan> GetAllLoans()
        {
            return ReadLoans(true, false);
        }

        public static List<Loan> GetOverdueLoans(bool includeMemberDetails = false)
        {
            return ReadLoans(false, true, includeMemberDetails);
        }

        private static List<Loan> ReadLoans(bool includeReturned, bool overdueOnly, bool includeMemberDetails = false)
        {
            // The desk needs a name. Only the explicit contact report needs phone and email.
            const string sql = @"
                SELECT l.LoanId, l.BookId, l.MemberId, l.LoanDate, l.DueDate, l.ReturnDate, l.LateFee,
                       b.Title AS BookTitle, b.CoverImagePath,
                       CASE WHEN @overdue = 0 OR @details = 1 THEN m.FullName END AS MemberName,
                       CASE WHEN @details = 1 THEN m.Phone END AS MemberPhone,
                       CASE WHEN @details = 1 THEN m.Email END AS MemberEmail
                FROM Loans l
                JOIN Books b ON b.BookId = l.BookId
                JOIN Members m ON m.MemberId = l.MemberId
                WHERE (@history = 1 OR l.ReturnDate IS NULL)
                    AND (@overdue = 0 OR l.DueDate < @today)
                ORDER BY CASE WHEN @history = 0 THEN l.DueDate END,
                         l.LoanDate DESC, l.LoanId DESC;";
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                command.Parameters.AddWithValue("@history", includeReturned ? 1 : 0);
                command.Parameters.AddWithValue("@overdue", overdueOnly ? 1 : 0);
                command.Parameters.AddWithValue("@details", includeMemberDetails ? 1 : 0);
                command.Parameters.AddWithValue("@today", ToDbDate(DateTime.Today));
                return ReadLoanList(command);
            }
        }

        /// <summary>
        /// Writes the loan row and takes one copy off the shelf. Both
        /// statements run in one transaction, so AvailableCopies can never
        /// drift away from the real number of active loans.
        /// </summary>
        public static void BorrowBook(int bookId, int memberId, DateTime dueDate,
            Book selectedBook = null, Member selectedMember = null)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                DateTime today = DateTime.Today;
                if (dueDate.Date < today)
                {
                    throw new LibraryRuleException("The due date cannot be before today.");
                }
                Member member = CheckMember(connection, transaction, memberId, selectedMember);
                if (member.JoinDate.Date > today)
                {
                    throw new LibraryRuleException("This membership has not started yet. Check the join date.");
                }
                Book current = CheckBook(connection, transaction, bookId, selectedBook);
                int copiesOut = CountWithId(connection, transaction,
                    "SELECT COUNT(*) FROM Loans WHERE BookId = @id AND ReturnDate IS NULL;", bookId);
                if (current.AvailableCopies != current.TotalCopies - copiesOut)
                {
                    throw new LibraryRuleException("The shelf count disagrees with the loans. Check the book total before lending.");
                }

                using (SQLiteCommand command = new SQLiteCommand(@"
                    UPDATE Books SET AvailableCopies = AvailableCopies - 1
                    WHERE BookId = @bookId AND AvailableCopies > 0;", connection, transaction))
                {
                    command.Parameters.AddWithValue("@bookId", bookId);
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new LibraryRuleException("There is no copy of this book on the shelf right now.");
                    }
                }

                using (SQLiteCommand command = new SQLiteCommand(
                    @"INSERT INTO Loans (BookId, MemberId, LoanDate, DueDate, ReturnDate, LateFee)
                     VALUES (@bookId, @memberId, @loanDate, @dueDate, NULL, 0);",
                    connection, transaction))
                {
                    command.Parameters.AddWithValue("@bookId", bookId);
                    command.Parameters.AddWithValue("@memberId", memberId);
                    command.Parameters.AddWithValue("@loanDate", ToDbDate(today));
                    command.Parameters.AddWithValue("@dueDate", ToDbDate(dueDate));
                    RequireOneChange(command);
                }

                transaction.Commit();
            }
        }

        /// <summary>
        /// Stamps the return date, stores the late fee and puts the copy
        /// back on the shelf, again all in one transaction. Returns the fee
        /// so the form can show it.
        /// </summary>
        public static double ReturnBook(int loanId, Loan selectedLoan = null)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                int bookId;
                DateTime dueDate;

                using (SQLiteCommand command = new SQLiteCommand(
                    @"SELECT l.BookId, l.MemberId, l.LoanDate, l.DueDate, l.ReturnDate, b.Title, m.FullName
                      FROM Loans l
                      JOIN Books b ON b.BookId = l.BookId
                      JOIN Members m ON m.MemberId = l.MemberId
                      WHERE l.LoanId = @loanId;",
                    connection, transaction))
                {
                    command.Parameters.AddWithValue("@loanId", loanId);
                    using (SQLiteDataReader reader = command.ExecuteReader())
                    {
                        if (!reader.Read())
                        {
                            throw new LibraryRuleException("That loan record no longer exists.");
                        }
                        if (reader["ReturnDate"] != DBNull.Value)
                        {
                            throw new LibraryRuleException("This book has already been returned.");
                        }

                        bookId = Convert.ToInt32(reader["BookId"]);
                        dueDate = FromDbDate(ReadText(reader, "DueDate"));
                        DateTime loanDate = FromDbDate(ReadText(reader, "LoanDate"));
                        if (loanDate > DateTime.Today)
                        {
                            throw new LibraryRuleException("The loan starts after today. Check the loan date and computer clock.");
                        }
                        if (selectedLoan != null && (selectedLoan.LoanId != loanId ||
                            selectedLoan.BookId != bookId || selectedLoan.MemberId != Convert.ToInt32(reader["MemberId"]) ||
                            selectedLoan.BookTitle != ReadText(reader, "Title") ||
                            selectedLoan.MemberName != ReadText(reader, "FullName") ||
                            selectedLoan.DueDate != dueDate || selectedLoan.LoanDate != loanDate))
                        {
                            throw new LibraryRuleException("The loan has changed. Select it again before returning it.");
                        }
                    }
                }

                DateTime returnDate = DateTime.Today;
                double lateFee = Loan.CalculateLateFee(dueDate, returnDate);

                using (SQLiteCommand command = new SQLiteCommand(
                    "UPDATE Loans SET ReturnDate = @returnDate, LateFee = @lateFee WHERE LoanId = @loanId AND ReturnDate IS NULL;",
                    connection, transaction))
                {
                    command.Parameters.AddWithValue("@returnDate", ToDbDate(returnDate));
                    command.Parameters.AddWithValue("@lateFee", lateFee);
                    command.Parameters.AddWithValue("@loanId", loanId);
                    RequireOneChange(command);
                }

                using (SQLiteCommand command = new SQLiteCommand(
                    @"UPDATE Books SET AvailableCopies = AvailableCopies + 1
                      WHERE BookId = @bookId AND AvailableCopies + 1 = TotalCopies -
                         (SELECT COUNT(*) FROM Loans WHERE BookId = @bookId AND ReturnDate IS NULL);",
                    connection, transaction))
                {
                    command.Parameters.AddWithValue("@bookId", bookId);
                    if (command.ExecuteNonQuery() != 1)
                    {
                        throw new LibraryRuleException("The shelf count disagrees with the loans. Check the book total before returning.");
                    }
                }

                transaction.Commit();
                return lateFee;
            }
        }

        // ----------------------------------------------------------------
        //  Statistics
        // ----------------------------------------------------------------

        /// <summary>
        /// The books with the most loan rows, with ties in title order. Feeds the
        /// dashboard chart.
        /// </summary>
        public static List<BorrowStat> GetTopBorrowedBooks(int count)
        {
            List<BorrowStat> stats = new List<BorrowStat>();

            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(
                @"SELECT b.BookId, b.Title AS Title, COUNT(l.LoanId) AS TimesBorrowed
                 FROM Books b
                 JOIN Loans l ON l.BookId = b.BookId
                 GROUP BY b.BookId, b.Title
                 ORDER BY TimesBorrowed DESC, b.Title, b.BookId
                 LIMIT @count;", connection))
            {
                command.Parameters.AddWithValue("@count", count);
                using (SQLiteDataReader reader = command.ExecuteReader())
                {
                    while (reader.Read())
                    {
                        stats.Add(new BorrowStat(
                            Convert.ToInt32(reader["BookId"]),
                            ReadText(reader, "Title"),
                            Convert.ToInt32(reader["TimesBorrowed"])));
                    }
                }
            }

            return stats;
        }

        // ----------------------------------------------------------------
        //  Small shared helpers
        // ----------------------------------------------------------------

        private static int CountRows(string sql)
        {
            using (SQLiteConnection connection = GetConnection())
            using (SQLiteCommand command = new SQLiteCommand(sql, connection))
            {
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static int CountWithId(string sql, int id)
        {
            using (SQLiteConnection connection = GetConnection())
            {
                return CountWithId(connection, null, sql, id);
            }
        }

        private static int CountWithId(SQLiteConnection connection, SQLiteTransaction transaction, string sql, int id)
        {
            using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
            {
                command.Parameters.AddWithValue("@id", id);
                return Convert.ToInt32(command.ExecuteScalar());
            }
        }

        private static void RequireOneChange(SQLiteCommand command)
        {
            if (command.ExecuteNonQuery() != 1)
            {
                throw new LibraryRuleException("The record could not be changed. Refresh the list and try again.");
            }
        }

        private static void ValidateBook(Book book)
        {
            if (book == null || !Validation.IsFilled(book.Title) || !Validation.IsFilled(book.Author) ||
                !Validation.IsFilled(book.Category) || book.Title.Length > 200 || book.Author.Length > 150 ||
                book.Category.Length > 80 || book.Year < 1000 || book.Year > 2100 ||
                book.TotalCopies < 1 || book.TotalCopies > 999)
            {
                throw new LibraryRuleException("Check the book title, author, category, year and copy count.");
            }
            if (Validation.IsFilled(book.CoverImagePath) && ImageStore.GetFullPath(book.CoverImagePath) == null)
            {
                throw new LibraryRuleException("Remove the invalid cover or choose another picture.");
            }
        }

        private static void ValidateMember(Member member)
        {
            if (member == null || !Validation.IsFilled(member.FullName) || member.FullName.Length > 120 ||
                !Validation.IsValidEmail(member.Email) || !Validation.IsValidPhone(member.Phone) ||
                (member.Address != null && member.Address.Length > 250) || member.JoinDate.Date > DateTime.Today ||
                member.JoinDate.Date < new DateTime(1753, 1, 1))
            {
                throw new LibraryRuleException("Check the member's name, email, phone, address and join date.");
            }
        }

        private static List<Book> ReadBookList(SQLiteCommand command)
        {
            List<Book> books = new List<Book>();
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    books.Add(ReadBook(reader));
                }
            }
            return books;
        }

        private static Book ReadBook(SQLiteDataReader reader)
        {
            Book book = new Book();
            book.BookId = Convert.ToInt32(reader["BookId"]);
            book.Title = ReadText(reader, "Title");
            book.Author = ReadText(reader, "Author");
            book.Category = ReadText(reader, "Category");
            book.Year = Convert.ToInt32(reader["Year"]);
            book.TotalCopies = Convert.ToInt32(reader["TotalCopies"]);
            book.AvailableCopies = Convert.ToInt32(reader["AvailableCopies"]);
            book.CoverImagePath = ReadText(reader, "CoverImagePath");
            return book;
        }

        private static List<Member> ReadMemberList(SQLiteCommand command)
        {
            List<Member> members = new List<Member>();
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    members.Add(ReadMember(reader));
                }
            }
            return members;
        }

        private static Member ReadMember(SQLiteDataReader reader)
        {
            Member member = new Member();
            member.Id = Convert.ToInt32(reader["MemberId"]);
            member.FullName = ReadText(reader, "FullName");
            member.Email = ReadText(reader, "Email");
            member.Phone = ReadText(reader, "Phone");
            member.Address = ReadText(reader, "Address");
            member.JoinDate = FromDbDate(ReadText(reader, "JoinDate"));
            return member;
        }

        private static List<Loan> ReadLoanList(SQLiteCommand command)
        {
            List<Loan> loans = new List<Loan>();
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                while (reader.Read())
                {
                    loans.Add(ReadLoan(reader));
                }
            }
            return loans;
        }

        private static Loan ReadLoan(SQLiteDataReader reader)
        {
            Loan loan = new Loan();
            loan.LoanId = Convert.ToInt32(reader["LoanId"]);
            loan.BookId = Convert.ToInt32(reader["BookId"]);
            loan.MemberId = Convert.ToInt32(reader["MemberId"]);
            loan.LoanDate = FromDbDate(ReadText(reader, "LoanDate"));
            loan.DueDate = FromDbDate(ReadText(reader, "DueDate"));
            loan.ReturnDate = ReadNullableDate(reader, "ReturnDate");
            loan.LateFee = Convert.ToDouble(reader["LateFee"]);
            loan.BookTitle = ReadText(reader, "BookTitle");
            loan.CoverImagePath = ReadText(reader, "CoverImagePath");
            loan.MemberName = ReadText(reader, "MemberName");
            loan.MemberPhone = ReadText(reader, "MemberPhone");
            loan.MemberEmail = ReadText(reader, "MemberEmail");
            return loan;
        }

        private static User ReadUser(SQLiteDataReader reader)
        {
            User user = new User(Convert.ToInt32(reader["UserId"]), ReadText(reader, "FullName"),
                ReadText(reader, "Username"), ReadText(reader, "Role"));
            user.CreatedAt = FromDbDate(ReadText(reader, "CreatedAt"));
            return user;
        }

        /// <summary>A NULL column comes back as an empty string, not as null.</summary>
        private static string ReadText(SQLiteDataReader reader, string columnName)
        {
            object value = reader[columnName];
            if (value == DBNull.Value)
            {
                return string.Empty;
            }
            return Convert.ToString(value);
        }

        private static DateTime? ReadNullableDate(SQLiteDataReader reader, string columnName)
        {
            object value = reader[columnName];
            if (value == DBNull.Value)
            {
                return null;
            }
            return FromDbDate(Convert.ToString(value));
        }

        /// <summary>
        /// Text the user left blank is stored as NULL, so the database shows
        /// clearly that there is no value instead of holding "".
        /// </summary>
        private static object ToDbText(string value)
        {
            if (string.IsNullOrWhiteSpace(value))
            {
                return DBNull.Value;
            }
            return value.Trim();
        }

        private static void AddBookParameters(SQLiteCommand command, Book book)
        {
            command.Parameters.AddWithValue("@title", book.Title.Trim());
            command.Parameters.AddWithValue("@author", book.Author.Trim());
            command.Parameters.AddWithValue("@category", book.Category.Trim());
            command.Parameters.AddWithValue("@year", book.Year);
            command.Parameters.AddWithValue("@totalCopies", book.TotalCopies);
            command.Parameters.AddWithValue("@availableCopies", book.AvailableCopies);
            command.Parameters.AddWithValue("@coverImagePath", ToDbText(book.CoverImagePath));
        }

        private static void AddMemberParameters(SQLiteCommand command, Member member)
        {
            command.Parameters.AddWithValue("@fullName", member.FullName.Trim());
            command.Parameters.AddWithValue("@email", member.Email.Trim());
            command.Parameters.AddWithValue("@phone", member.Phone.Trim());
            command.Parameters.AddWithValue("@address", ToDbText(member.Address));
            command.Parameters.AddWithValue("@joinDate", ToDbDate(member.JoinDate));
        }
    }
}
