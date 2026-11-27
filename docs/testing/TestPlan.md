# ELOMS — Test Plan

## 1. Purpose
Describe how the Employee Leave and Overtime Management System (ELOMS) is tested, so that the business
rules and the main pages are proven to work before the final presentation (TESTQUA requirement).

## 2. Scope

**In scope**
- Business rules in `Services/` (CLAUDE.md §5 rules 1–11): working-day calculation, leave balance,
  overlap, overtime/undertime hour limits, pending-only changes, own-request rule, rejection remarks,
  balance deduction, request history.
- Validation attributes and view-model rules (`[Required]`, `[EmailAddress]`, `DateNotBefore`,
  `IValidatableObject` end-after-start checks).
- Password hashing used by the login.
- AI assistant behaviour without a key and on failure (with a fake HTTP handler).
- UI flows in the browser: login/logout and role access, employee and department CRUD, filing
  leave/overtime/undertime, AJAX leave balance, AJAX approve/reject, request history, About/Contact.

**Out of scope**
- Load/performance testing, security penetration testing, cross-browser testing (Chromium only),
  the real AI service (never called by tests), and email notifications (not a feature).

## 3. Approach

| Level | Project | Tool | What | Needs app/DB |
|---|---|---|---|---|
| Unit | `tests/ELOMS.UnitTests` | NUnit 4.3.2 | Pure service methods and validation attributes | No |
| UI (system) | `tests/ELOMS.UITests` | NUnit + Microsoft.Playwright.NUnit | Real pages in Chromium | Yes |

**Techniques**
- **Boundary value analysis**: overtime 0 / 0.5 / 8.0 / 8.5 hours; undertime 0 / 0.5 / 4.0 / 4.5
  hours; leave days = balance − 1 / balance / balance + 1; late filing 30 vs 31 days.
- **Equivalence partitioning**: request status (Pending vs. processed), roles (Admin, Manager,
  Employee), valid vs. invalid login inputs.
- **Data-driven tests**: `[TestCase]` for short rows, `[TestCaseSource]` classes in `TestData/`
  with `.SetDescription(...)` and `.Returns(...)` for return values.
- **Page Object Model** (TESTQUA): `Pages/` hold locators (`data-test` attributes) and actions with no
  assertions; `Tests/` hold the scenarios and assertions; `Utils/TestConfig.cs` holds configuration.
- **Assertions**: NUnit constraint model `Assert.That(actual, constraint, message)`;
  `Assert.EnterMultipleScope()` only to group checks of the same result.

**Test independence**
- Every UI test creates its own data with a unique reason/name (`UITest ... <guid>`), so it can run
  alone and in any order. Leave tests use a random future week to avoid the overlap rule and cancel
  their pending leave afterwards.
- Fixtures that change shared data are `[NonParallelizable]`; read-only fixtures (Login, About/Contact)
  are `[Parallelizable(ParallelScope.Self)]`.

## 4. Categories
- `smoke` — the main happy paths (one per feature): run before every demo. `--filter "Category=smoke"`
- `regression` — validation errors, boundaries, permissions, history.
- `unit` — all unit tests.

## 5. Environment

| Item | Value |
|---|---|
| OS | Windows 10/11 (team laptops); also verified on Ubuntu 24.04 |
| .NET SDK | 10.0 |
| Database | MySQL 8.0, database `eloms_db` freshly created with `01` + `02` scripts |
| Browser | Chromium (Playwright), headless by default |
| App URL | `https://localhost:7001` (`BASE_URL` env var) |
| Test accounts | `admin`, `manager.it`, `employee.juan`, `employee.inactive` — password `Demo@1234` |

## 6. Entry and exit criteria
- **Entry:** solution builds with zero errors; database seeded; app starts.
- **Exit:** all smoke tests pass; no open failures in regression without a Bug ID and an explanation;
  results recorded in the Execution Log of `TestCases.md`.

## 7. Deliverables
- `docs/testing/TestCases.md` — every test case and every execution record.
- Test source code in both test projects.
- Screenshots of failed UI tests (`bin/.../screenshots/`).

## 8. Risks
| Risk | Mitigation |
|---|---|
| UI tests depend on seeded data | Run both SQL scripts before a full run; tests create their own records |
| Shared data changed by parallel tests | `[NonParallelizable]` on data-changing fixtures |
| Leave balance used up after many runs | Balance tests only file pending leave and cancel it; approvals use overtime |
| Dev HTTPS certificate not trusted | Browser context ignores HTTPS errors for localhost |
