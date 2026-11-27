using ELOMS.Web.Data;
using ELOMS.Web.Models;
using ELOMS.Web.Models.Enums;
using ELOMS.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.UnitTests.Services;

[TestFixture]
[Category("unit")]
public class ApprovalServiceTests
{
    private const int ManagerUserId = 2;
    private const int ManagerEmployeeId = 1;
    private const int OwnerEmployeeId = 4;
    private static readonly DateTime Now = new(2026, 11, 26, 9, 30, 0);

    private ApprovalService _service = null!;

    [SetUp]
    public void SetUp()
    {
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().Options);
        var rules = new RequestValidationService();
        _service = new ApprovalService(db, new LeaveBalanceService(db), rules);
    }

    private static LeaveRequest PendingLeave() => new()
    {
        Id = 12, EmployeeId = OwnerEmployeeId, LeaveTypeId = 1, TotalDays = 2,
        StartDate = new DateTime(2026, 12, 7), EndDate = new DateTime(2026, 12, 8), Status = RequestStatus.Pending
    };

    // ----- Rules 7, 8, 9 -----

    [TestCase(RequestStatus.Approved)]
    [TestCase(RequestStatus.Rejected)]
    [TestCase(RequestStatus.Cancelled)]
    [Description("TC-UNIT-APR-001 Only pending requests can be approved or rejected")]
    public void CheckCanProcess_NotPending_ReturnsError(RequestStatus status)
    {
        var request = PendingLeave();
        request.Status = status;

        var error = _service.CheckCanProcess(request, ManagerEmployeeId, approve: true, remarks: null);

        Assert.That(error, Is.EqualTo("Only pending requests can be approved or rejected."));
    }

    [Test]
    [Description("TC-UNIT-APR-002 A user cannot approve their own request")]
    public void CheckCanProcess_OwnRequest_ReturnsError()
    {
        var error = _service.CheckCanProcess(PendingLeave(), OwnerEmployeeId, approve: true, remarks: null);

        Assert.That(error, Is.EqualTo("You cannot approve or reject your own request."));
    }

    [TestCase(null)]
    [TestCase("")]
    [TestCase("   ")]
    [Description("TC-UNIT-APR-003 Rejection requires remarks")]
    public void CheckCanProcess_RejectWithoutRemarks_ReturnsError(string? remarks)
    {
        var error = _service.CheckCanProcess(PendingLeave(), ManagerEmployeeId, approve: false, remarks: remarks);

        Assert.That(error, Is.EqualTo("Remarks are required when rejecting a request."));
    }

    [Test]
    [Description("TC-UNIT-APR-004 Rejection with remarks is allowed")]
    public void CheckCanProcess_RejectWithRemarks_IsAllowed()
    {
        Assert.That(_service.CheckCanProcess(PendingLeave(), ManagerEmployeeId, false, "Busy week"), Is.Null);
    }

    [Test]
    [Description("TC-UNIT-APR-005 Approval remarks are optional")]
    public void CheckCanProcess_ApproveWithoutRemarks_IsAllowed()
    {
        Assert.That(_service.CheckCanProcess(PendingLeave(), ManagerEmployeeId, true, null), Is.Null);
    }

    [Test]
    [Description("TC-UNIT-APR-006 The Admin (no employee record) can process any request")]
    public void CheckCanProcess_AdminWithoutEmployee_IsAllowed()
    {
        Assert.That(_service.CheckCanProcess(PendingLeave(), actingEmployeeId: null, approve: true, remarks: null), Is.Null);
    }

    // ----- Department authorization -----

    [TestCase(UserRole.Admin, null, 3, ExpectedResult = true)]
    [TestCase(UserRole.Manager, 1, 1, ExpectedResult = true)]
    [TestCase(UserRole.Manager, 1, 2, ExpectedResult = false)]
    [TestCase(UserRole.Manager, null, 1, ExpectedResult = false)]
    [TestCase(UserRole.Employee, 1, 1, ExpectedResult = false)]
    [Description("TC-UNIT-APR-007 Managers only process requests of their department")]
    public bool CanManage_ChecksRoleAndDepartment(UserRole role, int? managerDept, int ownerDept) =>
        _service.CanManage(role, managerDept, ownerDept);

    // ----- Rule 11: history log -----

    [Test]
    [Description("TC-UNIT-LOG-001 Approving writes a Pending → Approved log row")]
    public void ApplyDecision_Approve_UpdatesRequestAndReturnsLog()
    {
        var request = PendingLeave();

        var log = _service.ApplyDecision(request, approve: true, ManagerUserId, "  Enjoy  ", Now);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(request.Status, Is.EqualTo(RequestStatus.Approved), "request status");
            Assert.That(request.ProcessedByUserId, Is.EqualTo(ManagerUserId), "processed by");
            Assert.That(request.ProcessedAt, Is.EqualTo(Now), "processed at");
            Assert.That(request.Remarks, Is.EqualTo("Enjoy"), "remarks are trimmed");
            Assert.That(log.RequestKind, Is.EqualTo(RequestKind.Leave), "log kind");
            Assert.That(log.RequestId, Is.EqualTo(12), "log request id");
            Assert.That(log.Action, Is.EqualTo(RequestAction.Approved), "log action");
            Assert.That(log.FromStatus, Is.EqualTo(RequestStatus.Pending), "log from");
            Assert.That(log.ToStatus, Is.EqualTo(RequestStatus.Approved), "log to");
            Assert.That(log.ActedByUserId, Is.EqualTo(ManagerUserId), "log user");
        }
    }

    [Test]
    [Description("TC-UNIT-LOG-002 Rejecting an overtime request writes a Rejected log row")]
    public void ApplyDecision_RejectOvertime_ReturnsRejectedLog()
    {
        var request = new OvertimeRequest { Id = 3, EmployeeId = OwnerEmployeeId, Status = RequestStatus.Pending };

        var log = _service.ApplyDecision(request, approve: false, ManagerUserId, "Not needed", Now);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(request.Status, Is.EqualTo(RequestStatus.Rejected));
            Assert.That(log.RequestKind, Is.EqualTo(RequestKind.Overtime));
            Assert.That(log.Action, Is.EqualTo(RequestAction.Rejected));
            Assert.That(log.Remarks, Is.EqualTo("Not needed"));
        }
    }

    [Test]
    [Description("TC-UNIT-LOG-003 Cancelling writes a Cancelled log row")]
    public void ApplyCancel_SetsCancelledAndReturnsLog()
    {
        var request = new UndertimeRequest { Id = 8, EmployeeId = OwnerEmployeeId, Status = RequestStatus.Pending };

        var log = _service.ApplyCancel(request, actingUserId: 5, Now);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(request.Status, Is.EqualTo(RequestStatus.Cancelled));
            Assert.That(log.RequestKind, Is.EqualTo(RequestKind.Undertime));
            Assert.That(log.Action, Is.EqualTo(RequestAction.Cancelled));
            Assert.That(log.FromStatus, Is.EqualTo(RequestStatus.Pending));
            Assert.That(log.ToStatus, Is.EqualTo(RequestStatus.Cancelled));
        }
    }

    [Test]
    [Description("TC-UNIT-LOG-004 A submitted request log has no previous status")]
    public void CreateLog_Submitted_HasNoFromStatus()
    {
        var log = ApprovalService.CreateLog(RequestKind.Leave, 1, RequestAction.Submitted, null, RequestStatus.Pending, 5, "   ", Now);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(log.FromStatus, Is.Null);
            Assert.That(log.ToStatus, Is.EqualTo(RequestStatus.Pending));
            Assert.That(log.Remarks, Is.Null, "blank remarks are stored as null");
            Assert.That(log.ActedAt, Is.EqualTo(Now));
        }
    }
}
