using ELOMS.Web.Data;
using ELOMS.Web.Models;
using ELOMS.Web.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Web.Controllers;

[Authorize(Roles = "Admin")]
public class DepartmentsController : Controller
{
    private readonly AppDbContext _db;

    public DepartmentsController(AppDbContext db)
    {
        _db = db;
    }

    public async Task<IActionResult> Index(string? search, int page = 1)
    {
        var query = _db.Departments.Include(d => d.Employees).AsQueryable();
        if (!string.IsNullOrWhiteSpace(search))
        {
            query = query.Where(d => d.Name.Contains(search) || (d.Description != null && d.Description.Contains(search)));
        }
        ViewData["Search"] = search;
        return View(await PagedResult<Department>.CreateAsync(query.OrderBy(d => d.Name), page));
    }

    public async Task<IActionResult> Details(int id)
    {
        var department = await _db.Departments
            .Include(d => d.Employees.OrderBy(e => e.LastName))
            .FirstOrDefaultAsync(d => d.Id == id);
        return department == null ? NotFound() : View(department);
    }

    public IActionResult Create() => View(new Department());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create([Bind("Name,Description")] Department department)
    {
        if (await _db.Departments.AnyAsync(d => d.Name == department.Name))
        {
            ModelState.AddModelError(nameof(Department.Name), "A department with this name already exists.");
        }
        if (!ModelState.IsValid)
        {
            return View(department);
        }

        _db.Departments.Add(department);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Department \"{department.Name}\" created.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Edit(int id)
    {
        var department = await _db.Departments.FindAsync(id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, [Bind("Id,Name,Description")] Department input)
    {
        var department = await _db.Departments.FindAsync(id);
        if (department == null)
        {
            return NotFound();
        }
        if (await _db.Departments.AnyAsync(d => d.Name == input.Name && d.Id != id))
        {
            ModelState.AddModelError(nameof(Department.Name), "A department with this name already exists.");
        }
        if (!ModelState.IsValid)
        {
            return View(input);
        }

        department.Name = input.Name;
        department.Description = input.Description;
        department.UpdatedAt = DateTime.Now;
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Department \"{department.Name}\" updated.";
        return RedirectToAction(nameof(Index));
    }

    public async Task<IActionResult> Delete(int id)
    {
        var department = await _db.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);
        return department == null ? NotFound() : View(department);
    }

    [HttpPost, ActionName("Delete")]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> DeleteConfirmed(int id)
    {
        var department = await _db.Departments.Include(d => d.Employees).FirstOrDefaultAsync(d => d.Id == id);
        if (department == null)
        {
            return NotFound();
        }

        // FK departments -> employees is ON DELETE RESTRICT: a department with employees cannot be deleted.
        if (department.Employees.Any())
        {
            TempData["Error"] = $"Cannot delete \"{department.Name}\" because it still has {department.Employees.Count} employee(s). Move them first.";
            return RedirectToAction(nameof(Index));
        }

        _db.Departments.Remove(department);
        await _db.SaveChangesAsync();
        TempData["Success"] = $"Department \"{department.Name}\" deleted.";
        return RedirectToAction(nameof(Index));
    }
}
