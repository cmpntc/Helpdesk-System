# Week 4 – Broken Code Audit Report

**Application:** Helpdesk System  
**Name:** Carryl Mariz M. Patawaran  
**Section:** BSIT2.3

| Defect / test | Possible cause in an unsafe implementation | Correction in the Week 4 version | Retest result |
|---|---|---|---|
| Apostrophe in ticket title (O'Brien) | User input is joined directly into SQL text, causing a malformed query | Uses typed SQL parameters such as `@TicketTitle` | To be tested |
| Blank ticket title | No required-field validation | Checks `string.IsNullOrWhiteSpace` before saving | To be tested |
| Ticket title exceeds allowed length | Input length is not checked | TextBox limit and validation enforce 150 characters | To be tested |
| Unsafe update | UPDATE statement has no specific row condition | UPDATE uses `WHERE TicketId = @TicketId` | To be tested |
| Unsafe delete | DELETE statement has no specific row condition | DELETE uses `WHERE TicketId = @TicketId` and asks for confirmation | To be tested |
| Unsupported status | Application accepts arbitrary status values | ComboBox restricts choices and SQL CHECK constraint validates stored values | To be tested |
| Database connection failure | Exception is not handled for the user | SQL exceptions show a friendly database error message | To be tested |

## Audit limitation

The original Helpdesk project stored ticket data in a CSV file. The Week 4 implementation changes ticket storage to SQL Server LocalDB so that parameterized database CRUD can be demonstrated. The defects above describe risks to check and the corrections included; do not state that a defect was reproduced or fixed in a live test until the retest has been performed.
