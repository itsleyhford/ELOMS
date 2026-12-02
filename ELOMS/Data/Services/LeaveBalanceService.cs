using ELOMS.Data;
using ELOMS.Models;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Data.Services;

/// <summary>Reads and updates leave balances (allocated vs. used days per year).</summary>
public class LeaveBalanceService
{
    private readonly ApplicationDbContext _db;

    public LeaveBalanceService(ApplicationDbContext db)
    {
        _db = db;
    }

    // ----- Pure rules (unit tested, no database) -----

    public decimal GetRemaining(LeaveBalance balance) => balance.AllocatedDays - balance.UsedDays;

    /// <summary>Business rule 3: a leave cannot exceed the remaining balance.</summary>
    public bool HasEnoughBalance(decimal remainingDays, decimal requestedDays) =>
        requestedDays > 0 && requestedDays <= remainingDays;

    /// <summary>Adds the approved days to used_days. Throws if the balance is not enough.</summary>
    public void Deduct(LeaveBalance balance, decimal days)
    {
        if (!HasEnoughBalance(GetRemaining(balance), days))
        {
            throw new InvalidOperationException(
                $"Not enough leave balance. Remaining: {GetRemaining(balance):0.#} day(s), requested: {days:0.#} day(s).");
        }
        balance.UsedDays += days;
        balance.UpdatedAt = DateTime.Now;
    }

    // ----- Database methods -----

    /// <summary>
    /// Gets the balance row for an employee, leave type and year. If the row does not exist yet
    /// (for example the first leave filed for next year), it is created from the leave type's
    /// default days so every employee automatically gets a balance each year.
    /// </summary>
    public async Task<LeaveBalance?> GetOrCreateBalanceAsync(int employeeId, int leaveTypeId, int year)
    {
        var balance = await _db.LeaveBalances
            .Include(b => b.LeaveType)
            .FirstOrDefaultAsync(b => b.EmployeeId == employeeId && b.LeaveTypeId == leaveTypeId && b.Year == year);
        if (balance != null)
        {
            return balance;
        }

        var leaveType = await _db.LeaveTypes.FindAsync(leaveTypeId);
        if (leaveType == null)
        {
            return null;
        }

        balance = new LeaveBalance
        {
            EmployeeId = employeeId,
            LeaveTypeId = leaveTypeId,
            Year = year,
            AllocatedDays = leaveType.DefaultDaysPerYear,
            UsedDays = 0,
            LeaveType = leaveType
        };
        _db.LeaveBalances.Add(balance);
        try
        {
            await _db.SaveChangesAsync();
        }
        catch (DbUpdateException)
        {
            // Another request created the same row at the same moment (UNIQUE employee/type/year).
            // Forget our copy and read the one that was saved.
            _db.Entry(balance).State = EntityState.Detached;
            balance = await _db.LeaveBalances.Include(b => b.LeaveType)
                .FirstAsync(b => b.EmployeeId == employeeId && b.LeaveTypeId == leaveTypeId && b.Year == year);
        }
        return balance;
    }

    /// <summary>All balances of one employee for one year (one row per leave type).</summary>
    public async Task<List<LeaveBalance>> GetBalancesAsync(int employeeId, int year)
    {
        var typeIds = await _db.LeaveTypes.OrderBy(t => t.Name).Select(t => t.Id).ToListAsync();
        var result = new List<LeaveBalance>();
        foreach (var typeId in typeIds)
        {
            var balance = await GetOrCreateBalanceAsync(employeeId, typeId, year);
            if (balance != null)
            {
                result.Add(balance);
            }
        }
        return result;
    }
}
