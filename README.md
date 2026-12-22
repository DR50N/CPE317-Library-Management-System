# Library Management System

A Windows Forms application for a small library. Staff can find books, see available copies, register members, lend and return books, and export an overdue report. Admin accounts also manage passwords and can restore the sample library.

![Library overview with fictional loans](presentation/screenshots/midnight/Dashboard.png)

## Run the application

1. Open [LibraryManagementSystem.sln](LibraryManagementSystem.sln) in Visual Studio on Windows with the .NET desktop workload and .NET Framework 4.8 targeting pack.
2. Restore NuGet packages from the solution menu. The only application dependency is System.Data.SQLite.Core 1.0.119.0 and its framework package.
3. Build and press **F5**. On a fresh library, choose four individual usernames and four different passwords. Use 12–128 characters per password. The local classroom build also accepts exactly 10 digits. Use fictional values when demonstrating the program. The first account is the Admin. The next three are Librarians. Sign in with a username you chose.

The application saves `library.db` and the `Images` directory beside the executable. Reopen the same copy to keep working with its records. If a library still has the two original shared accounts, setup offers to replace them. Enter the existing administrator password, check the four usernames, enter and confirm each new password, then choose **Replace accounts**. Cancel keeps both previous accounts. The new accounts replace them together, leaving books, members and loans in place. Later, **Library / File > Account passwords** lets the Admin change individual passwords. A blank row keeps its current password. This is a local classroom application. Keep its files in a private, writable directory.

## Explore the collection

A new library normally opens with 110 titles. The first ten have custom sample jackets. The other 100 use the covers and metadata of [Standard Ebooks](https://standardebooks.org/). Their year is the digital edition year. Each starts with one available copy. The [catalogue](LibraryManagementSystem/Catalogue.tsv) lists the source page for every edition. Search a title, author or category, then select a row to inspect its cover and stock.

An Admin can add this collection to an older library under **Library / File > Add classic collection**. The import skips matching titles by the same author. The dashboard links open the catalogue, members, loan search and overdue report. Click **View report** for the complete overdue list.

![Catalogue with offline covers](presentation/screenshots/midnight/BooksForm-collection.png)

## Rehearse with fictional data

After restoring packages, run `.\START_DEMO.cmd --fresh` in PowerShell at the solution root. Each fresh run builds in a separate directory. Double-clicking [START_DEMO.cmd](START_DEMO.cmd) builds and reuses the regular ClassDemo folder. Neither command resets an existing library.

| Shortcut | Work area | Example |
| --- | --- | --- |
| Ctrl+B | Books | Select Clean Code and preview how a change to the total affects availability. |
| Ctrl+M | Members | Check an email address and a phone number before saving. |
| Ctrl+L | Lending desk | Use Alt+F to find a title, a borrower or an exact loan such as #5. |
| Ctrl+R | Overdue report | Export loan details only. Choose the contact view only when needed. |

The demo launcher leaves the collection box unchecked on first launch. On setup day the rehearsal library has ten titles, five members, five open loans and two overdue loans. The 12-day and 7-day delays cost **38 TL** together. Returning loan #5 records **24 TL** and leaves **14 TL** estimated. The figures change as real days pass.

## Follow the project

- Open the [development timeline](HISTORY.md) for the original milestones. On GitHub, open **Commits**, then choose a change to see the exact lines added and removed.
- Use [the architecture guide](ARCHITECTURE.md) or its [one-page reference](presentation/Architecture-Team.pdf) to trace a loan across the seven forms and four tables.
- Read [the verification record](VERIFICATION.md) to repeat the checks. The [screen review](presentation/screenshots/midnight/review.json) identifies the layouts and states tested.
- See [artwork and data sources](SOURCES.md) for the origins of the sample jackets and catalogue.

Each checkout of the code uses its own local database. Publishing code changes does not transfer passwords, loans or library members. For a public demo, use fictional usernames and passwords.
