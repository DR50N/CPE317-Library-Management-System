# Library Management System

**CPE 317 Visual Programming**
C# Windows Forms, .NET Framework 4.8 and a local SQLite database. The [one-page PDF](presentation/Architecture-Team.pdf) is the printable version.

## How the seven forms work together

`Program.Main` calls `DbInitializer.EnsureCreated`. On an empty library, `AccountsForm` collects four individual sign-ins and creates sample records. One Admin and three Librarians share the same catalogue. With the original two logins, **Replace accounts** verifies the current administrator, creates the four new accounts and removes the old ones in a single transaction. An error leaves the old accounts intact. Cancel leaves the empty tables available for the next attempt. An incomplete library prompts a recovery message instead of automatic replacement.

`LoginForm.ShowDialog()` returns a result. After a successful login, `Program` passes `LoggedInUser` to `MainForm(User)`. The dashboard runs through `Application.Run`. It opens the following four work areas with `ShowDialog(this)`.

| Form | What staff can do |
| --- | --- |
| `BooksForm` | Search and maintain titles, inventory and relative cover paths. |
| `MembersForm` | Search and maintain borrowers. Validate email, phone and join date. |
| `BorrowReturnForm` | Choose a title, borrower and due date. Filter by loan ID, title or member. Confirm returns by ID. |
| `ReportsForm` | View overdue loans and export the selected columns to CSV. |

The dashboard counts catalogue **titles**, members, active loans and overdue loans. Four links open the related screens. The two oldest overdue entries show the cover and estimated fee. The top-five chart counts all loans, including finished ones. The Admin can also open `AccountsForm` to change selected passwords or reset sample records. Reset leaves the Users table untouched. Either operation requires the current Admin password and signs out that session. Logout returns to Login. Exit ends the loop.

## How four tables fit together

```text
Books.BookId       1 -------- 0..many  Loans.BookId
Members.MemberId   1 -------- 0..many  Loans.MemberId

Users    Staff accounts authenticate separately.
```

| Table | Key and fields |
| --- | --- |
| Books | `BookId`, Title, Author, Category, Year, TotalCopies, AvailableCopies, CoverImagePath |
| Members | `MemberId`, FullName, Email, Phone, Address, JoinDate |
| Loans | `LoanId`, BookId and MemberId as foreign keys, LoanDate, DueDate, ReturnDate, LateFee |
| Users | `UserId`, unique Username, PasswordHash, FullName, Role, CreatedAt |

Each loan references one book title and one member. Either parent can have zero or many loans. `ON DELETE RESTRICT` protects both active and returned history. `Users` identifies staff. A library member does not need a sign-in account.

## What happens when staff click Borrow

1. `btnBorrow_Click` reads the selected `Book` and `Member`, then checks the due date.
2. `DbHelper.BorrowBook` checks the stored member, title and stock again inside a transaction. A transaction saves related changes together.
3. An update subtracts one only if a copy is available. Exactly one row must change. The next command inserts the loan. `Commit()` saves both. An exception before commit rolls back both.
4. The form reloads the book choices and grid. Returning checks the displayed record against the database, writes the date and fee, then restores one copy in the same transaction.

**Example.** With four copies and one active loan, three are available. Borrowing reduces that to two. A return restores three. Due today costs zero. A return 12 days late costs 24 TL. `Loan.DisplayFee` shows an estimate while open and the stored charge after return.

## Where to point in the code

- `Person` defines `Id`, `FullName` and abstract `GetDescription()`. `Member` and `User` override it. The same call can describe a borrower or a staff role. `User.Role` has a private setter.
- `Book` exposes availability, `Loan` owns the fee rule and `BorrowStat` represents one chart entry.
- `DbHelper` opens connections, enables foreign keys, binds values to SQL parameters and formats stored dates as `yyyy-MM-dd`. `DbInitializer` owns the schema and sample data. `PasswordHasher` checks passwords without putting hashes in the session object.
- `Validation`, `ImageStore`, `CsvExporter`, `GridStyle` and `UserMessages` separate reusable work from form events. The embedded catalogue supplies 100 optional editions. The form loads small cover previews on demand. Each form has a Designer file for controls and a C# file for behavior.
