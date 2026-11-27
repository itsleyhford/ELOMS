using ELOMS.UnitTests.TestData;
using ELOMS.Web.Models;
using ELOMS.Web.Models.Enums;
using ELOMS.Web.Services;

namespace ELOMS.UnitTests.Services;

[TestFixture]
[Category("unit")]
public class RequestValidationServiceTests
{
    private static readonly DateTime Today = new(2026, 11, 26);
    private RequestValidationService _rules = null!;

    [SetUp]
    public void SetUp()
    {
        _rules = new RequestValidationService();
    }

    // ----- Rule 1: dates -----

    [Test]
    [Description("TC-UNIT-RV-001 End date before start date is rejected")]
    public void ValidateLeaveDates_EndBeforeStart_ReturnsError()
    {
        var error = _rules.ValidateLeaveDates(Today.AddDays(5), Today.AddDays(4), Today, isSickLeave: false);

        Assert.That(error, Is.EqualTo("End date must be on or after the start date."));
    }

    [Test]
    [Description("TC-UNIT-RV-002 Same start and end date is valid")]
    public void ValidateLeaveDates_SameDay_IsValid()
    {
        Assert.That(_rules.ValidateLeaveDates(Today, Today, Today, false), Is.Null);
    }

    [TestCase(30, false, true, Description = "TC-UNIT-RV-003 Exactly 30 days in the past is allowed")]
    [TestCase(31, false, false, Description = "TC-UNIT-RV-004 31 days in the past is rejected")]
    [TestCase(60, true, true, Description = "TC-UNIT-RV-005 Sick leave may be filed late")]
    public void ValidateLeaveDates_LateFiling(int daysAgo, bool isSick, bool expectedValid)
    {
        var start = Today.AddDays(-daysAgo);

        var error = _rules.ValidateLeaveDates(start, start, Today, isSick);

        Assert.That(error == null, Is.EqualTo(expectedValid), $"Error was: {error}");
    }

    // ----- Rule 3: balance -----

    [TestCase(4, 5, true)]
    [TestCase(5, 5, true)]
    [TestCase(6, 5, false)]
    [Description("TC-UNIT-RV-006 Requested days vs remaining balance")]
    public void ValidateBalance_Boundaries(decimal requested, decimal remaining, bool expectedValid)
    {
        Assert.That(_rules.ValidateBalance(requested, remaining) == null, Is.EqualTo(expectedValid));
    }

    [Test]
    [Description("TC-UNIT-RV-007 A weekend-only range (0 working days) is rejected")]
    public void ValidateBalance_ZeroDays_ReturnsError()
    {
        Assert.That(_rules.ValidateBalance(0, 10), Does.Contain("working day"));
    }

    // ----- Rule 4: overlap -----

    private static LeaveRequest Leave(int id, DateTime start, DateTime end, RequestStatus status) =>
        new() { Id = id, EmployeeId = 1, StartDate = start, EndDate = end, Status = status };

    [TestCase(RequestStatus.Pending, true, Description = "TC-UNIT-RV-008 Overlap with a pending leave")]
    [TestCase(RequestStatus.Approved, true, Description = "TC-UNIT-RV-009 Overlap with an approved leave")]
    [TestCase(RequestStatus.Rejected, false, Description = "TC-UNIT-RV-010 Rejected leave does not block")]
    [TestCase(RequestStatus.Cancelled, false, Description = "TC-UNIT-RV-011 Cancelled leave does not block")]
    public void HasOverlap_DependsOnStatus(RequestStatus existingStatus, bool expected)
    {
        var existing = new[] { Leave(10, new DateTime(2026, 12, 1), new DateTime(2026, 12, 3), existingStatus) };

        var result = _rules.HasOverlap(new DateTime(2026, 12, 3), new DateTime(2026, 12, 4), existing);

        Assert.That(result, Is.EqualTo(expected));
    }

    [Test]
    [Description("TC-UNIT-RV-012 Back-to-back leaves do not overlap")]
    public void HasOverlap_AdjacentRanges_ReturnsFalse()
    {
        var existing = new[] { Leave(10, new DateTime(2026, 12, 1), new DateTime(2026, 12, 3), RequestStatus.Approved) };

        Assert.That(_rules.HasOverlap(new DateTime(2026, 12, 4), new DateTime(2026, 12, 5), existing), Is.False);
    }

    [Test]
    [Description("TC-UNIT-RV-013 A request being edited does not overlap with itself")]
    public void HasOverlap_ExcludesRequestBeingEdited()
    {
        var existing = new[] { Leave(10, new DateTime(2026, 12, 1), new DateTime(2026, 12, 3), RequestStatus.Pending) };

        Assert.That(_rules.HasOverlap(new DateTime(2026, 12, 1), new DateTime(2026, 12, 2), existing, excludeRequestId: 10), Is.False);
    }

    [Test]
    [Description("TC-UNIT-RV-014 A new range that contains an existing leave overlaps")]
    public void HasOverlap_RangeContainsExisting_ReturnsTrue()
    {
        var existing = new[] { Leave(10, new DateTime(2026, 12, 2), new DateTime(2026, 12, 2), RequestStatus.Pending) };

        Assert.That(_rules.HasOverlap(new DateTime(2026, 11, 30), new DateTime(2026, 12, 4), existing), Is.True);
    }

    // ----- Rule 5: overtime -----

    [TestCaseSource(typeof(HoursTestData), nameof(HoursTestData.OvertimeHours))]
    public bool IsValidOvertimeHours_Boundaries(decimal hours) => _rules.IsValidOvertimeHours(hours);

    [TestCaseSource(typeof(HoursTestData), nameof(HoursTestData.OvertimeTimes))]
    public void ValidateOvertime_ByStartAndEnd(TimeSpan start, TimeSpan end, bool expectedValid)
    {
        var error = _rules.ValidateOvertime(start, end);

        Assert.That(error == null, Is.EqualTo(expectedValid), $"Error was: {error}");
    }

    [Test]
    [Description("TC-UNIT-OT-011 End time before start time gives the end-time message")]
    public void ValidateOvertime_EndBeforeStart_Message()
    {
        Assert.That(_rules.ValidateOvertime(new TimeSpan(20, 0, 0), new TimeSpan(18, 0, 0)),
            Is.EqualTo("End time must be after start time."));
    }

    [Test]
    [Description("TC-UNIT-OT-012 Hours are calculated from start and end time")]
    public void CalculateOvertimeHours_ReturnsDifference()
    {
        Assert.That(_rules.CalculateOvertimeHours(new TimeSpan(17, 30, 0), new TimeSpan(21, 0, 0)), Is.EqualTo(3.5m));
    }

    // ----- Rule 6: undertime -----

    [TestCaseSource(typeof(HoursTestData), nameof(HoursTestData.UndertimeHours))]
    public bool IsValidUndertimeHours_Boundaries(decimal hours) => _rules.IsValidUndertimeHours(hours);

    [TestCaseSource(typeof(HoursTestData), nameof(HoursTestData.UndertimeTimeOuts))]
    public void ValidateUndertime_ByTimeOut(TimeSpan timeOut, decimal expectedHours, bool expectedValid)
    {
        using (Assert.EnterMultipleScope())
        {
            Assert.That(_rules.CalculateUndertimeHours(timeOut), Is.EqualTo(expectedHours), "hours");
            Assert.That(_rules.ValidateUndertime(timeOut) == null, Is.EqualTo(expectedValid), "valid");
        }
    }

    // ----- Rule 7 and ownership -----

    [TestCase(RequestStatus.Pending, ExpectedResult = true)]
    [TestCase(RequestStatus.Approved, ExpectedResult = false)]
    [TestCase(RequestStatus.Rejected, ExpectedResult = false)]
    [TestCase(RequestStatus.Cancelled, ExpectedResult = false)]
    [Description("TC-UNIT-RV-015 Only pending requests can be modified")]
    public bool CanModify_OnlyPending(RequestStatus status) => _rules.CanModify(status);

    [TestCase(5, 5, ExpectedResult = true)]
    [TestCase(5, 6, ExpectedResult = false)]
    [TestCase(5, null, ExpectedResult = false)]
    [Description("TC-UNIT-RV-016 Own-request check")]
    public bool IsOwnRequest_ComparesEmployeeIds(int requestEmployeeId, int? userEmployeeId) =>
        _rules.IsOwnRequest(requestEmployeeId, userEmployeeId);
}
