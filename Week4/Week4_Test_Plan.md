# ITELEC2 Week 4 – Helpdesk System Test Plan

**Name:** Carryl Mariz M. Patawaran  
**Section:** BSIT2.3  
**Application:** Helpdesk System (C# Windows Forms, .NET 8, SQL Server LocalDB)

Record the actual outcome and evidence after running each test. Do not mark a test as passed until it has been performed.

| No. | Test / task | Test data / action | Expected result | Actual result | Pass / fail | Evidence |
|---:|---|---|---|---|---|---|
| 1 | Create ticket | Title: Printer not working; status OPEN | Ticket is saved and appears in the grid | To be completed | Pending | [INSERT SCREENSHOT HERE – Create Ticket] |
| 2 | Read tickets | Open or refresh the ticket list | Saved tickets are displayed with their IDs and details | To be completed | Pending | [INSERT SCREENSHOT HERE – Ticket Records] |
| 3 | Update ticket | Select a ticket; change title and status | Only the selected TicketId is updated | To be completed | Pending | [INSERT SCREENSHOT HERE – Updated Ticket] |
| 4 | Delete ticket | Select a ticket and confirm deletion | Only the selected TicketId is deleted | To be completed | Pending | [INSERT SCREENSHOT HERE – Deleted Ticket] |
| 5 | Lower valid title boundary | Enter a one-character title: A | Ticket is accepted | To be completed | Pending | [INSERT SCREENSHOT HERE – One-Character Title] |
| 6 | Upper valid title boundary | Enter a title with 150 characters | Ticket is accepted | To be completed | Pending | [INSERT SCREENSHOT HERE – 150-Character Title] |
| 7 | Blank title | Leave the title empty and create | Validation message appears; no row is inserted | To be completed | Pending | [INSERT SCREENSHOT HERE – Blank Title Validation] |
| 8 | Apostrophe input | Title: O'Brien cannot print | Ticket is saved correctly; no SQL syntax error | To be completed | Pending | [INSERT SCREENSHOT HERE – Apostrophe in Title] |
| 9 | Nonnumeric / out-of-range year | Not applicable to this ticket form; the database schema has no YearLevel field | Record as not applicable; do not claim this system validates a year field | Not applicable | N/A | N/A |
| 10 | Invalid status | Attempt an unsupported status through a test query | SQL CHECK constraint rejects the value | To be completed | Pending | [INSERT SCREENSHOT HERE – Invalid Status Rejected] |
| 11 | Connection failure | Stop LocalDB or use an unavailable database instance, then refresh | Friendly database error appears; no secret or raw connection details are shown | To be completed | Pending | [INSERT SCREENSHOT HERE – Database Connection Error] |
| 12 | CSV export | Click Export CSV | CSV file is created in Documents\HelpdeskReports | To be completed | Pending | [INSERT SCREENSHOT HERE – CSV Export] |

## Test notes

- Test with fictional ticket information only.
- The worksheet asks for at least ten cases. The table includes CRUD, valid boundaries, apostrophe, blank input, invalid status, and connection failure.
- The instructor's year-level test examples do not match the Helpdesk ticket fields. They are marked not applicable rather than being reported as completed.
