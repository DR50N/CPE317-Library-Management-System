# Development timeline

The first public version is a clean snapshot. Earlier work is summarized from the dates and changed files of 16 local commits. Those commits remain local because they included account examples and machine-specific information.

| Period | What changed | Where to look now |
| --- | --- | --- |
| December 1, 2026 | Set up the Windows Forms solution, SQLite initialization, model classes, sign-in, dashboard and book editor. | [Database initialization](LibraryManagementSystem/Data/DbInitializer.cs), [models](LibraryManagementSystem/Models) and [forms](LibraryManagementSystem/Forms) |
| December 2 | Added member registration and the borrowing and return workflow. | [Members](LibraryManagementSystem/Forms/MembersForm.cs) and [lending](LibraryManagementSystem/Forms/BorrowReturnForm.cs) |
| December 3–4 | Added the overdue report and CSV export, then revised the dashboard and documentation. | [Reports](LibraryManagementSystem/Forms/ReportsForm.cs), [CSV export](LibraryManagementSystem/Helpers/CsvExporter.cs) and [dashboard](LibraryManagementSystem/Forms/MainForm.cs) |
| First public version | Added individual sign-ins, stock and history checks, a redesigned desktop interface, 100 additional editions and automated checks. | [Verification](VERIFICATION.md) and [catalogue](LibraryManagementSystem/Catalogue.tsv) |

## Follow an edit

From the repository home page, open **Commits** and choose a title to see its changes. Green lines were added and red lines were removed. To follow just one screen, open its C# file and choose **History**. Use the matching Designer file to see changes to control placement.

Opening [BorrowReturnForm.cs](LibraryManagementSystem/Forms/BorrowReturnForm.cs) shows what happens on a click. Following the call to [DbHelper.cs](LibraryManagementSystem/Data/DbHelper.cs) shows where the same action updates the stock and loan together.
