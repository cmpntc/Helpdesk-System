WEEK 5 – MILESTONE 1: MIDTERM PREPARATION AND DEFENSE
Name: Carryl Mariz M. Patawaran
Section: BSIT2.3
Project Title: Helpdesk System
Programming Language: C#
Framework: .NET 8 Windows Forms
Database: SQL Server LocalDB

1. PROJECT OVERVIEW
The Helpdesk System is a C# Windows Forms application used to manage helpdesk tickets. It allows users to create, view, update, and delete ticket records.
The system also includes login authentication, activity logging, and CSV report exporting. It uses SQL Server LocalDB to store ticket information.
2. CLASS DESIGN DOCUMENTATION
2.1 Classes and Responsibilities
Class
Responsibility
Program
Starts the application.
Auth
Prepares user data and checks login credentials.
Logger
Records application activities.
LoginForm
Displays the login screen and handles login.
MainForm
Displays and manages ticket records.
TicketRepository
Handles database connections and CRUD operations.

2.2 Properties and Fields
Class
Field
Access Level
Purpose
Auth
folder
Private static
Stores the application folder path.
Auth
path
Private static
Stores the user file path.
Auth
HashSize
Private constant
Sets the password hash size.
Auth
Iterations
Private constant
Sets password hashing iterations.
Logger
folder
Private static
Stores the application folder.
Logger
logFile
Private static
Stores the activity log path.
LoginForm
usernameBox
Private
Holds the username input.
LoginForm
passwordBox
Private
Holds the password input.
MainForm
currentUser
Private readonly
Stores the logged-in username.
MainForm
titleBox
Private readonly
Holds the ticket title.
MainForm
statusBox
Private readonly
Holds the ticket status.
MainForm
ticketGrid
Private readonly
Displays ticket records.
MainForm
selectedTicketId
Private
Stores the selected ticket ID.
TicketRepository
ConnectionString
Private constant
Stores the database connection string.

2.3 Methods
Class
Methods
Program
Main()
Auth
PrepareUsers(), Check()
Logger
Write()
LoginForm
LoginButton_Click()
MainForm
AddTicket_Click(), UpdateTicket_Click(), DeleteTicket_Click(), ValidateTicketInput(), LoadTickets(), ExportButton_Click(), ClearFields()
TicketRepository
OpenConnection(), Add(), Update(), Delete(), GetAll(), ExportCsv(), Csv()

2.4 Class Relationships
Program starts the application and opens LoginForm.
LoginForm uses Auth to check login credentials.
Auth checks the user's stored credentials.
Logger records login and ticket activities.
After a successful login, LoginForm opens MainForm.
MainForm uses TicketRepository to manage ticket records.
TicketRepository connects to the database.


2.5 Encapsulation
Encapsulation is used to protect data by controlling access to fields and methods. For example, the database connection string in TicketRepository is private. Other classes use its public methods to perform database operations.
3. INTEGRATED GUI AND DATABASE
The system uses Windows Forms for its graphical interface and SQL Server LocalDB for storing ticket records.
3.1 CRUD Operations
Operation
Description
Create
Adds a new ticket.
Read
Displays saved tickets.
Update
Changes an existing ticket.
Delete
Removes a selected ticket.

The MainForm handles user actions, while TicketRepository performs the database operations.
Login screen

Main ticket management screen

Successful ticket creation



Displayed ticket records

Updated ticket

Delete Ticket confirmation
 

3.2 Database Structure
Database Name: HelpdeskDb
Table Name: Tickets
Column
Data Type
Description
TicketId
INT
Unique ticket ID
Username
NVARCHAR(50)
Ticket creator
TicketTitle
NVARCHAR(150)
Ticket title
Status
NVARCHAR(20)
Ticket status
CreatedAt
DATETIME2
Date and time created

Available ticket statuses:
OPEN
PENDING
CLOSED

3.3 Database Workflow
The user clicks a button in MainForm.
The system checks the input.
MainForm calls a method from TicketRepository.
TicketRepository opens a database connection.
The SQL command performs the requested operation.
The application displays the result.
The system uses parameterized SQL commands to safely handle user input.
4. INPUT VALIDATION
The system checks the following:
Ticket title cannot be empty.
Ticket title is limited to 150 characters.
The status field only allows OPEN, PENDING, and CLOSED.
A ticket must be selected before updating or deleting.
The user must confirm before deleting a ticket.
Empty login fields are rejected.
Incorrect login credentials are rejected.
Blank ticket title validation

Invalid login message

5. TEST PLAN AND VERIFICATION RESULTS
The following table shows the tests performed on the Helpdesk System.
Test / Task
Expected Result
Actual Result
Pass / Fail
Open application
Login screen appears.
Login screen opened successfully.
PASS
Valid login
Main screen opens.
Main screen opened successfully.
PASS
Invalid login
Error message appears.
Invalid username or password message appeared.
PASS
Blank login
Required-fields message appears.
Required-fields message appeared.
PASS
Create ticket
Ticket is saved.
New ticket was saved successfully.
PASS
Read tickets
Records are displayed.
Ticket records were displayed.
PASS
Update ticket
Ticket is updated.
Selected ticket was updated successfully.
PASS
Delete ticket
Ticket is deleted.
Selected ticket was deleted successfully.
PASS
Blank ticket title
Input is rejected.
Validation message appeared.
PASS
Title over 150 characters
Additional characters are not allowed.
The system only allows up to 150 characters. Additional characters cannot be typed.
PASS
Invalid ticket status
Only valid status choices are available.
The status field only provides OPEN, PENDING, and CLOSED.
PASS
Apostrophe in title
Ticket is saved correctly.
The ticket titled "Can't access my account" was created successfully.
PASS
Export CSV
CSV report is created with ticket records.
The CSV file was created and contained the ticket records.
PASS


6. GITHUB REPOSITORY
Repository Name: Helpdesk-System
GitHub Link:
https://github.com/cmpntc/Helpdesk-System
The project folder contains six files:
.gitignore
Auth.cs
Logger.cs
Program.cs
HelpdeskSystem.csproj
Helpdesk_Setup.sql
Git is used to record project changes, while GitHub stores the source code online.
GitHub repository

HelpdeskSystem folder 

7. SYSTEM DESIGN DECISIONS
7.1 Desktop Application vs. Web Application
A desktop application was selected because Windows Forms is suitable for developing an application that runs on a Windows computer.
A web application would allow users to access the system through different devices, but it would require web hosting and additional setup.
7.2 Local Database vs. Network Database
The project uses SQL Server LocalDB because it is suitable for local development and testing.
A network database would be more suitable if multiple users needed to access shared ticket records.
CONCLUSION
The Helpdesk System demonstrates CRUD operations, database integration, and object-oriented programming using C# Windows Forms and SQL Server LocalDB.
This activity helped me understand class responsibilities, encapsulation, input validation, database operations, testing, and GitHub version control.



