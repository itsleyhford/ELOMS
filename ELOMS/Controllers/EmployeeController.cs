using ELOMS.Data;
using ELOMS.Models;
using ELOMS.Models.Enums;
using ELOMS.Data.Services;
using ELOMS.Models.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

[Authorize(Roles = "Admin")]
public class EmployeeController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<User> _hasher;
    private readonly LeaveBalanceService _balances;

    public EmployeeController(ApplicationDbContext db, IPasswordHasher<User> hasher, LeaveBalanceService balances)
    {
        _db = db;
        _hasher = hasher;
        _balances = balances;
    }

    public async Task<IActionResult> Index(string? search, int? departmentId, string? status, int page = 1)
    {
        var query = _db.Employees.Include(e => e.Department).Include(e => e.User).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(e => e.FirstName.Contains(search) || e.LastName.Contains(search)
                                     || e.EmployeeNo.Contains(search) || e.Email.Contains(search));
        }
        if (departmentId.HasValue)
        {
            query = query.Where(e => e.DepartmentId == departmentId);
        }
        if (status == "active") query = query.Where(e => e.IsActive);
        if (status == "inactive") query = query.Where(e => !e.IsActive);

        ViewData["Search"] = search;
        ViewData["Status"] = status;
        ViewData["Departments"] = new SelectList(await _db.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", departmentId);
        return View("EmployeeListView", await PagedResult<Employee>.CreateAsync(query.OrderBy(e => e.LastName).ThenBy(e => e.FirstName), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var employee = await _db.Employees
            .Include(e => e.Department).Include(e => e.Manager).Include(e => e.User)
            .FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }
        ViewData["Balances"] = await _balances.GetBalancesAsync(id, DateTime.Today.Year);
        return View("DetailsEmployeeView", employee);
    }

    public async Task<IActionResult> Create()
    {
        var model = new EmployeeFormViewModel { DateHired = DateTime.Today };
        await FillListsAsync(model);
        return View("AddEmployeeView", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(EmployeeFormViewModel model)
    {
        await CheckUniqueAsync(model);
        if (!string.IsNullOrWhiteSpace(model.Username) && await _db.Users.AnyAsync(u => u.Username == model.Username))
        {
            ModelState.AddModelError(nameof(model.Username), "This username is already taken.");
        }
        if (!ModelState.IsValid)
        {
            await FillListsAsync(model);
            return View("AddEmployeeView", model);
        }

        var employee = new Employee();
        CopyToEntity(model, employee);
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        // Optional login account for the new employee.
        if (!string.IsNullOrWhiteSpace(model.Username))
        {
            var user = new User { Username = model.Username.Trim(), Role = model.Role, EmployeeId = employee.Id, IsActive = employee.IsActive };
            user.PasswordHash = _hasher.HashPassword(user, model.Password!);
            _db.Users.Add(user);
            await _db.SaveChangesAsync();
        }

        // Give the new employee this year's leave balances (default days per leave type).
        await _balances.GetBalancesAsync(employee.Id, DateTime.Today.Year);

        TempData["Success"] = $"Employee {employee.FullName} created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var e = await _db.Employees.FindAsync(id);
        if (e == null)
        {
            return NotFound();
        }
        var model = new EmployeeFormViewModel
        {
            Id = e.Id, EmployeeNo = e.EmployeeNo, FirstName = e.FirstName, LastName = e.LastName, Email = e.Email,
            ContactNo = e.ContactNo, Position = e.Position, EmploymentType = e.EmploymentType, DateHired = e.DateHired,
            DepartmentId = e.DepartmentId, ManagerId = e.ManagerId, IsActive = e.IsActive
        };
        await FillListsAsync(model);
        return View("EditEmployeeView", model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EmployeeFormViewModel model)
    {
        var employee = await _db.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }
        model.Id = id;
        // Account fields are only used on Create.
        ModelState.Remove(nameof(model.Username));
        ModelState.Remove(nameof(model.Password));
        await CheckUniqueAsync(model);
        if (model.ManagerId == id)
        {
            ModelState.AddModelError(nameof(model.ManagerId), "An employee cannot be their own manager.");
        }
        if (!ModelState.IsValid)
        {
            await FillListsAsync(model);
            return View("EditEmployeeView", model);
        }

        CopyToEntity(model, employee);
        employee.UpdatedAt = DateTime.Now;
        if (employee.User != null)
        {
            employee.User.IsActive = employee.IsActive; // deactivating an employee also blocks their login
        }
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Employee {employee.FullName} updated.";
        return RedirectToAction(nameof(Details), new { id });
    }

    public async Task<IActionResult> Delete(int id)
    {
        var employee = await _db.Employees.Include(e => e.Department).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }
        // Tell the Admin up front whether this will be a real delete or a deactivation.
        ViewData["KeepReason"] = await GetKeepReasonAsync(employee);
        return View("DeleteEmployeeView", employee);
    }

    /// <summary>
    /// Employees linked to history (see GetKeepReasonAsync) are deactivated (is_active = 0) instead of
    /// deleted, because that history must stay complete (FKs are ON DELETE RESTRICT).
    /// Everyone else can be deleted for real.
    /// </summary>
    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var employee = await _db.Employees.Include(e => e.User).FirstOrDefaultAsync(e => e.Id == id);
        if (employee == null)
        {
            return NotFound();
        }

        var keepReason = await GetKeepReasonAsync(employee);
        if (keepReason != null)
        {
            employee.IsActive = false;
            employee.UpdatedAt = DateTime.Now;
            if (employee.User != null)
            {
                employee.User.IsActive = false;
            }
            await _db.SaveChangesAsync();
            TempData["Success"] = $"{employee.FullName} {keepReason}, so the record was deactivated instead of deleted.";
            return RedirectToAction(nameof(Index));
        }

        if (employee.User != null)
        {
            _db.Users.Remove(employee.User);
        }
        _db.Employees.Remove(employee); // leave_balances rows are removed by ON DELETE CASCADE
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Employee {employee.FullName} deleted.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> EditBalance(int id)
    {
        var balance = await _db.LeaveBalances.Include(b => b.Employee).Include(b => b.LeaveType).FirstOrDefaultAsync(b => b.Id == id);
        return balance == null ? NotFound() : View("EditBalanceEmployeeView", balance);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> EditBalance(int id, decimal allocatedDays)
    {
        var balance = await _db.LeaveBalances.Include(b => b.Employee).Include(b => b.LeaveType).FirstOrDefaultAsync(b => b.Id == id);
        if (balance == null)
        {
            return NotFound();
        }
        if (allocatedDays < balance.UsedDays || allocatedDays > 365)
        {
            ModelState.AddModelError(nameof(LeaveBalance.AllocatedDays), $"Allocated days must be between {balance.UsedDays:0.#} (already used) and 365.");
            return View("EditBalanceEmployeeView", balance);
        }
        balance.AllocatedDays = allocatedDays;
        balance.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"{balance.LeaveType?.Name} balance updated.";
        return RedirectToAction(nameof(Details), new { id = balance.EmployeeId });
    }

    /// <summary>
    /// Why an employee must be kept (deactivated) instead of deleted, or null when a real delete is safe.
    /// The record is kept when it is linked to history: their own requests, requests they processed
    /// as a manager, or employees who report to them.
    /// </summary>
    private async Task<string?> GetKeepReasonAsync(Employee employee)
    {
        if (await HasRequestHistoryAsync(employee.Id))
        {
            return "has leave, overtime or undertime requests";
        }
        var userId = employee.User?.Id ?? await _db.Users.Where(u => u.EmployeeId == employee.Id).Select(u => (int?)u.Id).FirstOrDefaultAsync();
        if (userId != null && await _db.RequestLogs.AnyAsync(l => l.ActedByUserId == userId))
        {
            return "has approved or rejected requests of other employees";
        }
        if (await _db.Employees.AnyAsync(e => e.ManagerId == employee.Id))
        {
            return "is the manager of other employees";
        }
        return null;
    }

    private async Task<bool> HasRequestHistoryAsync(int employeeId) =>
        await _db.LeaveRequests.AnyAsync(r => r.EmployeeId == employeeId)
        || await _db.OvertimeRequests.AnyAsync(r => r.EmployeeId == employeeId)
        || await _db.UndertimeRequests.AnyAsync(r => r.EmployeeId == employeeId);

    private async Task CheckUniqueAsync(EmployeeFormViewModel model)
    {
        if (await _db.Employees.AnyAsync(e => e.EmployeeNo == model.EmployeeNo && e.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.EmployeeNo), "This employee number is already used.");
        }
        if (await _db.Employees.AnyAsync(e => e.Email == model.Email && e.Id != model.Id))
        {
            ModelState.AddModelError(nameof(model.Email), "This email is already used.");
        }
    }

    private static void CopyToEntity(EmployeeFormViewModel m, Employee e)
    {
        e.EmployeeNo = m.EmployeeNo.Trim();
        e.FirstName = m.FirstName.Trim();
        e.LastName = m.LastName.Trim();
        e.Email = m.Email.Trim();
        e.ContactNo = m.ContactNo?.Trim();
        e.Position = m.Position.Trim();
        e.EmploymentType = m.EmploymentType;
        e.DateHired = m.DateHired!.Value.Date;
        e.DepartmentId = m.DepartmentId!.Value;
        e.ManagerId = m.ManagerId;
        e.IsActive = m.IsActive;
    }

    private async Task FillListsAsync(EmployeeFormViewModel model)
    {
        model.Departments = new SelectList(await _db.Departments.OrderBy(d => d.Name).ToListAsync(), "Id", "Name", model.DepartmentId);
        var managers = await _db.Employees.Where(e => e.IsActive && e.Id != model.Id)
            .OrderBy(e => e.LastName)
            .Select(e => new { e.Id, Name = e.FirstName + " " + e.LastName + " (" + e.Position + ")" })
            .ToListAsync();
        model.Managers = new SelectList(managers, "Id", "Name", model.ManagerId);
    }
}
