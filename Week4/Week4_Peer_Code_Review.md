# Week 4 – Peer Code Review Report

**Project:** Helpdesk System  
**Reviewer:** __________________________  
**Author:** Carryl Mariz M. Patawaran  
**Section:** BSIT2.3  
**Date:** __________________

| Review item | What to inspect | Finding / notes | Fix or action |
|---|---|---|---|
| Parameterized queries | INSERT, UPDATE, and DELETE use SQL parameters | Included in `Program.cs` through `SqlParameter` values | Verify during peer review |
| Input validation | Required title, maximum length, allowed status | Included before INSERT and UPDATE | Verify blank and long input |
| Resource disposal | Connections, commands, and readers use `using` | Included in repository and CRUD methods | Verify no undisposed database objects |
| Targeted changes | UPDATE and DELETE filter by TicketId | Both statements use `WHERE TicketId = @TicketId` | Verify selected row only changes |
| Error handling | Database exceptions show friendly messages | SQL exceptions are caught in the GUI | Test connection failure |
| Database constraints | Required columns, primary key, valid status | Defined in `Week4_Setup.sql` | Execute setup script and inspect table |

## Reviewer comments

To be completed by the actual peer reviewer after inspecting and running the project.

**One validation choice to explain aloud:** The ticket title is trimmed and checked for blank input before saving. The maximum length is limited to 150 characters to match the database column.
