# Week 5 Test Plan and Verification Worksheet

**Project:** Helpdesk System  
**Course:** ITELEC2 — C# Language  
**Repository:** https://github.com/cmpntc/Helpdesk-System

Record the actual result after performing each test. Add screenshots or evidence links in the last column. Do not mark a test as passed before testing it.

| No. | Test / task | Expected result | Actual result | Pass / fail | Evidence |
|---:|---|---|---|---|---|
| 1 | Build the project from a clean start | Project builds without errors. | To be recorded after testing. | Pending | Insert build screenshot |
| 2 | Run the database setup script | HelpdeskDb and dbo.Tickets are created. | To be recorded after testing. | Pending | Insert database screenshot |
| 3 | Sign in with a valid test account | Ticket window opens. | To be recorded after testing. | Pending | Insert login screenshot |
| 4 | Submit blank username or password | Login is rejected and a validation message appears. | To be recorded after testing. | Pending | Insert validation screenshot |
| 5 | Sign in with an invalid account | Login is rejected. | To be recorded after testing. | Pending | Insert validation screenshot |
| 6 | Create a ticket with a valid title | Ticket is saved and appears in the grid. | To be recorded after testing. | Pending | Insert create-ticket screenshot |
| 7 | Submit a blank ticket title | Ticket is not saved and a validation message appears. | To be recorded after testing. | Pending | Insert blank-title screenshot |
| 8 | Create a ticket title containing an apostrophe (example: `Printer won't start`) | Ticket is saved correctly because SQL parameters are used. | To be recorded after testing. | Pending | Insert apostrophe test screenshot |
| 9 | Update a selected ticket | The selected database record is updated. | To be recorded after testing. | Pending | Insert update screenshot |
| 10 | Delete a selected ticket and confirm | The selected record is removed from the database. | To be recorded after testing. | Pending | Insert delete screenshot |
| 11 | Refresh the ticket grid | The grid reloads the records from the database. | To be recorded after testing. | Pending | Insert refresh screenshot |
| 12 | Export the ticket records | HelpdeskReport.csv is created in Documents\HelpdeskReports. | To be recorded after testing. | Pending | Insert CSV screenshot |
| 13 | Stop LocalDB or make the database unavailable, then request records | The application shows a database error message instead of crashing. | To be recorded after testing. | Pending | Insert database-error screenshot |
| 14 | Try a title longer than 150 characters | Input is rejected or limited; no invalid record is saved. | To be recorded after testing. | Pending | Insert validation screenshot |

## Defect and retest record

| Defect / issue | Correction made | Retest result | Evidence |
|---|---|---|---|
| Record any issue found during testing. | Describe the fix. | Record the actual retest result. | Add screenshot or link. |

## Submission evidence checklist

- [ ] Build output screenshot
- [ ] Database setup screenshot
- [ ] Successful login screenshot
- [ ] Create and read ticket screenshots
- [ ] Update ticket screenshot
- [ ] Delete ticket screenshot
- [ ] Blank-input rejection screenshot
- [ ] Apostrophe-input test screenshot
- [ ] Database-failure test screenshot
- [ ] CSV export screenshot
- [ ] Completed Actual and Pass/Fail columns
