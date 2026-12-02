using ELOMS.Data;
using ELOMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

[Authorize(Roles = "Admin")]
public class LeaveTypeController : Controller
{
    private readonly ApplicationDbContext _db;

    public LeaveTypeController(ApplicationDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index() =>
        View("LeaveTypeListView", await _db.LeaveTypes.OrderBy(t => t.Name).ToListAsync());

    public IActionResult Create() => View("AddLeaveTypeView", new LeaveType { IsPaid = true });

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,DefaultDaysPerYear,IsPaid,RequiresAttachment")] LeaveType leaveType)
    {
        if (await _db.LeaveTypes.AnyAsync(t => t.Name == leaveType.Name))
        {
            ModelState.AddModelError(nameof(LeaveType.Name), "A leave type with this name already exists.");
        }
        if (!ModelState.IsValid)
        {
            return View("AddLeaveTypeView", leaveType);
        }
        _db.LeaveTypes.Add(leaveType);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Leave type \"{leaveType.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id);
        return leaveType == null ? NotFound() : View("EditLeaveTypeView", leaveType);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,DefaultDaysPerYear,IsPaid,RequiresAttachment")] LeaveType input)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id);
        if (leaveType == null)
        {
            return NotFound();
        }
        if (await _db.LeaveTypes.AnyAsync(t => t.Name == input.Name && t.Id != id))
        {
            ModelState.AddModelError(nameof(LeaveType.Name), "A leave type with this name already exists.");
        }
        if (!ModelState.IsValid)
        {
            return View("EditLeaveTypeView", input);
        }
        leaveType.Name = input.Name;
        leaveType.DefaultDaysPerYear = input.DefaultDaysPerYear;
        leaveType.IsPaid = input.IsPaid;
        leaveType.RequiresAttachment = input.RequiresAttachment;
        leaveType.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Leave type \"{leaveType.Name}\" updated. Existing balances are not changed.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id);
        if (leaveType == null)
        {
            return NotFound();
        }
        ViewData["InUse"] = await _db.LeaveRequests.AnyAsync(r => r.LeaveTypeId == id);
        return View("DeleteLeaveTypeView", leaveType);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var leaveType = await _db.LeaveTypes.FindAsync(id);
        if (leaveType == null)
        {
            return NotFound();
        }
        if (await _db.LeaveRequests.AnyAsync(r => r.LeaveTypeId == id))
        {
            TempData["Error"] = $"\"{leaveType.Name}\" is used by leave requests and cannot be deleted.";
            return RedirectToAction(nameof(Index));
        }
        // Balances of an unused leave type can go together with it.
        _db.LeaveBalances.RemoveRange(_db.LeaveBalances.Where(b => b.LeaveTypeId == id));
        _db.LeaveTypes.Remove(leaveType);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Leave type \"{leaveType.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }
}
