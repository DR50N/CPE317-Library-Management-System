using System;
using System.Data.SQLite;
using LibraryManagementSystem.Models;

namespace LibraryManagementSystem.Data
{
    /// <summary>
    /// Creates the tables on first run and writes the sample data.
    /// </summary>
    public static class DbInitializer
    {
        // A new library needs its own local passwords. Cancelling setup leaves the tables empty.
        public static bool EnsureCreated()
        {
            using (SQLiteConnection connection = DbHelper.OpenConnection(true))
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                // Never fill in missing tables inside an unrelated or incomplete database.
                CheckExistingTables(connection, transaction);
                CreateTables(connection, transaction);
                bool ready = !IsDatabaseEmpty(connection, transaction);
                transaction.Commit();
                return ready;
            }
        }

        public static void CreateSampleData(string[] names, string[] passwords, bool includeClassics = false)
        {
            PasswordHasher.ValidateTeam(names, passwords, false);
            string[] hashes = PasswordHasher.HashTeam(passwords);
            using (SQLiteConnection connection = DbHelper.GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                if (!IsDatabaseEmpty(connection, transaction))
                    throw new LibraryRuleException("The library is already set up. Reopen the program to sign in.");
                CreateTeam(connection, transaction, names, hashes);
                SeedSampleData(connection, transaction);
                if (includeClassics) DbHelper.AddClassics(connection, transaction);
                transaction.Commit();
            }
        }

        public static void ResetSampleData(User currentUser, string currentPassword)
        {
            DbHelper.CheckAdminRole(currentUser);
            using (SQLiteConnection connection = DbHelper.GetConnection())
            using (SQLiteTransaction transaction = connection.BeginTransaction())
            {
                DbHelper.RequireAdmin(connection, transaction, currentUser, currentPassword);
                // Keep the team and its passwords. Delete child rows before their parents.
                Execute(connection, transaction, "DELETE FROM Loans;");
                Execute(connection, transaction, "DELETE FROM Books;");
                Execute(connection, transaction, "DELETE FROM Members;");
                SeedSampleData(connection, transaction);
                transaction.Commit();
            }
        }

        private static void CheckExistingTables(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT COUNT(*), COUNT(CASE WHEN name IN ('Users', 'Members', 'Books', 'Loans') THEN 1 END)
                FROM sqlite_master WHERE type = 'table' AND name NOT LIKE 'sqlite_%';",
                connection, transaction))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                reader.Read();
                if (reader.GetInt64(0) != 0 && reader.GetInt64(1) != 4)
                {
                    throw new LibraryRuleException("The database does not contain all four library tables. " +
                        "Keep the file and ask the administrator to check it.");
                }
            }
        }

        private static void CreateTables(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            string sql = @"
                CREATE TABLE IF NOT EXISTS Users (
                    UserId       INTEGER PRIMARY KEY AUTOINCREMENT,
                    Username     TEXT    NOT NULL UNIQUE,
                    PasswordHash TEXT    NOT NULL,
                    FullName     TEXT    NOT NULL,
                    Role         TEXT    NOT NULL CHECK (Role IN ('Admin', 'Librarian')),
                    CreatedAt    TEXT    NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Members (
                    MemberId INTEGER PRIMARY KEY AUTOINCREMENT,
                    FullName TEXT    NOT NULL,
                    Email    TEXT    NOT NULL,
                    Phone    TEXT    NOT NULL,
                    Address  TEXT,
                    JoinDate TEXT    NOT NULL
                );

                CREATE TABLE IF NOT EXISTS Books (
                    BookId          INTEGER PRIMARY KEY AUTOINCREMENT,
                    Title           TEXT    NOT NULL,
                    Author          TEXT    NOT NULL,
                    Category        TEXT    NOT NULL,
                    Year            INTEGER NOT NULL,
                    TotalCopies     INTEGER NOT NULL CHECK (TotalCopies >= 0),
                    AvailableCopies INTEGER NOT NULL
                        CHECK (AvailableCopies >= 0 AND AvailableCopies <= TotalCopies),
                    CoverImagePath  TEXT
                );

                CREATE TABLE IF NOT EXISTS Loans (
                    LoanId     INTEGER PRIMARY KEY AUTOINCREMENT,
                    BookId     INTEGER NOT NULL,
                    MemberId   INTEGER NOT NULL,
                    LoanDate   TEXT    NOT NULL,
                    DueDate    TEXT    NOT NULL,
                    ReturnDate TEXT,
                    LateFee    REAL    NOT NULL DEFAULT 0,
                    FOREIGN KEY (BookId)   REFERENCES Books (BookId)     ON DELETE RESTRICT,
                    FOREIGN KEY (MemberId) REFERENCES Members (MemberId) ON DELETE RESTRICT
                );";

            Execute(connection, transaction, sql);
        }

        private static void SeedSampleData(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            ResetSequences(connection, transaction);
            SeedMembers(connection, transaction);
            SeedBooks(connection, transaction);
            SeedLoans(connection, transaction);
        }

        internal static void CreateTeam(SQLiteConnection connection, SQLiteTransaction transaction,
            string[] names, string[] hashes)
        {
            const string sql = @"INSERT INTO Users (Username, PasswordHash, FullName, Role, CreatedAt)
                VALUES (@username, @hash, @fullName, @role, @createdAt);";
            for (int i = 0; i < names.Length; i++)
            {
                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@username", names[i]);
                    command.Parameters.AddWithValue("@hash", hashes[i]);
                    command.Parameters.AddWithValue("@fullName", char.ToUpperInvariant(names[i][0]) + names[i].Substring(1));
                    command.Parameters.AddWithValue("@role", i == 0 ? User.ROLE_ADMIN : User.ROLE_LIBRARIAN);
                    command.Parameters.AddWithValue("@createdAt", DbHelper.ToDbDate(DateTime.Today));
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void SeedMembers(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            // Full name, email, phone, address, join day offset from today.
            // Fictional, non-routable contact details for a classroom demonstration.
            object[,] members =
            {
                { "Demo Reader 1", "reader1@example.invalid", "0000000001", "North campus", -300 },
                { "Demo Reader 2", "reader2@example.invalid", "0000000002", "South campus", -250 },
                { "Demo Reader 3", "reader3@example.invalid", "0000000003", "West campus", -180 },
                { "Demo Reader 4", "reader4@example.invalid", "0000000004", "East campus", -120 },
                { "Demo Reader 5", "reader5@example.invalid", "0000000005", "Main campus", -60 }
            };

            string sql = @"INSERT INTO Members (FullName, Email, Phone, Address, JoinDate)
                VALUES (@fullName, @email, @phone, @address, @joinDate);";

            for (int i = 0; i < members.GetLength(0); i++)
            {
                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@fullName", members[i, 0]);
                    command.Parameters.AddWithValue("@email", members[i, 1]);
                    command.Parameters.AddWithValue("@phone", members[i, 2]);
                    command.Parameters.AddWithValue("@address", members[i, 3]);
                    command.Parameters.AddWithValue("@joinDate", OffsetDate(members[i, 4]));
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void SeedBooks(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            // Title, author, category, year, total copies, available copies.
            // AvailableCopies already accounts for the active loans seeded below.
            object[,] books =
            {
                { "Clean Code", "Robert C. Martin", "Programming", 2008, 4, 3 },
                { "The Pragmatic Programmer", "Andrew Hunt", "Programming", 1999, 3, 2 },
                { "Introduction to Algorithms", "Thomas H. Cormen", "Computer Science", 2009, 2, 1 },
                { "Design Patterns", "Erich Gamma", "Programming", 1994, 3, 2 },
                { "Database System Concepts", "Abraham Silberschatz", "Databases", 2019, 2, 2 },
                { "Computer Networks", "Andrew S. Tanenbaum", "Networking", 2010, 3, 2 },
                { "Operating System Concepts", "Abraham Silberschatz", "Operating Systems", 2018, 2, 2 },
                { "Artificial Intelligence: A Modern Approach", "Stuart Russell", "Artificial Intelligence", 2020, 2, 2 },
                { "The C Programming Language", "Brian W. Kernighan", "Programming", 1988, 5, 5 },
                { "Sapiens: A Brief History of Humankind", "Yuval Noah Harari", "History", 2011, 2, 2 }
            };

            string sql = @"INSERT INTO Books (Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath)
                VALUES (@title, @author, @category, @year, @totalCopies, @availableCopies, @cover);";

            for (int i = 0; i < books.GetLength(0); i++)
            {
                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@title", books[i, 0]);
                    command.Parameters.AddWithValue("@author", books[i, 1]);
                    command.Parameters.AddWithValue("@category", books[i, 2]);
                    command.Parameters.AddWithValue("@year", books[i, 3]);
                    command.Parameters.AddWithValue("@totalCopies", books[i, 4]);
                    command.Parameters.AddWithValue("@availableCopies", books[i, 5]);
                    string cover = @"Images\cover_course_" + (i + 1) + ".png";
                    command.Parameters.AddWithValue("@cover", cover);
                    command.ExecuteNonQuery();
                }
            }
        }

        private static void SeedLoans(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            // BookId, MemberId, loan day offset, due day offset,
            // return day offset (null means still borrowed), late fee charged.
            object[,] loans =
            {
                { 1, 1, -60, -46, -48, 0.0 },
                { 1, 2, -40, -26, -20, 12.0 },
                { 1, 3,  -5,   9, null, 0.0 },
                { 2, 2, -45, -31, -33, 0.0 },
                { 2, 4, -35, -12, null, 0.0 },
                { 3, 5, -50, -36, -37, 0.0 },
                { 3, 1, -28,  -7, null, 0.0 },
                { 4, 3,  -2,  12, null, 0.0 },
                { 5, 4, -55, -41, -44, 0.0 },
                { 6, 5,  -1,  13, null, 0.0 }
            };

            string sql = @"INSERT INTO Loans (BookId, MemberId, LoanDate, DueDate, ReturnDate, LateFee)
                VALUES (@bookId, @memberId, @loanDate, @dueDate, @returnDate, @lateFee);";

            for (int i = 0; i < loans.GetLength(0); i++)
            {
                using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
                {
                    command.Parameters.AddWithValue("@bookId", loans[i, 0]);
                    command.Parameters.AddWithValue("@memberId", loans[i, 1]);
                    command.Parameters.AddWithValue("@loanDate", OffsetDate(loans[i, 2]));
                    command.Parameters.AddWithValue("@dueDate", OffsetDate(loans[i, 3]));

                    if (loans[i, 4] == null)
                    {
                        command.Parameters.AddWithValue("@returnDate", DBNull.Value);
                    }
                    else
                    {
                        command.Parameters.AddWithValue("@returnDate", OffsetDate(loans[i, 4]));
                    }

                    command.Parameters.AddWithValue("@lateFee", loans[i, 5]);
                    command.ExecuteNonQuery();
                }
            }
        }

        /// <summary>
        /// Turns a number of days relative to today into stored date text, so
        /// the sample overdue loans stay overdue whenever the project is shown.
        /// </summary>
        private static string OffsetDate(object dayOffset)
        {
            return DbHelper.ToDbDate(DateTime.Today.AddDays(Convert.ToInt32(dayOffset)));
        }

        private static bool IsDatabaseEmpty(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            using (SQLiteCommand command = new SQLiteCommand(@"
                SELECT EXISTS(SELECT 1 FROM Users), EXISTS(SELECT 1 FROM Books)
                    OR EXISTS(SELECT 1 FROM Members) OR EXISTS(SELECT 1 FROM Loans);", connection, transaction))
            using (SQLiteDataReader reader = command.ExecuteReader())
            {
                reader.Read();
                if (reader.GetInt64(0) != 0)
                {
                    return false;
                }
                if (reader.GetInt64(1) != 0)
                {
                    throw new LibraryRuleException("Library records exist but there are no user accounts. " +
                        "Keep this database and ask the administrator to recover the accounts.");
                }
                return true;
            }
        }

        private static void ResetSequences(SQLiteConnection connection, SQLiteTransaction transaction)
        {
            // Sample loans refer to known IDs. Other tables' sequences must stay untouched.
            Execute(connection, transaction,
                "DELETE FROM sqlite_sequence WHERE name IN ('Books', 'Members', 'Loans');");
        }

        private static void Execute(SQLiteConnection connection, SQLiteTransaction transaction, string sql)
        {
            using (SQLiteCommand command = new SQLiteCommand(sql, connection, transaction))
            {
                command.ExecuteNonQuery();
            }
        }
    }
}
