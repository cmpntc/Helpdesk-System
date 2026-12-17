# ITELEC2 Week 4 – Helpdesk System CRUD

**Name:** Carryl Mariz M. Patawaran  
**Section:** BSIT2.3

A C# Windows Forms Helpdesk System updated for Week 4 to demonstrate Create, Read, Update, and Delete operations using SQL Server LocalDB.

## Requirements

- Windows 10/11
- .NET 8 SDK
- SQL Server Express LocalDB
- Visual Studio or Visual Studio Code with C# support

## Setup

1. Open SQL Server Management Studio (SSMS) or another SQL Server query tool connected to `(localdb)\MSSQLLocalDB`.
2. Open and execute `SQL/Week4_Setup.sql`.
3. Open `HelpdeskWinForms/HelpdeskWinForms.csproj`.
4. Restore NuGet packages.
5. Run the project.
6. Sign in using the existing local account stored in `%AppData%\HelpdeskApp\users.txt`.

The existing login accounts are kept locally and are not included in this package. If the local users file is empty, use the account-creation method provided by your instructor or the existing project setup. Do not upload passwords.

## Week 4 features

- Create a ticket
- View and refresh ticket records
- Update the selected ticket
- Delete the selected ticket after confirmation
- Validate required title, title length, and status
- Use typed SQL parameters
- Dispose database resources with `using`
- Handle database errors with a friendly message
- Export ticket records to CSV

## Database

The application connects to:

`(localdb)\MSSQLLocalDB`

Database: `HelpdeskDb`  
Table: `dbo.Tickets`

Run the SQL setup script before starting the application.

## Evidence and reports

- `Documents/WEEK4_TEST_PLAN.md`
- `Documents/WEEK4_BUG_AUDIT_REPORT.md`
- `Documents/PEER_CODE_REVIEW_REPORT.md`

Complete actual results and attach screenshots after testing. Do not mark tests as passed before running them.
