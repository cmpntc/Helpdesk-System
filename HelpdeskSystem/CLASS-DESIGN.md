# Class Design Documentation

## System

**Helpdesk System — ITELEC2 Week 5**

The system uses a Windows Forms interface, authentication and logging helpers, and a repository class for SQL Server database operations.

## Classes and responsibilities

| Class | Responsibility | Important properties / fields | Methods |
|---|---|---|---|
| `Program` | Starts the application and opens the login screen. | None | `Main()` |
| `LoginForm` | Displays the login interface and checks the submitted credentials. | `usernameBox`, `passwordBox` | `LoginButton_Click()` |
| `MainForm` | Displays tickets and handles user actions, input validation, and selection. | `currentUser`, `titleBox`, `statusBox`, `ticketGrid`, `selectedLabel`, `selectedTicketId` | `AddTicket_Click()`, `UpdateTicket_Click()`, `DeleteTicket_Click()`, `ValidateTicketInput()`, `LoadTickets()`, `TicketGrid_SelectionChanged()`, `ExportButton_Click()`, `ClearFields()`, `ShowDatabaseError()`, `MakeButton()` |
| `TicketRepository` | Performs database operations and creates the CSV report. | Private connection string | `OpenConnection()`, `Add()`, `Update()`, `Delete()`, `GetAll()`, `ExportCsv()`, `Csv()` |
| `Auth` | Prepares the local user-file location and validates login credentials. | Private file paths and password-hashing constants | `PrepareUsers()`, `Check()` |
| `Logger` | Writes application activity to a local log file. | Private folder and log-file paths | `Write()` |

## Relationships and flow

1. `Program.Main()` prepares the user-file location and starts `LoginForm`.
2. `LoginForm` calls `Auth.Check()` to validate the entered username and password.
3. After successful login, `LoginForm` opens `MainForm` and passes the username.
4. `MainForm` validates user input and calls methods in `TicketRepository`.
5. `TicketRepository` opens the SQL Server LocalDB connection and performs parameterized SQL operations on `dbo.Tickets`.
6. `MainForm` calls `Logger.Write()` to record important activities.
7. `TicketRepository.ExportCsv()` reads the ticket data and writes the report to the user's Documents folder.

## Encapsulation decision

The database connection string and SQL commands are kept inside the `TicketRepository` class. The form does not need to know the connection details or the SQL statements; it only calls methods such as `Add()`, `Update()`, `Delete()`, and `GetAll()`.

**Benefit:** This separates the user interface from database work, makes the code easier to maintain, and keeps SQL out of button event handlers.

**Trade-off:** The repository class becomes responsible for the database operations. If the database structure changes, its methods may also need updates.

## Access levels

- `public` methods in `TicketRepository`, `Auth`, and `Logger` can be called by the parts of the application that need them.
- `private` fields keep form controls, selected-record state, and file paths inside their owning classes.
- `internal` on `Program` limits the startup class to the current assembly.
- Form event handlers are private because they are implementation details of their forms.
