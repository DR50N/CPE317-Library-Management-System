# Verification record

## Reproduce the checks

Use Windows, Visual Studio with the .NET desktop workload, .NET Framework 4.8 targeting files and restored NuGet packages. From the solution folder, run the following in PowerShell.

~~~powershell
.\tests\Run-Checks.ps1 -Configuration Debug -Platform x86
.\tests\Run-Checks.ps1 -Configuration Release -Platform x64
.\START_DEMO.cmd --build-only
~~~

The checks build into new directories and use temporary databases with fictional records. Use -KeepOutput to preserve the generated screenshots. The last test deliberately damages the temporary database to exercise recovery. Never reopen that directory as a working library.

## Windows checks on December 22, 2026

| Check | Observed result |
| --- | --- |
| Debug x86 and Release x64 | 448 checks per configuration, both exit codes 0. Both builds reported zero warnings and zero errors. |
| WinForms Designer | Visual Studio 2026 opened seven matching Designer documents in an isolated solution. Its Error List showed zero entries. |
| Account changes | Cancel, invalid input, an incorrect current password and a forced failure while removing the old logins preserved the original records. Successful replacement produced one Admin and three Librarians. All four fictional ten-digit passwords worked. Tests checked repeat login, leading zeros, stored password format and role restrictions. |
| Catalogue | A fresh sample plus the optional collection gave 110 titles. The second import added zero. All 110 files decoded as portrait covers. Scrolling and selecting showed the matching artwork. |
| Lending | Two concurrent attempts to take the final copy allowed one checkout. A return restored the copy. A forced failed return preserved the open loan. Both integrity checks passed before recovery tests. |
| Forms and reports | Search, validation, draft protection, empty states, stock changes, report columns, keyboard activation, logout and permissions were exercised. |

A separate local rehearsal drove the application entry point and real Windows dialogs on an isolated desktop. Its 43 steps included a wrong login, protected deletion, an image chosen through OpenFileDialog, book changes, member validation, borrowing and returning, cancelling a late return, confirming it, saving a loan-only CSV through SaveFileDialog and signing back in as a Librarian. It exited with code 0. The rehearsal was additional to the two checked-in test commands.

## Visual review

See the [rendered examples](presentation/screenshots/midnight) and the [review record](presentation/screenshots/midnight/review.json). Only fictional data was used. The dashboard was checked down to 960 × 660, the catalogue, members and lending desk to 1000 × 640 and the report to 1000 × 560. The five resizable forms were also rendered at 1366 × 768.

The design uses a serif face for headings and Segoe UI for working text. The banner leaves a dark area for actions. Captions and late days carry meaning independently of color. The solid colors measure 16.7 to 1 for primary text against the base and 10.2 to 1 for dark text on the amber button. The measured examples are not an accessibility certification. Check the classroom projector, nondefault display scaling, a screen reader and Windows high-contrast mode on the target device.

The review used Microsoft guidance on [Windows typography](https://learn.microsoft.com/en-us/windows/apps/design/signature-experiences/typography), [color](https://learn.microsoft.com/en-us/windows/apps/design/style/color) and [grid performance](https://learn.microsoft.com/en-us/dotnet/desktop/winforms/controls/best-practices-for-scaling-the-windows-forms-datagridview-control). W3C guidance on [text contrast](https://www.w3.org/WAI/WCAG21/Understanding/contrast-minimum) and [non-text contrast](https://www.w3.org/WAI/WCAG22/Understanding/non-text-contrast) served as visual benchmarks.

## Scope

This is a local classroom application. The files beside each executable belong to that copy. Keep the database private. Use fictional data for demonstrations. Numeric passwords are a classroom convenience and should never be used to protect actual library information. The tests exercise application behavior and do not assess production security.
