# Helpdesk System — ITELEC2 Week 5

A C# Windows Forms helpdesk ticket application using SQL Server LocalDB. The application supports login, ticket creation, viewing, updating, deletion, refresh, and CSV export.

## Project structure

All project files and Week 5 documentation are kept inside one folder: `HelpdeskSystem/`.

- `Program.cs` — Windows Forms screens, input validation, and application flow.
- `TicketRepository` (in `Program.cs`) — database operations and CSV export.
- `Auth.cs` — validates login credentials.
- `Logger.cs` — records application activity.
- `HelpdeskSystem.csproj` — .NET 8 Windows Forms project.
- `Helpdesk_Setup.sql` — creates the HelpdeskDb database and Tickets table.
- `CLASS-DESIGN.md` — class responsibilities, properties, methods, and relationships.
- `TEST-PLAN.md` — Week 5 verification worksheet.
- `WEEK5-DEFENSE.md` — defense outline and demonstration flow.

## Requirements

- Windows
- .NET 8 SDK
- SQL Server LocalDB
- SQL Server Management Studio (SSMS) or another SQL client to run the setup script
- Visual Studio or Visual Studio Code with C# support

## Database setup

1. Open SQL Server Management Studio.
2. Connect to `(localdb)\\MSSQLLocalDB`.
3. Open and execute `Helpdesk_Setup.sql`.
4. Confirm that the `HelpdeskDb` database and `dbo.Tickets` table were created.

The application uses Windows integrated authentication and the connection string is stored in `TicketRepository`. No database password is stored in the repository.

## Login setup

The login class reads its user records from:

`%APPDATA%\HelpdeskApp\users.txt`

Use only the instructor-approved or locally prepared test account. Do not commit usernames, passwords, credential files, or real personal records to GitHub.

## Build and run

Run these commands from the repository's main folder:

```powershell
dotnet build .\HelpdeskSystem\HelpdeskSystem.csproj
dotnet run --project .\HelpdeskSystem\HelpdeskSystem.csproj
```

## CRUD workflow

1. Sign in with an approved test account.
2. Enter a ticket title and choose a status.
3. Select **Create Ticket** to add a record.
4. Select a row to load its details.
5. Change the title or status and select **Update Ticket**.
6. Select a row and choose **Delete Ticket** to remove it after confirmation.
7. Select **Refresh** to reload records.
8. Select **Export CSV** to save a report in the Documents\HelpdeskReports folder.
9. Select **Logout** to close the ticket window and return from the application.

## Design and safety notes

- SQL commands are kept in `TicketRepository`, separate from the Windows Forms event handlers.
- SQL values are passed through parameters rather than concatenated into query strings.
- Ticket titles are checked for blank input and limited to 150 characters.
- The database also restricts ticket status values and blank ticket titles.
- Use fictional data for demonstrations and testing.

## Week 5 submission items

- Class design documentation: [CLASS-DESIGN.md](CLASS-DESIGN.md)
- Git repository: https://github.com/cmpntc/Helpdesk-System
- Integrated GUI/database mini-system: this Windows Forms project
- Test plan and verification worksheet: [TEST-PLAN.md](TEST-PLAN.md)

Complete the Actual, Pass/Fail, and Evidence columns in the test plan after running each test on your computer. Do not report a test as passed until it has been performed.
