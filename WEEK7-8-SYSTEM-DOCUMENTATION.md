# Helpdesk System — Week 7–8 System Documentation

## 1. System Overview

The Helpdesk System is a C# Windows Forms desktop application for handling basic helpdesk ticket records. A user signs in, creates a ticket by entering a title, views saved ticket records, refreshes the displayed records, and exports ticket information to a CSV report.

## 2. System Requirements

- Windows operating system
- .NET 8 SDK
- Visual Studio or Visual Studio Code with C# support

The Windows Forms project file is `HelpdeskWinForms/HelpdeskWinForms.csproj`.

## 3. Installation and Running the System

1. Clone or download the repository: https://github.com/cmpntc/Helpdesk-System
2. Open the downloaded `Helpdesk-System` folder.
3. Open a terminal in the repository's root folder.
4. Build the Windows Forms project:

   ```powershell
   dotnet build .\HelpdeskWinForms\HelpdeskWinForms.csproj
   ```

5. Run the application:

   ```powershell
   dotnet run --project .\HelpdeskWinForms\HelpdeskWinForms.csproj
   ```

A successful build should complete without errors. The application should then open to its login screen.

## 4. Main Features and User Workflow

### 4.1 Login

The user enters a username and password. The system checks the entered credentials. During testing, valid credentials opened the dashboard. Incorrect credentials displayed **“Invalid user or password”**, while empty username or password fields displayed **“Please enter username and password”**.

**Screenshot — Login Screen**

> **[INSERT SCREENSHOT HERE: Login Screen]**

*Replace this placeholder with a screenshot showing the login form. Do not include or reveal the actual password.*

### 4.2 Create a Ticket

The user enters a ticket title and selects **Create Ticket**. The submitted ticket is saved and appears in Ticket Records. A fictional ticket title was used during testing.

**Screenshot — Ticket Creation**

> **[INSERT SCREENSHOT HERE: Ticket Creation]**

*Replace this placeholder with a screenshot showing the ticket title entered before or after selecting Create Ticket. Use fictional test information.*

### 4.3 View and Refresh Ticket Records

The user can view the saved tickets in the Ticket Records area and select **Refresh Ticket** to refresh the displayed records.

**Screenshot — Ticket Records**

> **[INSERT SCREENSHOT HERE: Ticket Records]**

*Replace this placeholder with a screenshot showing the created ticket in the records list.*

### 4.4 Export CSV

The user selects **Export CSV** to create a report of the saved ticket records. The exported report can be opened to check that the ticket information was included.

**Screenshot — CSV Export**

> **[INSERT SCREENSHOT HERE: CSV Export or Opened CSV Report]**

*Replace this placeholder with a screenshot showing the export result or the opened CSV report. Hide any private information.*

### 4.5 Log Out

Selecting **Log Out** closes the entire application. This behavior was tested and confirmed as the intended behavior for this project.

**Screenshot — Dashboard and Log Out Button (Optional)**

> **[INSERT SCREENSHOT HERE: Dashboard with Log Out Button]**

*This screenshot is optional if the dashboard screenshot already shows the Log Out button.*

## 5. Data Storage

The application stores its local data under the current Windows user's Application Data folder:

- Ticket records: `%APPDATA%\HelpdeskApp\tickets.csv`
- User credentials file: `%APPDATA%\HelpdeskApp\users.txt`
- Exported report: `%APPDATA%\HelpdeskApp\HelpdeskReport.csv`

The application uses local CSV/text files for this project; this documentation does not describe a separate database server. Do not place real personal information or passwords in test evidence or public repository files.

## 6. System Architecture

The application is a Windows desktop application built with C# and Windows Forms on .NET 8. The user interacts with the graphical interface. The application validates login information, handles ticket actions, and reads or writes local files in the Windows Application Data folder. The CSV export function creates a report from the saved ticket records.

**High-level flow:**

User → Windows Forms interface → application logic → local files  
　　　　　　　　　　　　　　　　　　　　　　　　　↘ CSV report

## 7. Testing Results

The following manual checks were reported during testing. The test ticket used fictional information.

| No. | Test | Expected result | Observed result | Status |
|---|---|---|---|---|
| 1 | Open the application | Login screen appears | Login screen appeared | PASS |
| 2 | Sign in with valid credentials | Dashboard opens | Dashboard opened | PASS |
| 3 | Enter incorrect credentials | “Invalid user or password” appears | Message appeared | PASS |
| 4 | Submit empty login fields | “Please enter username and password” appears | Message appeared | PASS |
| 5 | Create a ticket | Ticket appears in Ticket Records | Ticket appeared immediately | PASS |
| 6 | Refresh ticket records | Saved ticket remains visible | Ticket remained visible | PASS |
| 7 | Export CSV | CSV report is created | CSV opened and included the ticket title | PASS |
| 8 | Log out | Application closes | Application closed as intended | PASS |
| 9 | Create another ticket with the same title | Behavior follows the duplicate-ticket requirement | A second ticket with the same title was created | REVIEW |
| 10 | Reopen the application and check records | Previously saved ticket remains available | Previously saved ticket remained | PASS |

**Build verification:** The Windows Forms project was built with the .NET 8 SDK. The build completed with 0 warnings and 0 errors, and the application launched successfully.

## 8. User Acceptance Testing (UAT)

One additional tester was asked to try the application. The feedback reported was that the system was easy to use and understand. This is a brief usability observation, not a large-scale user evaluation.

| UAT item | Finding |
|---|---|
| Tester | One additional tester; name not recorded |
| Test data | Fictional test data |
| Feedback | The system was easy to use and understand |
| Overall observation | The basic workflow was understandable to the tester |

No personal information about the tester is included in this report.

**Screenshot — UAT Evidence (Optional)**

> **[INSERT SCREENSHOT HERE: UAT Testing or Feedback Evidence]**

*Add this only if you have a screenshot that does not reveal the tester's private information.*

## 9. Issues and Limitations to Review

1. **Duplicate ticket titles:** The system currently permits multiple tickets with the same title. Confirm whether duplicates should be allowed.
2. **Local file storage:** Ticket records are stored on the local computer rather than in a shared database server. This limits shared access across different computers unless additional storage or synchronization is implemented.
3. **UAT coverage:** The feedback recorded here is from one additional tester. More testers can provide broader usability feedback if time permits.

## 10. Maintenance Notes

- Keep the .NET 8 SDK and project dependencies compatible with the project.
- Back up the local HelpdeskApp data folder before making changes that could affect saved records.
- Test login, ticket creation, ticket viewing, refresh, and CSV export after code changes.
- Use fictional data for demonstrations and screenshots.
- Do not commit user data, passwords, or private records to GitHub.

## 11. Final Readiness

The project has been built and the main login, ticket creation, ticket viewing, refresh, persistence, CSV export, and logout workflows have been manually tested. Before final submission, replace each screenshot placeholder with the matching screenshot and review the duplicate-title behavior with the project requirements.
