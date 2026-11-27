using ELOMS.UnitTests.TestData;
using ELOMS.Web.Data;
using ELOMS.Web.Models;
using ELOMS.Web.Services;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.UnitTests.Services;

[TestFixture]
[Category("unit")]
public class LeaveBalanceServiceTests
{
    private LeaveBalanceService _service = null!;

    [SetUp]
    public void SetUp()
    {
        // The pure methods tested here never touch the database, so the context has no provider.
        var db = new AppDbContext(new DbContextOptionsBuilder<AppDbContext>().Options);
        _service = new LeaveBalanceService(db);
    }

    [Test]
    [Description("TC-UNIT-BAL-004 Remaining = allocated - used")]
    public void GetRemaining_ReturnsAllocatedMinusUsed()
    {
        var balance = new LeaveBalance { AllocatedDays = 15, UsedDays = 3.5m };

        Assert.That(_service.GetRemaining(balance), Is.EqualTo(11.5m));
    }

    [TestCaseSource(typeof(LeaveBalanceTestData), nameof(LeaveBalanceTestData.Cases))]
    public bool HasEnoughBalance_ChecksBoundaries(decimal requestedDays)
    {
        return _service.HasEnoughBalance(LeaveBalanceTestData.Remaining, requestedDays);
    }

    [TestCase(0)]
    [TestCase(-1)]
    [Description("TC-UNIT-BAL-005 Zero or negative days is never valid")]
    public void HasEnoughBalance_ZeroOrNegativeDays_ReturnsFalse(decimal requestedDays)
    {
        Assert.That(_service.HasEnoughBalance(10, requestedDays), Is.False);
    }

    [Test]
    [Description("TC-UNIT-BAL-006 Deduct adds the approved days to used days")]
    public void Deduct_AddsDaysToUsedDays()
    {
        var balance = new LeaveBalance { AllocatedDays = 15, UsedDays = 3 };

        _service.Deduct(balance, 2);

        using (Assert.EnterMultipleScope())
        {
            Assert.That(balance.UsedDays, Is.EqualTo(5m), "used days");
            Assert.That(_service.GetRemaining(balance), Is.EqualTo(10m), "remaining days");
        }
    }

    [Test]
    [Description("TC-UNIT-BAL-007 Deducting the exact remaining balance leaves 0")]
    public void Deduct_ExactBalance_LeavesZero()
    {
        var balance = new LeaveBalance { AllocatedDays = 3, UsedDays = 0 };

        _service.Deduct(balance, 3);

        Assert.That(_service.GetRemaining(balance), Is.EqualTo(0m));
    }

    [Test]
    [Description("TC-UNIT-BAL-008 Deduct more than the balance throws and changes nothing")]
    public void Deduct_MoreThanBalance_Throws()
    {
        var balance = new LeaveBalance { AllocatedDays = 3, UsedDays = 1 };

        var ex = Assert.Throws<InvalidOperationException>(() => _service.Deduct(balance, 3));

        using (Assert.EnterMultipleScope())
        {
            Assert.That(ex!.Message, Does.Contain("Not enough leave balance"));
            Assert.That(balance.UsedDays, Is.EqualTo(1m), "used days must not change");
        }
    }
}
