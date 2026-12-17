# Week 5 — Midterm Preparation and Defense

## 1. User problem

The Helpdesk System provides a simple way to record and manage helpdesk tickets. A user signs in, creates a ticket, views saved records, updates a selected ticket, deletes a ticket when needed, and exports the records to a CSV report.

## 2. Successful workflow to demonstrate

1. Start the application.
2. Sign in with an approved fictional test account.
3. Create a ticket with a sample title.
4. Show that the new record appears in the ticket grid.
5. Select the record and update its title or status.
6. Refresh the grid to show the saved data.
7. Select the record, confirm deletion, and show that it is removed.
8. Export the records to CSV.

## 3. Rejected input to demonstrate

Leave the ticket title blank and select **Create Ticket**. Explain that the application checks the input before calling the repository. The ticket should not be saved, and a validation message should appear.

For the database safety example, create a ticket title containing an apostrophe, such as `Printer won't start`. Explain that values are passed as SQL parameters, not joined into the SQL statement.

## 4. Trace the application flow

**GUI → class → database**

- The user clicks a button in `MainForm`.
- The form validates the input.
- The form calls the matching `TicketRepository` method.
- The repository opens the LocalDB connection and executes a parameterized SQL command.
- The result is returned to the form, which refreshes the grid and displays a message.

Authentication follows `LoginForm` → `Auth.Check()`. Activity logging uses `Logger.Write()`.

## 5. Encapsulation decision

The connection string and SQL statements are inside `TicketRepository`. This hides database details from the form and keeps SQL outside the event handlers. The trade-off is that database changes must be reflected in the repository methods.

## 6. Code review challenge

**Problem: public mutable fields**

If a class exposes public fields, other classes can change its data without validation. Use private fields and controlled public methods or properties.

**Problem: concatenated SQL**

Joining user input directly into an SQL command can cause SQL injection and errors with special characters. Use parameterized SQL commands, as used by the repository.

## 7. Desktop versus web; local versus network database

- **Desktop application:** suitable when users work on Windows computers and need a locally installed application. It can be simpler to deploy for a small local workflow, but users need the application installed.
- **Web application:** suitable when users need access through different devices or locations. It requires web hosting, server maintenance, and additional security planning.
- **Local database:** suitable for a single computer or local demonstration. It is not designed for easy shared access across multiple computers.
- **Network database:** suitable when multiple authorized users need to access shared records. It requires network configuration, access controls, backups, and server maintenance.

## 8. Git repository and evidence

Open the repository and show the single project folder, README, class design, test plan, and commit history. Show the completed test evidence after running the tests.

Repository: https://github.com/cmpntc/Helpdesk-System

## 9. Before the defense

- [ ] Build the project successfully.
- [ ] Run the SQL setup script.
- [ ] Confirm the approved test login works.
- [ ] Demonstrate create, read, update, and delete.
- [ ] Demonstrate blank-input rejection.
- [ ] Demonstrate a title containing an apostrophe.
- [ ] Complete the Actual and Pass/Fail columns in TEST-PLAN.md.
- [ ] Prepare screenshots and show Git history.
- [ ] Keep credentials and real personal records private.
