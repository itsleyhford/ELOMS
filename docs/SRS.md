# Software Requirements Specification (Draft)
## Employee Leave and Overtime Management System (ELOMS)

Version 0.2 · 2026-12-14 · BSIT Final Project, University of Cebu – Banilad

Authors (group Pawerranger): Denmark T. Arenas (Technical Writer, Frontend Developer), Lifford E. Lawas (Backend Developer, Frontend Developer), Russle Jude S. Navarro (Database Administrator, Backend Developer), Anthony John Plaza (Project Manager, QA)

---

## 1. Introduction

### 1.1 Purpose
This document describes the requirements of ELOMS, a web application that lets employees file leave,
overtime and undertime requests online and lets managers and HR approve or reject them. It is written
for the project team, the instructor, and testers.

### 1.2 Scope
ELOMS replaces paper request forms. It covers employee records and departments, leave types and yearly
balances, filing of leave/overtime/undertime requests, approval by managers/HR, and a history of every
status change. Payroll computation, attendance (time in/out) and email notifications are not included.

### 1.3 Definitions
| Term | Meaning |
|---|---|
| Leave | Paid/unpaid absence for one or more working days (Vacation, Sick, Emergency, Maternity/Paternity, Bereavement) |
| Overtime (OT) | Work after regular hours, 0.5–8 hours in 0.5-hour steps |
| Undertime (UT) | Leaving before the 5:00 PM shift end, 0.5–4 hours |
| Working day | Monday to Friday |
| Balance | Allocated days minus used days, per employee, leave type and year |
| Request status | Pending, Approved, Rejected, Cancelled |
| Request log | One history row per status change |
| Admin (HR) | Account with full access; has no employee record |

### 1.4 References
CLAUDE.md (project rules), ASP.NET Core MVC documentation, EF Core documentation.

---

## 2. Overall Description

### 2.1 Users and roles
| Role | Description | Main tasks |
|---|---|---|
| Admin (HR) | HR staff | Manage employees, departments, leave types, balances; approve any request; view all history |
| Manager | Department head | Approve/reject requests of employees in their department; view team history; file own requests |
| Employee | Regular staff | File, edit, cancel own pending requests; view own balances and history |

### 2.2 Operating environment
- Server: ASP.NET Core MVC on .NET 10, Kestrel, MySQL 8.
- Client: any modern browser (Chrome, Edge, Firefox) on desktop or mobile; Bootstrap 5 responsive layout.

### 2.3 Design and implementation constraints
- ASP.NET Core MVC with Razor views; EF Core 9 with Pomelo MySQL provider.
- Cookie authentication with the application's own `users` table; passwords hashed with `PasswordHasher`.
- SQL scripts are the official database deliverable.
- Secrets (database password, AI key) are kept in user-secrets or environment variables.

### 2.4 Assumptions and dependencies
- One work shift, Monday–Friday, ending at 5:00 PM. Public holidays are not excluded from leave days.
- A leave that crosses New Year is charged to the balance of the year it starts in.
- The late-filing exception (FR-15) applies to the leave type named "Sick"; renaming that type removes it.
- Each employee has at most one login account.
- The AI feature depends on an external AI API and an API key; the system works without it.

---

## 3. Functional Requirements

### 3.1 Authentication
| ID | Requirement |
|---|---|
| FR-01 | The system shall let a user log in with username and password. |
| FR-02 | The system shall refuse wrong credentials with the message "Invalid username or password." |
| FR-03 | The system shall refuse inactive accounts or accounts of inactive employees. |
| FR-04 | The system shall let a logged-in user log out. |
| FR-05 | The system shall restrict pages by role and redirect unauthorized users to an Access Denied page. |
| FR-37 | Visitors who are not signed in shall see a landing page that introduces the system and links to Login, Register, About and Contact. |
| FR-38 | A visitor shall be able to register (name, work email, department, position, username, password). The account is saved as an inactive Employee; nobody can register as Manager or Admin. |
| FR-39 | Signing in to a registered account that is not yet activated shall show "Your account is waiting for HR approval". Admin activates it by editing the employee and ticking Active; the dashboard lists accounts awaiting activation. |

### 3.2 Employee management
| ID | Requirement |
|---|---|
| FR-06 | Admin shall create, view, edit employees (number, name, email, contact, position, employment type, date hired, department, manager, active). |
| FR-07 | Employee number and email shall be unique. |
| FR-08 | Admin may create a login account (Employee or Manager) when creating an employee. |
| FR-09 | Deleting an employee with request history shall deactivate the record instead; the confirmation page explains this and the button reads "Deactivate". |
| FR-10 | Admin shall create, view, edit and delete departments; a department with employees cannot be deleted. |
| FR-11 | Lists shall support search, filters and pagination. |

### 3.3 Leave management
| ID | Requirement |
|---|---|
| FR-12 | Admin shall manage leave types (name, default days per year, paid, requires attachment). |
| FR-13 | Each employee shall have a balance per leave type and year; missing balances are created from the default days. |
| FR-14 | An employee shall file a leave with leave type, start date, end date and reason. |
| FR-15 | The end date shall be on or after the start date; leave may not start more than 30 days in the past except sick leave. |
| FR-16 | Total days shall be the number of working days between the dates, inclusive. |
| FR-17 | A leave shall not exceed the remaining balance of that type and year. |
| FR-18 | A leave shall not overlap another Pending/Approved leave of the same employee. |
| FR-19 | Selecting a leave type shall show the remaining balance without reloading the page (AJAX). |
| FR-40 | Selecting a leave type marked "requires attachment" shall show a reminder to submit the document to HR (the system does not store files). |
| FR-41 | Leave, overtime and undertime lists shall have a status filter and a text search; the Admin, who sees every employee's requests, also gets a department filter. |

### 3.4 Overtime and undertime
| ID | Requirement |
|---|---|
| FR-20 | An employee shall file overtime with date, start time, end time and reason; hours are computed. |
| FR-21 | Overtime shall be 0.5 to 8.0 hours in 0.5-hour steps, with end time after start time. |
| FR-22 | An employee shall file undertime with date, requested time out and reason; hours are computed from 5:00 PM. |
| FR-23 | Undertime shall be 0.5 to 4.0 hours. |

### 3.5 Request approval
| ID | Requirement |
|---|---|
| FR-24 | Managers shall see pending requests of employees in their department; Admin sees all. |
| FR-25 | Approve and Reject shall update the request and its status badge without reloading the page (AJAX). |
| FR-26 | Only Pending requests can be edited, cancelled, approved or rejected. |
| FR-27 | A user cannot approve or reject their own request. |
| FR-28 | Rejection requires remarks; approval remarks are optional. |
| FR-29 | Approving a leave deducts the days from the balance in the same database transaction as the status change. |

### 3.6 Request tracking
| ID | Requirement |
|---|---|
| FR-30 | Every status change (Submitted, Edited, Approved, Rejected, Cancelled) shall be written to the request log. |
| FR-31 | The history page shall list processed requests with approver and date, filtered by type, status and text, scoped by role. Choosing Pending in the status filter shows requests still waiting. |
| FR-32 | Each request shall have a timeline of its log rows. |

### 3.7 Information pages
| ID | Requirement |
|---|---|
| FR-33 | The system shall have About and Contact pages showing application details, the authors (team names and roles) and contact information. They are linked from the signed-out pages. |
| FR-42 | The sloth mascot shown on the pages shall react with a short message when tapped or clicked. |

### 3.8 AI Request Assistant (bonus)
| ID | Requirement |
|---|---|
| FR-34 | "Help me write the reason" shall turn the employee's notes into a professional reason that the employee can edit. |
| FR-35 | "AI summary" shall summarize a pending request with balance, monthly request count and teammate overlaps; it only advises. |
| FR-36 | Without an API key, or on error, AI buttons are disabled or show a friendly message and the rest of the system works. |

---

## 4. Non-Functional Requirements
| ID | Category | Requirement |
|---|---|---|
| NFR-01 | Security | Passwords are stored only as salted hashes (PBKDF2 via PasswordHasher). |
| NFR-02 | Security | All POST requests, including AJAX, require an anti-forgery token. |
| NFR-03 | Security | Authorization is checked on the server (role, ownership, department), not from hidden fields. |
| NFR-04 | Security | Secrets are never stored in appsettings.json or source control. |
| NFR-05 | Usability | Consistent Bootstrap 5 layout; field-level validation messages; toast feedback after actions; colored status badges. |
| NFR-06 | Usability | Pages are usable on mobile width (responsive navbar and tables). |
| NFR-07 | Reliability | Leave approval and balance deduction are atomic (one transaction). |
| NFR-08 | Maintainability | Business rules live in Data/Services; controllers stay thin. |
| NFR-09 | Performance | Lists are paginated (10–15 rows per page). |
| NFR-10 | Testability | Inputs, buttons, tables and status badges carry `data-test` attributes for browser testing. |

---

## 5. Use Cases

| ID | Use case | Actor | Main flow | Alternate flows |
|---|---|---|---|---|
| UC-00 | Register | Visitor | Landing → Create account → fill in details → Register → saved as inactive | Duplicate username/email → error; login before activation → "waiting for HR approval" |
| UC-01 | Log in | All | Enter username/password → dashboard | Wrong password / inactive → error |
| UC-02 | Manage employees | Admin | List → New/Edit → Save → toast | Duplicate number/email → error; delete with history → deactivate |
| UC-03 | Manage departments | Admin | List → New/Edit/Delete | Department with employees → delete blocked |
| UC-04 | File leave | Employee, Manager | Choose type (balance loads) → dates → reason → Submit → Pending | Exceeds balance, overlap, end before start → error |
| UC-05 | File overtime | Employee, Manager | Date, start, end, reason → Submit | Hours outside 0.5–8 → error |
| UC-06 | File undertime | Employee, Manager | Date, time out, reason → Submit | Hours outside 0.5–4 → error |
| UC-07 | Edit / cancel request | Owner | Open pending request → Edit or Cancel → confirm | Not pending → refused |
| UC-08 | Approve / reject | Manager, Admin | Approvals → (remarks) → Approve/Reject → badge updates | No remarks on reject → error; own request not listed |
| UC-09 | View history | All | History → filter → timeline | — |
| UC-11 | Activate registered account | Admin | Dashboard card or Employees (Inactive) → Edit → tick Active → Save | — |
| UC-10 | Get AI help | Employee, Manager | Click AI button → text/summary appears | No key/failure → friendly message |

---

## 6. ERD

```mermaid
erDiagram
    departments ||--o{ employees : has
    employees ||--o{ employees : manages
    employees ||--o| users : "logs in as"
    employees ||--o{ leave_balances : has
    leave_types ||--o{ leave_balances : for
    employees ||--o{ leave_requests : files
    leave_types ||--o{ leave_requests : "type of"
    employees ||--o{ overtime_requests : files
    employees ||--o{ undertime_requests : files
    users ||--o{ leave_requests : processes
    users ||--o{ overtime_requests : processes
    users ||--o{ undertime_requests : processes
    users ||--o{ request_logs : "acted by"
```

`request_logs` refers to a request by (`request_kind`, `request_id`) because one table holds the history of
all three request types.

---

## 7. Data Dictionary

| Table | Column | Type | Notes |
|---|---|---|---|
| departments | id | INT PK AI | |
| | name | VARCHAR(100) | unique |
| | description | VARCHAR(255) | nullable |
| employees | id | INT PK AI | |
| | employee_no | VARCHAR(20) | unique |
| | first_name, last_name | VARCHAR(50) | |
| | email | VARCHAR(100) | unique |
| | contact_no | VARCHAR(20) | nullable |
| | position | VARCHAR(100) | |
| | employment_type | VARCHAR(20) | Regular / Probationary / Contractual (CHECK) |
| | date_hired | DATE | |
| | department_id | INT FK → departments | ON DELETE RESTRICT |
| | manager_id | INT FK → employees | nullable, ON DELETE SET NULL |
| | is_active | TINYINT(1) | 0 = deactivated |
| users | id | INT PK AI | |
| | username | VARCHAR(50) | unique |
| | password_hash | VARCHAR(255) | PasswordHasher V3 hash |
| | role | VARCHAR(20) | Admin / Manager / Employee (CHECK) |
| | employee_id | INT FK → employees | unique, nullable for Admin |
| | is_active | TINYINT(1) | |
| | last_login_at | DATETIME | nullable |
| leave_types | id, name | INT PK, VARCHAR(50) unique | |
| | default_days_per_year | DECIMAL(5,1) | |
| | is_paid, requires_attachment | TINYINT(1) | |
| leave_balances | id | INT PK AI | |
| | employee_id, leave_type_id, year | INT | UNIQUE(employee_id, leave_type_id, year) |
| | allocated_days, used_days | DECIMAL(5,1) | remaining = allocated − used |
| leave_requests | id | INT PK AI | |
| | employee_id, leave_type_id | INT FK | |
| | start_date, end_date | DATE | CHECK end ≥ start |
| | total_days | DECIMAL(5,1) | working days |
| | reason | VARCHAR(500) | |
| | status | VARCHAR(20) | Pending / Approved / Rejected / Cancelled (CHECK) |
| | processed_by_user_id | INT FK → users | nullable |
| | processed_at | DATETIME | nullable |
| | remarks | VARCHAR(500) | required when rejected |
| overtime_requests | ot_date, start_time, end_time | DATE, TIME, TIME | CHECK end > start |
| | hours | DECIMAL(4,1) | CHECK 0.5–8.0; plus status/processing columns as above |
| undertime_requests | ut_date, requested_time_out | DATE, TIME | |
| | hours | DECIMAL(4,2) | CHECK 0.5–4.0; plus status/processing columns |
| request_logs | request_kind | VARCHAR(20) | Leave / Overtime / Undertime |
| | request_id | INT | id in the matching request table |
| | action | VARCHAR(20) | Submitted / Approved / Rejected / Cancelled / Edited |
| | from_status, to_status | VARCHAR(20) | from is null for Submitted |
| | acted_by_user_id | INT FK → users | |
| | remarks, acted_at | VARCHAR(500), DATETIME | |

All tables also have `created_at` and `updated_at` (DATETIME) except `request_logs` (`acted_at`).

---

## 8. UI Page List

| Page | URL | Roles |
|---|---|---|
| Landing | / (signed out) | Anonymous |
| Login / Register | /Account/Login, /Account/Register | Anonymous |
| Access Denied | /Account/AccessDenied | All |
| Dashboard | / (signed in) | All logged in |
| About / Contact | /Home/About, /Home/Contact | Everyone (nav links shown when signed out) |
| Employees (list, create, details, edit, delete, edit balance) | /Employee/... | Admin |
| Departments (list, create, details, edit, delete) | /Department/... | Admin |
| Leave Types (list, create, edit, delete) | /LeaveType/... | Admin |
| Leave Requests (list, file, edit, details, cancel) | /LeaveRequest/... | All (Admin sees all, read-only) |
| Overtime Requests | /OvertimeRequest/... | All |
| Undertime Requests | /UndertimeRequest/... | All |
| Approvals | /Approval | Admin, Manager |
| Request History + timeline | /RequestHistory, /RequestHistory/Details | All (scoped by role) |

---

## 9. Test Summary
UI tests (NUnit 4 + Microsoft Playwright, Microsoft Edge) are in the `ELOMS.UITests` project. They
cover the Login page so far (empty fields, wrong password, unknown username, and sign-in/logout for
each role); Register comes next. The test plan (TESTQUA format) is kept by the team as
`ELOMS_Test_Plan.docx`.
