# Presentation Outline (5–10 minutes)

1. **Problem** (1 min) — paper leave/OT forms get lost, balances are tracked by hand, no history.
2. **Features demo** (3–4 min)
   - Signed out: landing page → Create account (saved as inactive) → login shows "waiting for HR
     approval". Tap the sloth for a reaction.
   - Log in as `employee.juan`: dashboard balances → file a leave (AJAX balance) → show the
     exceeds-balance error → file overtime.
   - Log in as `manager.it`: Approvals → reject without remarks (error) → approve (badge changes, no reload)
     → optional AI summary.
   - Request History → timeline of the approved request.
   - Log in as `admin`: activate the new account from "Accounts awaiting activation", Employees CRUD,
     delete page explaining deactivation (button reads Deactivate), departments, request list search
     and department filter.
3. **MVC structure** (1 min) — same layout as the class sample: Controllers / Data (ApplicationDbContext +
   Services with the business rules) / Migrations / Models (entities, ViewModels) / Views
   (AddEmployeeView, EmployeeListView, ...); DI in Program.cs.
4. **Database** (1 min) — 9 tables, ERD, SQL scripts 01 and 02, transaction on approval.
5. **Testing** (1 min) — `ELOMS.UITests` (NUnit 4 + Playwright, Edge): run the Login tests from Test
   Explorer and show the test plan (TESTQUA format).
6. **AI feature** (30 s) — "Help me write the reason" and AI summary, behind `IAiAssistant`; works without a key.
