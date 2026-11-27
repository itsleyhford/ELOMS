# Presentation Outline (5–10 minutes)

1. **Problem** (1 min) — paper leave/OT forms get lost, balances are tracked by hand, no history.
2. **Features demo** (3–4 min)
   - Log in as `employee.juan`: dashboard balances → file a leave (AJAX balance) → show the
     exceeds-balance error → file overtime.
   - Log in as `manager.it`: Approvals → reject without remarks (error) → approve (badge changes, no reload)
     → optional AI summary.
   - Request History → timeline of the approved request.
   - Log in as `admin`: Employees CRUD, delete page explaining deactivation, departments.
3. **MVC structure** (1 min) — Models (entities) / ViewModels / Views / thin Controllers / Services with
   the business rules; DI in Program.cs.
4. **Database** (1 min) — 9 tables, ERD, SQL scripts 01 and 02, transaction on approval.
5. **Testing structure** (1–2 min) — unit tests for every rule; Playwright UI tests with
   Pages / Tests / TestData / Utils, BaseTest, data-driven boundaries, smoke vs regression, TestCases.md
   execution log. Run `dotnet test --filter "Category=smoke"` live if time allows.
6. **AI feature** (30 s) — "Help me write the reason" and AI summary, behind `IAiAssistant`; works without a key.
