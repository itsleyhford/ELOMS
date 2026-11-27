# ELOMS — Test Cases and Execution Log

Every automated test has a Test Case ID. The `[Description]` (or `SetDescription`) of each automated test starts with this ID, so a failing test in the test runner can be traced to this table.

- **Unit** tests: `tests/ELOMS.UnitTests` (no browser, no MySQL) — `dotnet test tests/ELOMS.UnitTests`
- **UI** tests: `tests/ELOMS.UITests` (Playwright; app running + seeded DB) — `dotnet test tests/ELOMS.UITests --settings tests/ELOMS.UITests/ELOMS.UITests.runsettings`
- Some unit IDs cover several `[TestCase]` rows of the same method (for example TC-UNIT-RV-006 has 3 rows), so the runner shows 107 unit test results for the IDs below.

**Totals:** 47 UI test cases (11 smoke, 36 regression) and 82 unit test case IDs (107 executed test results).

## 1. UI test cases

| Test Case ID | Module | Title | Preconditions | Test Data | Steps | Expected Result | Automated test (Class.Method) | Type | Category |
|---|---|---|---|---|---|---|---|---|---|
| TC-APR-001 | Approvals | Manager approves a request; status becomes Approved without reloading | employee.juan files overtime; manager.it logged in | Overtime 18:00–20:00 | 1. Approvals 2. Click Approve on the row | Badge changes to Approved without page reload; result shows approver | ApprovalTests.Manager_ApprovesRequest_StatusIsApproved | UI | smoke |
| TC-APR-002 | Approvals | Rejecting without remarks shows an error and keeps the request pending | employee.juan files overtime; manager.it logged in | Empty remarks | 1. Approvals 2. Click Reject without remarks | Row error "Remarks are required..."; status stays Pending | ApprovalTests.Manager_RejectsWithoutRemarks_ShowsError | UI | regression |
| TC-APR-003 | Approvals | Manager rejects a leave request with remarks | employee.juan files a leave; manager.it logged in | Remarks "Team is short-staffed that week." | 1. Enter remarks 2. Click Reject | Badge changes to Rejected | ApprovalTests.Manager_RejectsLeaveWithRemarks_StatusIsRejected | UI | regression |
| TC-APR-004 | Approvals | A manager's own requests are not in their approval queue | manager.it files own overtime | - | 1. Open Approvals | The manager's own request is not in the queue | ApprovalTests.Manager_DoesNotSeeOwnRequest | UI | regression |
| TC-AUTH-001 | Auth | Valid login as Admin | App running, seeded DB | Username per row, password Demo@1234 | 1. Open /Account/Login 2. Enter username and password 3. Click Login | Dashboard opens; navbar role badge shows Admin / Manager / Employee | LoginTests.Login_WithValidAccount_ShowsDashboard | UI | smoke |
| TC-AUTH-002 | Auth | Valid login as Manager | App running, seeded DB | Username per row, password Demo@1234 | 1. Open /Account/Login 2. Enter username and password 3. Click Login | Dashboard opens; navbar role badge shows Admin / Manager / Employee | LoginTests.Login_WithValidAccount_ShowsDashboard | UI | smoke |
| TC-AUTH-003 | Auth | Valid login as Employee | App running, seeded DB | Username per row, password Demo@1234 | 1. Open /Account/Login 2. Enter username and password 3. Click Login | Dashboard opens; navbar role badge shows Admin / Manager / Employee | LoginTests.Login_WithValidAccount_ShowsDashboard | UI | smoke |
| TC-AUTH-004 | Auth | Wrong password | App running, seeded DB | See title (wrong password / empty username / empty password / inactive user) | 1. Open login page 2. Enter the data 3. Click Login | Stays on login page and shows the exact error message | LoginTests.Login_WithInvalidInput_ShowsError | UI | regression |
| TC-AUTH-005 | Auth | Empty username | App running, seeded DB | See title (wrong password / empty username / empty password / inactive user) | 1. Open login page 2. Enter the data 3. Click Login | Stays on login page and shows the exact error message | LoginTests.Login_WithInvalidInput_ShowsError | UI | regression |
| TC-AUTH-006 | Auth | Empty password | App running, seeded DB | See title (wrong password / empty username / empty password / inactive user) | 1. Open login page 2. Enter the data 3. Click Login | Stays on login page and shows the exact error message | LoginTests.Login_WithInvalidInput_ShowsError | UI | regression |
| TC-AUTH-007 | Auth | Inactive user | App running, seeded DB | See title (wrong password / empty username / empty password / inactive user) | 1. Open login page 2. Enter the data 3. Click Login | Stays on login page and shows the exact error message | LoginTests.Login_WithInvalidInput_ShowsError | UI | regression |
| TC-AUTH-008 | Auth | Logout returns to the login page | Logged in as employee.juan | - | 1. Click Logout in the navbar | Login page opens with toast "You have been logged out." | LoginTests.Logout_ReturnsToLoginPage | UI | regression |
| TC-AUTH-009 | Auth | Employee is blocked from the admin Employees page | Logged in as employee.juan | URL /Employees | 1. Open /Employees | Access Denied page; Employees menu item hidden | LoginTests.Employee_OpensAdminPage_IsDenied | UI | regression |
| TC-AUTH-010 | Auth | Opening a page without logging in redirects to login | Not logged in | URL / | 1. Open the dashboard URL | Redirected to /Account/Login?ReturnUrl=... | LoginTests.AnonymousUser_OpensDashboard_IsRedirectedToLogin | UI | regression |
| TC-DEPT-001 | Departments | Admin creates a department | Logged in as admin | Unique name "UITest Dept xxxx" | 1. Departments > New 2. Enter name, description 3. Save | Toast "Department ... created."; department listed | DepartmentCrudTests.Create_ValidDepartment_AppearsInList | UI | smoke |
| TC-DEPT-002 | Departments | Admin edits a department | Logged in as admin; test creates a department | New name + "After edit" | 1. Search department 2. Edit 3. Change name/description 4. Save | Renamed department listed with new description | DepartmentCrudTests.Edit_Department_SavesChanges | UI | regression |
| TC-DEPT-003 | Departments | Admin deletes an empty department after confirmation | Logged in as admin; test creates an empty department | - | 1. Delete 2. Confirm on the confirmation page | Toast "deleted"; department no longer listed | DepartmentCrudTests.Delete_EmptyDepartment_IsRemoved | UI | regression |
| TC-DEPT-004 | Departments | A department with employees cannot be deleted | Logged in as admin | Information Technology | 1. Click Delete on a department with employees | Delete button disabled; warning says it cannot be deleted | DepartmentCrudTests.Delete_DepartmentWithEmployees_IsBlocked | UI | regression |
| TC-DEPT-005 | Departments | Name is required | Logged in as admin | Empty name | 1. New Department 2. Leave name empty 3. Save | Error "The Name field is required." | DepartmentCrudTests.Create_WithoutName_ShowsRequiredError | UI | regression |
| TC-DEPT-006 | Departments | Duplicate department name is rejected | Logged in as admin | Name "Finance" | 1. New Department 2. Enter existing name 3. Save | Error "A department with this name already exists." | DepartmentCrudTests.Create_DuplicateName_ShowsError | UI | regression |
| TC-EMP-001 | Employees | Admin creates an employee | Logged in as admin | Unique UT-###### employee, Operations | 1. Employees > New 2. Fill form 3. Save | Toast "Employee ... created."; listed as Active | EmployeeCrudTests.Create_ValidEmployee_AppearsInList | UI | smoke |
| TC-EMP-002 | Employees | Admin views employee details | Logged in as admin; test creates an employee | - | 1. Search employee 2. Click View | Name, department, email and status match the saved data | EmployeeCrudTests.Details_ShowsSavedInformation | UI | regression |
| TC-EMP-003 | Employees | Admin edits an employee's position | Logged in as admin; test creates an employee | Position "Senior QA Engineer" | 1. Edit 2. Change position 3. Save | Toast "updated"; new position shown | EmployeeCrudTests.Edit_Position_IsSaved | UI | regression |
| TC-EMP-004 | Employees | Employee without requests is deleted after confirmation | Logged in as admin; test creates an employee with no requests | - | 1. Delete 2. Confirm | Button says Delete; employee removed from list | EmployeeCrudTests.Delete_EmployeeWithoutHistory_IsRemoved | UI | regression |
| TC-EMP-005 | Employees | Employee with request history is deactivated, not deleted (confirmation page explains) | Logged in as admin | EMP-0004 (Juan, has requests) | 1. Click Delete 2. Read confirmation page 3. Cancel | Warning explains the record will be deactivated; button says Deactivate | EmployeeCrudTests.Delete_EmployeeWithHistory_ExplainsDeactivation | UI | regression |
| TC-EMP-006 | Employees | Required fields show errors | Logged in as admin | All required fields empty | 1. New Employee 2. Clear fields 3. Save | Required messages for Employee No., first/last name, email, position | EmployeeCrudTests.Create_EmptyRequiredFields_ShowsErrors | UI | regression |
| TC-GEN-001 | About/Contact | About page loads and shows the team names | App running | - | 1. Open /Home/About | Title "About ELOMS", description, and the 4 team names | AboutContactTests.AboutPage_ShowsDescriptionAndTeam | UI | smoke |
| TC-GEN-002 | About/Contact | Contact page loads and shows contact details and team | App running | - | 1. Open /Home/Contact | Title "Contact Us", email, team list | AboutContactTests.ContactPage_ShowsDetailsAndTeam | UI | smoke |
| TC-LV-001 | Leave | Employee submits a leave request | Logged in as employee.juan | Vacation, 1 day on a random future Monday | 1. File Leave 2. Fill form 3. Submit | Toast "submitted (1 working day/s)"; status Pending (then cancelled as clean-up) | LeaveRequestTests.Submit_ValidLeave_IsPending | UI | smoke |
| TC-LV-002 | Leave | Remaining balance loads by AJAX when a leave type is selected | Logged in as employee.juan | Vacation | 1. File Leave 2. Select leave type 3. Compare with list page | Remaining balance appears without reload and equals the list page value | LeaveRequestTests.SelectLeaveType_LoadsBalanceWithAjax | UI | regression |
| TC-LV-003 | Leave | Balance minus 1 day is accepted | Logged in as employee.juan; Bereavement balance 3 | Days = remaining -1 / 0 / +1 | 1. Pick Monday 2. Read AJAX balance 3. Submit that many days | -1 and 0 accepted; +1 shows "Not enough leave balance..." | LeaveRequestTests.Submit_DaysAroundBalance | UI | regression |
| TC-LV-004 | Leave | Exactly the balance is accepted | Logged in as employee.juan; Bereavement balance 3 | Days = remaining -1 / 0 / +1 | 1. Pick Monday 2. Read AJAX balance 3. Submit that many days | -1 and 0 accepted; +1 shows "Not enough leave balance..." | LeaveRequestTests.Submit_DaysAroundBalance | UI | regression |
| TC-LV-005 | Leave | Balance plus 1 day shows the exceeds-balance error | Logged in as employee.juan; Bereavement balance 3 | Days = remaining -1 / 0 / +1 | 1. Pick Monday 2. Read AJAX balance 3. Submit that many days | -1 and 0 accepted; +1 shows "Not enough leave balance..." | LeaveRequestTests.Submit_DaysAroundBalance | UI | regression |
| TC-LV-006 | Leave | End date before start date shows an error | Logged in as employee.juan | End = start - 3 days | 1. File Leave 2. Enter end before start 3. Submit | Error "End date must be on or after the start date." | LeaveRequestTests.Submit_EndBeforeStart_ShowsError | UI | regression |
| TC-LV-007 | Leave | Employee cancels a pending leave request | Logged in as employee.juan; test files a leave | - | 1. Click Cancel on the pending leave 2. Confirm | Toast "Leave request cancelled."; status Cancelled | LeaveRequestTests.Cancel_PendingLeave_IsCancelled | UI | regression |
| TC-OT-001 | Overtime | Employee submits an overtime request | Logged in as employee.juan | Today 17:00–19:30 | 1. File Overtime 2. Fill form 3. Submit | Toast "submitted (2.5 hours)"; status Pending; hours 2.5 | OvertimeRequestTests.Submit_ValidOvertime_IsPending | UI | smoke |
| TC-OT-002 | Overtime | 0 hours is rejected | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | OvertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-OT-003 | Overtime | 0.5 hours is accepted | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | OvertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-OT-004 | Overtime | 8.0 hours is accepted | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | OvertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-OT-005 | Overtime | 8.5 hours is rejected | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | OvertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-TRK-001 | Tracking | History shows a processed request with approver and date | employee.juan files undertime; manager.it approves | - | 1. Employee opens History 2. Search reason | Status Approved, processed by Ramon Dela Cruz, today's date | RequestHistoryTests.History_ShowsApprovedRequestWithApproverAndDate | UI | regression |
| TC-TRK-002 | Tracking | Request timeline lists every status change | employee.juan files overtime; manager.it rejects | - | 1. History 2. Open timeline | Timeline shows Submitted, Rejected | RequestHistoryTests.Timeline_ListsSubmittedAndRejected | UI | regression |
| TC-UT-001 | Undertime | Employee submits an undertime request | Logged in as employee.juan | Today, time out 15:30 | 1. File Undertime 2. Fill form 3. Submit | Toast "submitted (1.5 hours)"; status Pending | UndertimeRequestTests.Submit_ValidUndertime_IsPending | UI | smoke |
| TC-UT-002 | Undertime | 0 hours (time out 5:00 PM) is rejected | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | UndertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-UT-003 | Undertime | 0.5 hours (time out 4:30 PM) is accepted | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | UndertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-UT-004 | Undertime | 4.0 hours (time out 1:00 PM) is accepted | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | UndertimeRequestTests.Submit_HourBoundaries | UI | regression |
| TC-UT-005 | Undertime | 4.5 hours (time out 12:30 PM) is rejected | Logged in as employee.juan | See title (boundary value) | 1. Open form 2. Enter times 3. Submit | Valid values are submitted; invalid values show the hours error | UndertimeRequestTests.Submit_HourBoundaries | UI | regression |

## 2. Unit test cases

| Test Case ID | Module | Title | Preconditions | Test Data | Steps | Expected Result | Automated test (Class.Method) | Type | Category |
|---|---|---|---|---|---|---|---|---|---|
| TC-UNIT-AI-001 | AI Assistant | Without an API key the assistant is disabled and makes no call | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Without an API key the assistant is disabled and makes no call | AiAssistantTests.NoApiKey_IsDisabled_AndReturnsNull | Unit | unit |
| TC-UNIT-AI-002 | AI Assistant | A successful answer returns the text | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A successful answer returns the text | AiAssistantTests.SuccessfulResponse_ReturnsText | Unit | unit |
| TC-UNIT-AI-003 | AI Assistant | A failed call returns null instead of throwing | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A failed call returns null instead of throwing | AiAssistantTests.FailedResponse_ReturnsNull | Unit | unit |
| TC-UNIT-APR-001 | Approvals | Only pending requests can be approved or rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Only pending requests can be approved or rejected | ApprovalServiceTests.CheckCanProcess_NotPending_ReturnsError | Unit | unit |
| TC-UNIT-APR-002 | Approvals | A user cannot approve their own request | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A user cannot approve their own request | ApprovalServiceTests.CheckCanProcess_OwnRequest_ReturnsError | Unit | unit |
| TC-UNIT-APR-003 | Approvals | Rejection requires remarks | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Rejection requires remarks | ApprovalServiceTests.CheckCanProcess_RejectWithoutRemarks_ReturnsError | Unit | unit |
| TC-UNIT-APR-004 | Approvals | Rejection with remarks is allowed | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Rejection with remarks is allowed | ApprovalServiceTests.CheckCanProcess_RejectWithRemarks_IsAllowed | Unit | unit |
| TC-UNIT-APR-005 | Approvals | Approval remarks are optional | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Approval remarks are optional | ApprovalServiceTests.CheckCanProcess_ApproveWithoutRemarks_IsAllowed | Unit | unit |
| TC-UNIT-APR-006 | Approvals | The Admin (no employee record) can process any request | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | The Admin (no employee record) can process any request | ApprovalServiceTests.CheckCanProcess_AdminWithoutEmployee_IsAllowed | Unit | unit |
| TC-UNIT-APR-007 | Approvals | Managers only process requests of their department | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Managers only process requests of their department | ApprovalServiceTests.CanManage_ChecksRoleAndDepartment | Unit | unit |
| TC-UNIT-AUTH-001 | Auth | Demo password | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Demo password | PasswordHashingTests.HashPassword_ThenVerify_Succeeds | Unit | unit |
| TC-UNIT-AUTH-002 | Auth | Long pass phrase | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Long pass phrase | PasswordHashingTests.HashPassword_ThenVerify_Succeeds | Unit | unit |
| TC-UNIT-AUTH-003 | Auth | Unicode password | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Unicode password | PasswordHashingTests.HashPassword_ThenVerify_Succeeds | Unit | unit |
| TC-UNIT-AUTH-004 | Auth | Wrong password fails verification | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Wrong password fails verification | PasswordHashingTests.VerifyHashedPassword_WrongPassword_Fails | Unit | unit |
| TC-UNIT-AUTH-005 | Auth | Same password gives different hashes (random salt) | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Same password gives different hashes (random salt) | PasswordHashingTests.HashPassword_SamePasswordTwice_GivesDifferentHashes | Unit | unit |
| TC-UNIT-AUTH-006 | Auth | Seed script hash matches the documented demo password | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Seed script hash matches the documented demo password | PasswordHashingTests.SeedHash_VerifiesDemoPassword | Unit | unit |
| TC-UNIT-BAL-001 | Leave | Balance minus 1 day is allowed | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Balance minus 1 day is allowed | LeaveBalanceServiceTests.HasEnoughBalance_ChecksBoundaries | Unit | unit |
| TC-UNIT-BAL-002 | Leave | Exactly the balance is allowed | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Exactly the balance is allowed | LeaveBalanceServiceTests.HasEnoughBalance_ChecksBoundaries | Unit | unit |
| TC-UNIT-BAL-003 | Leave | Balance plus 1 day is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Balance plus 1 day is rejected | LeaveBalanceServiceTests.HasEnoughBalance_ChecksBoundaries | Unit | unit |
| TC-UNIT-BAL-004 | Leave | Remaining = allocated - used | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Remaining = allocated - used | LeaveBalanceServiceTests.GetRemaining_ReturnsAllocatedMinusUsed | Unit | unit |
| TC-UNIT-BAL-005 | Leave | Zero or negative days is never valid | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Zero or negative days is never valid | LeaveBalanceServiceTests.HasEnoughBalance_ZeroOrNegativeDays_ReturnsFalse | Unit | unit |
| TC-UNIT-BAL-006 | Leave | Deduct adds the approved days to used days | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Deduct adds the approved days to used days | LeaveBalanceServiceTests.Deduct_AddsDaysToUsedDays | Unit | unit |
| TC-UNIT-BAL-007 | Leave | Deducting the exact remaining balance leaves 0 | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Deducting the exact remaining balance leaves 0 | LeaveBalanceServiceTests.Deduct_ExactBalance_LeavesZero | Unit | unit |
| TC-UNIT-BAL-008 | Leave | Deduct more than the balance throws and changes nothing | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Deduct more than the balance throws and changes nothing | LeaveBalanceServiceTests.Deduct_MoreThanBalance_Throws | Unit | unit |
| TC-UNIT-CAL-001 | Leave | Same weekday counts as 1 day | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Same weekday counts as 1 day | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-002 | Leave | Same day on a Saturday counts as 0 | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Same day on a Saturday counts as 0 | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-003 | Leave | Friday to Monday skips the weekend (2 days) | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Friday to Monday skips the weekend (2 days) | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-004 | Leave | Full week Monday to Sunday is 5 days | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Full week Monday to Sunday is 5 days | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-005 | Leave | Two full weeks is 10 days | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Two full weeks is 10 days | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-006 | Leave | End before start returns 0 | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | End before start returns 0 | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-007 | Leave | Range across the new year (Thu-Fri) | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Range across the new year (Thu-Fri) | LeaveDayCalculatorTests.CountWorkingDays_ReturnsExpectedDays | Unit | unit |
| TC-UNIT-CAL-008 | Leave | Time of day is ignored | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Time of day is ignored | LeaveDayCalculatorTests.CountWorkingDays_IgnoresTimeOfDay | Unit | unit |
| TC-UNIT-LOG-001 | Tracking | Approving writes a Pending → Approved log row | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Approving writes a Pending → Approved log row | ApprovalServiceTests.ApplyDecision_Approve_UpdatesRequestAndReturnsLog | Unit | unit |
| TC-UNIT-LOG-002 | Tracking | Rejecting an overtime request writes a Rejected log row | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Rejecting an overtime request writes a Rejected log row | ApprovalServiceTests.ApplyDecision_RejectOvertime_ReturnsRejectedLog | Unit | unit |
| TC-UNIT-LOG-003 | Tracking | Cancelling writes a Cancelled log row | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Cancelling writes a Cancelled log row | ApprovalServiceTests.ApplyCancel_SetsCancelledAndReturnsLog | Unit | unit |
| TC-UNIT-LOG-004 | Tracking | A submitted request log has no previous status | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A submitted request log has no previous status | ApprovalServiceTests.CreateLog_Submitted_HasNoFromStatus | Unit | unit |
| TC-UNIT-OT-001 | Overtime | 0 hours is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 0 hours is rejected | RequestValidationServiceTests.IsValidOvertimeHours_Boundaries | Unit | unit |
| TC-UNIT-OT-002 | Overtime | 0.5 hours (minimum) is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 0.5 hours (minimum) is accepted | RequestValidationServiceTests.IsValidOvertimeHours_Boundaries | Unit | unit |
| TC-UNIT-OT-003 | Overtime | 8.0 hours (maximum) is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 8.0 hours (maximum) is accepted | RequestValidationServiceTests.IsValidOvertimeHours_Boundaries | Unit | unit |
| TC-UNIT-OT-004 | Overtime | 8.5 hours is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 8.5 hours is rejected | RequestValidationServiceTests.IsValidOvertimeHours_Boundaries | Unit | unit |
| TC-UNIT-OT-005 | Overtime | 1.25 hours is not a 0.5 step | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 1.25 hours is not a 0.5 step | RequestValidationServiceTests.IsValidOvertimeHours_Boundaries | Unit | unit |
| TC-UNIT-OT-006 | Overtime | Same start and end (0 h) is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Same start and end (0 h) is rejected | RequestValidationServiceTests.ValidateOvertime_ByStartAndEnd | Unit | unit |
| TC-UNIT-OT-007 | Overtime | 30 minutes is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 30 minutes is accepted | RequestValidationServiceTests.ValidateOvertime_ByStartAndEnd | Unit | unit |
| TC-UNIT-OT-008 | Overtime | 8 hours is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 8 hours is accepted | RequestValidationServiceTests.ValidateOvertime_ByStartAndEnd | Unit | unit |
| TC-UNIT-OT-009 | Overtime | 8.5 hours is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 8.5 hours is rejected | RequestValidationServiceTests.ValidateOvertime_ByStartAndEnd | Unit | unit |
| TC-UNIT-OT-010 | Overtime | End before start is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | End before start is rejected | RequestValidationServiceTests.ValidateOvertime_ByStartAndEnd | Unit | unit |
| TC-UNIT-OT-011 | Overtime | End time before start time gives the end-time message | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | End time before start time gives the end-time message | RequestValidationServiceTests.ValidateOvertime_EndBeforeStart_Message | Unit | unit |
| TC-UNIT-OT-012 | Overtime | Hours are calculated from start and end time | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Hours are calculated from start and end time | RequestValidationServiceTests.CalculateOvertimeHours_ReturnsDifference | Unit | unit |
| TC-UNIT-RV-001 | Requests | End date before start date is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | End date before start date is rejected | RequestValidationServiceTests.ValidateLeaveDates_EndBeforeStart_ReturnsError | Unit | unit |
| TC-UNIT-RV-002 | Requests | Same start and end date is valid | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Same start and end date is valid | RequestValidationServiceTests.ValidateLeaveDates_SameDay_IsValid | Unit | unit |
| TC-UNIT-RV-003 | Requests | Exactly 30 days in the past is allowed | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Exactly 30 days in the past is allowed | RequestValidationServiceTests.ValidateLeaveDates_LateFiling | Unit | unit |
| TC-UNIT-RV-004 | Requests | 31 days in the past is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 31 days in the past is rejected | RequestValidationServiceTests.ValidateLeaveDates_LateFiling | Unit | unit |
| TC-UNIT-RV-005 | Requests | Sick leave may be filed late | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Sick leave may be filed late | RequestValidationServiceTests.ValidateLeaveDates_LateFiling | Unit | unit |
| TC-UNIT-RV-006 | Requests | Requested days vs remaining balance | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Requested days vs remaining balance | RequestValidationServiceTests.ValidateBalance_Boundaries | Unit | unit |
| TC-UNIT-RV-007 | Requests | A weekend-only range (0 working days) is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A weekend-only range (0 working days) is rejected | RequestValidationServiceTests.ValidateBalance_ZeroDays_ReturnsError | Unit | unit |
| TC-UNIT-RV-008 | Requests | Overlap with a pending leave | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Overlap with a pending leave | RequestValidationServiceTests.HasOverlap_DependsOnStatus | Unit | unit |
| TC-UNIT-RV-009 | Requests | Overlap with an approved leave | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Overlap with an approved leave | RequestValidationServiceTests.HasOverlap_DependsOnStatus | Unit | unit |
| TC-UNIT-RV-010 | Requests | Rejected leave does not block | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Rejected leave does not block | RequestValidationServiceTests.HasOverlap_DependsOnStatus | Unit | unit |
| TC-UNIT-RV-011 | Requests | Cancelled leave does not block | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Cancelled leave does not block | RequestValidationServiceTests.HasOverlap_DependsOnStatus | Unit | unit |
| TC-UNIT-RV-012 | Requests | Back-to-back leaves do not overlap | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Back-to-back leaves do not overlap | RequestValidationServiceTests.HasOverlap_AdjacentRanges_ReturnsFalse | Unit | unit |
| TC-UNIT-RV-013 | Requests | A request being edited does not overlap with itself | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A request being edited does not overlap with itself | RequestValidationServiceTests.HasOverlap_ExcludesRequestBeingEdited | Unit | unit |
| TC-UNIT-RV-014 | Requests | A new range that contains an existing leave overlaps | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A new range that contains an existing leave overlaps | RequestValidationServiceTests.HasOverlap_RangeContainsExisting_ReturnsTrue | Unit | unit |
| TC-UNIT-RV-015 | Requests | Only pending requests can be modified | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Only pending requests can be modified | RequestValidationServiceTests.CanModify_OnlyPending | Unit | unit |
| TC-UNIT-RV-016 | Requests | Own-request check | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Own-request check | RequestValidationServiceTests.IsOwnRequest_ComparesEmployeeIds | Unit | unit |
| TC-UNIT-UT-001 | Undertime | 0 hours is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 0 hours is rejected | RequestValidationServiceTests.IsValidUndertimeHours_Boundaries | Unit | unit |
| TC-UNIT-UT-002 | Undertime | 0.5 hours (minimum) is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 0.5 hours (minimum) is accepted | RequestValidationServiceTests.IsValidUndertimeHours_Boundaries | Unit | unit |
| TC-UNIT-UT-003 | Undertime | 4.0 hours (maximum) is accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 4.0 hours (maximum) is accepted | RequestValidationServiceTests.IsValidUndertimeHours_Boundaries | Unit | unit |
| TC-UNIT-UT-004 | Undertime | 4.5 hours is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | 4.5 hours is rejected | RequestValidationServiceTests.IsValidUndertimeHours_Boundaries | Unit | unit |
| TC-UNIT-UT-005 | Undertime | Time out 5:00 PM = 0 h, rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Time out 5:00 PM = 0 h, rejected | RequestValidationServiceTests.ValidateUndertime_ByTimeOut | Unit | unit |
| TC-UNIT-UT-006 | Undertime | Time out 4:30 PM = 0.5 h, accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Time out 4:30 PM = 0.5 h, accepted | RequestValidationServiceTests.ValidateUndertime_ByTimeOut | Unit | unit |
| TC-UNIT-UT-007 | Undertime | Time out 1:00 PM = 4.0 h, accepted | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Time out 1:00 PM = 4.0 h, accepted | RequestValidationServiceTests.ValidateUndertime_ByTimeOut | Unit | unit |
| TC-UNIT-UT-008 | Undertime | Time out 12:30 PM = 4.5 h, rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Time out 12:30 PM = 4.5 h, rejected | RequestValidationServiceTests.ValidateUndertime_ByTimeOut | Unit | unit |
| TC-UNIT-VAL-001 | Validation | Date may be at most 30 days in the past | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Date may be at most 30 days in the past | DateNotBeforeAttributeTests.IsValid_ChecksDaysAgo | Unit | unit |
| TC-UNIT-VAL-003 | Validation | Error message names the field and the limit | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Error message names the field and the limit | DateNotBeforeAttributeTests.FormatErrorMessage_IncludesNameAndDays | Unit | unit |
| TC-UNIT-VAL-004 | Validation | A complete employee form has no errors | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | A complete employee form has no errors | FormViewModelValidationTests.Employee_Valid_HasNoErrors | Unit | unit |
| TC-UNIT-VAL-005 | Validation | Required employee fields | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Required employee fields | FormViewModelValidationTests.Employee_MissingRequiredField_HasError | Unit | unit |
| TC-UNIT-VAL-006 | Validation | Email format | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Email format | FormViewModelValidationTests.Employee_EmailFormat | Unit | unit |
| TC-UNIT-VAL-007 | Validation | Date hired cannot be in the future | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Date hired cannot be in the future | FormViewModelValidationTests.Employee_FutureDateHired_HasError | Unit | unit |
| TC-UNIT-VAL-008 | Validation | Leave end date before start date (IValidatableObject) | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Leave end date before start date (IValidatableObject) | FormViewModelValidationTests.LeaveForm_EndBeforeStart_HasEndDateError | Unit | unit |
| TC-UNIT-VAL-009 | Validation | Leave reason shorter than 5 characters | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Leave reason shorter than 5 characters | FormViewModelValidationTests.LeaveForm_ShortReason_HasError | Unit | unit |
| TC-UNIT-VAL-010 | Validation | Overtime end time must be after start time | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Overtime end time must be after start time | FormViewModelValidationTests.OvertimeForm_EndNotAfterStart_HasError | Unit | unit |
| TC-UNIT-VAL-011 | Validation | Undertime date older than 30 days is rejected | None (no database, no browser) | Values in the test method / TestData | Call the service or validator with the test data | Undertime date older than 30 days is rejected | FormViewModelValidationTests.UndertimeForm_OldDate_HasError | Unit | unit |

## 3. Execution Log

Add a new run for every time the suites are executed (for example during the demo). Status is Pass or Fail; failures get a Bug ID.

### Bugs found

| Bug ID | Found in | Description | Fix | Status |
|---|---|---|---|---|
| BUG-001 | Run 1, TC-EMP-005 | The test opened the delete page from the dashboard, but `EmployeesPage.Search` expected to already be on the Employees list, so the search box was not found (timeout). Test automation defect, not an app defect. | `Search()` in EmployeesPage, DepartmentsPage and RequestHistoryPage now opens the list first. | Fixed, passed in Run 2 |

### Runs

| Run # | Date | Tester | Test Case ID | Actual Result | Status (Pass/Fail) | Notes/Bug ID |
|---|---|---|---|---|---|---|
| 1 | 2026-11-26 | Claude (automated) | TC-APR-001 | As expected | Pass | First full run |
| 1 | 2026-11-26 | Claude (automated) | TC-APR-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-APR-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-APR-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-009 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-AUTH-010 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-DEPT-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-005 | Timeout waiting for the employee search box | Fail | BUG-001 |
| 1 | 2026-11-26 | Claude (automated) | TC-EMP-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-GEN-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-GEN-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-LV-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-OT-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-OT-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-OT-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-OT-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-OT-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-TRK-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-TRK-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UT-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UT-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UT-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UT-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UT-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-009 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-010 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-011 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-012 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-009 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-010 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-011 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-012 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-013 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-014 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-015 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-016 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-002 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-001 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-003 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-004 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-005 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-006 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-007 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-008 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-009 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-010 | As expected | Pass |  |
| 1 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-011 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-APR-001 | As expected | Pass | Full run after BUG-001 fix, fresh seed |
| 2 | 2026-11-26 | Claude (automated) | TC-APR-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-APR-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-APR-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-009 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-AUTH-010 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-DEPT-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-EMP-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-GEN-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-GEN-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-LV-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-OT-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-OT-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-OT-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-OT-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-OT-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-TRK-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-TRK-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UT-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UT-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UT-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UT-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UT-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AI-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-APR-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-AUTH-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-BAL-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-CAL-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-LOG-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-009 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-010 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-011 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-OT-012 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-009 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-010 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-011 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-012 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-013 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-014 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-015 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-RV-016 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-002 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-UT-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-001 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-003 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-004 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-005 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-006 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-007 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-008 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-009 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-010 | As expected | Pass |  |
| 2 | 2026-11-26 | Claude (automated) | TC-UNIT-VAL-011 | As expected | Pass |  |
| 3 | 2026-11-26 | Claude (automated) | TC-APR-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-AUTH-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-AUTH-002 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-AUTH-003 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-DEPT-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-EMP-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-GEN-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-GEN-002 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-LV-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-OT-001 | As expected | Pass | `--filter "Category=smoke"` |
| 3 | 2026-11-26 | Claude (automated) | TC-UT-001 | As expected | Pass | `--filter "Category=smoke"` |

**Run summary**

| Run # | Date | Suite | Total | Passed | Failed |
|---|---|---|---|---|---|
| 1 | 2026-11-26 | Unit | 107 | 107 | 0 |
| 1 | 2026-11-26 | UI (all) | 47 | 46 | 1 (BUG-001) |
| 2 | 2026-11-26 | Unit | 107 | 107 | 0 |
| 2 | 2026-11-26 | UI (all) | 47 | 47 | 0 |
| 3 | 2026-11-26 | UI (smoke) | 11 | 11 | 0 |
