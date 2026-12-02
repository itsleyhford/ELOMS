using System.Security.Claims;
using ELOMS.Data;
using ELOMS.Controllers.Extensions;
using ELOMS.Models;
using ELOMS.Models.Enums;
using ELOMS.Models.ViewModels;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Identity;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace ELOMS.Controllers;

public class AccountController : Controller
{
    private readonly ApplicationDbContext _db;
    private readonly IPasswordHasher<User> _hasher;

    public AccountController(ApplicationDbContext db, IPasswordHasher<User> hasher)
    {
        _db = db;
        _hasher = hasher;
    }

    [AllowAnonymous]
    public async Task<IActionResult> Login(string? returnUrl = null)
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(await BuildAuthPageAsync(new LoginViewModel { ReturnUrl = returnUrl }, null));
    }

    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Login([Bind(Prefix = "Login")] LoginViewModel model)
    {
        if (!ModelState.IsValid)
        {
            return View(await BuildAuthPageAsync(model, null));
        }

        var user = await _db.Users.Include(u => u.Employee)
            .FirstOrDefaultAsync(u => u.Username == model.Username.Trim());

        // Same message for "no such user" and "wrong password" so attackers cannot guess usernames.
        // The error key "Login" matches the form's field prefix, so only the login form shows it.
        if (user == null || _hasher.VerifyHashedPassword(user, user.PasswordHash, model.Password) == PasswordVerificationResult.Failed)
        {
            ModelState.AddModelError("Login", "Invalid username or password.");
            return View(await BuildAuthPageAsync(model, null));
        }

        if (!user.IsActive || (user.Employee != null && !user.Employee.IsActive))
        {
            // A self-registered account that HR has not activated yet has never logged in.
            var message = user.LastLoginAt == null
                ? "Your account is waiting for HR approval. You can sign in once it is activated."
                : "Your account is inactive. Please contact HR.";
            ModelState.AddModelError("Login", message);
            return View(await BuildAuthPageAsync(model, null));
        }

        user.LastLoginAt = DateTime.Now;
        await _db.SaveChangesAsync();

        // The claims below are stored in the encrypted auth cookie and read back on every request.
        var claims = new List<Claim>
        {
            new(ClaimTypes.NameIdentifier, user.Id.ToString()),
            new(ClaimTypes.Name, user.Username),
            new(ClaimTypes.Role, user.Role.ToString()),
            new(ClaimsPrincipalExtensions.FullNameClaim, user.Employee?.FullName ?? "System Administrator")
        };
        if (user.EmployeeId.HasValue)
        {
            claims.Add(new Claim(ClaimsPrincipalExtensions.EmployeeIdClaim, user.EmployeeId.Value.ToString()));
        }

        var identity = new ClaimsIdentity(claims, CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));

        TempData["Success"] = $"Welcome, {user.Employee?.FirstName ?? user.Username}!";
        if (!string.IsNullOrEmpty(model.ReturnUrl) && Url.IsLocalUrl(model.ReturnUrl))
        {
            return Redirect(model.ReturnUrl);
        }
        return RedirectToAction("Index", "Home");
    }

    [AllowAnonymous]
    public async Task<IActionResult> Register()
    {
        if (User.Identity?.IsAuthenticated == true)
        {
            return RedirectToAction("Index", "Home");
        }
        return View(await BuildAuthPageAsync(null, new RegisterViewModel()));
    }

    /// <summary>
    /// Self-registration. Creates an employee record and an Employee-role login, both inactive.
    /// HR (Admin) reviews the new employee and activates it from Employees &gt; Edit; until then
    /// the account cannot sign in. Nobody can register as Manager or Admin.
    /// </summary>
    [HttpPost]
    [AllowAnonymous]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Register([Bind(Prefix = "Register")] RegisterViewModel model)
    {
        var username = model.Username?.Trim() ?? "";
        var email = model.Email?.Trim() ?? "";

        if (await _db.Users.AnyAsync(u => u.Username == username))
        {
            ModelState.AddModelError("Register.Username", "This username is already taken.");
        }
        if (await _db.Employees.AnyAsync(e => e.Email == email))
        {
            ModelState.AddModelError("Register.Email", "This email is already registered.");
        }
        if (model.DepartmentId.HasValue && !await _db.Departments.AnyAsync(d => d.Id == model.DepartmentId))
        {
            ModelState.AddModelError("Register.DepartmentId", "Choose a department from the list.");
        }
        if (!ModelState.IsValid)
        {
            return View(await BuildAuthPageAsync(null, model));
        }

        // The employee and the login account are saved together: both or neither.
        await using var transaction = await _db.Database.BeginTransactionAsync();

        var employee = new Employee
        {
            EmployeeNo = await NextEmployeeNoAsync(),
            FirstName = model.FirstName.Trim(),
            LastName = model.LastName.Trim(),
            Email = email,
            Position = model.Position.Trim(),
            EmploymentType = EmploymentType.Probationary,
            DateHired = DateTime.Today,
            DepartmentId = model.DepartmentId!.Value,
            IsActive = false
        };
        _db.Employees.Add(employee);
        await _db.SaveChangesAsync();

        var user = new User { Username = username, Role = UserRole.Employee, EmployeeId = employee.Id, IsActive = false };
        user.PasswordHash = _hasher.HashPassword(user, model.Password);
        _db.Users.Add(user);
        await _db.SaveChangesAsync();

        await transaction.CommitAsync();

        TempData["Success"] = "Account created. HR will review it, and you can sign in once it is activated.";
        return RedirectToAction(nameof(Login));
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Logout()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        TempData["Success"] = "You have been logged out.";
        return RedirectToAction(nameof(Login));
    }

    [AllowAnonymous]
    public IActionResult AccessDenied()
    {
        Response.StatusCode = StatusCodes.Status403Forbidden;
        return View();
    }

    /// <summary>Builds the shared Login/Register page. Pass the form that was submitted; the other starts empty.</summary>
    private async Task<AuthViewModel> BuildAuthPageAsync(LoginViewModel? login, RegisterViewModel? register)
    {
        var departments = await _db.Departments.OrderBy(d => d.Name).ToListAsync();
        return new AuthViewModel
        {
            Login = login ?? new LoginViewModel(),
            Register = register ?? new RegisterViewModel(),
            ShowRegister = register != null,
            Departments = new SelectList(departments, nameof(Department.Id), nameof(Department.Name), register?.DepartmentId)
        };
    }

    /// <summary>Next number in the EMP-0001 series used by the seed data.</summary>
    private async Task<string> NextEmployeeNoAsync()
    {
        var numbers = await _db.Employees.Where(e => e.EmployeeNo.StartsWith("EMP-")).Select(e => e.EmployeeNo).ToListAsync();
        var max = numbers.Select(n => int.TryParse(n.AsSpan(4), out var x) ? x : 0).DefaultIfEmpty(0).Max();
        return $"EMP-{max + 1:0000}";
    }
}
