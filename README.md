# Helpdesk System

A C# Windows Forms application for creating and viewing helpdesk tickets and exporting ticket records to a CSV report.

## Requirements

- Windows operating system
- .NET 8 SDK
- Visual Studio Code or Visual Studio (with C# support)

## Project location

The Windows Forms project is located in:

`HelpdeskWinForms/HelpdeskWinForms.csproj`

## Build and run

1. Clone or download this repository.
2. Open the repository folder in Visual Studio Code.
3. Open the terminal in the repository folder.
4. Build the application:

   ```powershell
   dotnet build .\HelpdeskWinForms\HelpdeskWinForms.csproj
   ```

5. Run the application:

   ```powershell
   dotnet run --project .\HelpdeskWinForms\HelpdeskWinForms.csproj
   ```

## Main features

- User login with input validation
- Create helpdesk tickets
- View ticket records
- Refresh the ticket list
- Export ticket records to a CSV report
- Save ticket records so they remain available when the application is reopened

## Basic user workflow

1. Open the application.
2. Enter your login details.
3. After logging in, enter a ticket title.
4. Select **Create Ticket** to submit the ticket.
5. View the submitted ticket under **Ticket Records**.
6. Use **Refresh Ticket** to reload the records.
7. Select **Export CSV** to create a report.
8. Select **Log Out** to leave the application. The current application behavior closes the app.

## Data storage

The application stores ticket records in the user's Windows Application Data folder:

`%APPDATA%\HelpdeskApp\tickets.csv`

The exported report is saved in the same folder as:

`HelpdeskReport.csv`

Use fictional or authorized test information when testing. Do not commit real user records, passwords, or other private information to the repository.

## Testing notes

The project was built successfully using the .NET 8 SDK. Manual checks performed include application startup, login validation, ticket creation, viewing and refreshing records, CSV export, and checking that saved tickets remain after reopening the application.

## Limitations and items to review

- Confirm whether **Log Out** is intended to close the application or return to the login screen.
- The application currently allows more than one ticket with the same title. Confirm whether duplicate titles should be allowed.
- Add any additional setup details if the project configuration changes.
