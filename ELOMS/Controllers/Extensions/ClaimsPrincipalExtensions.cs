using System.Security.Claims;

namespace ELOMS.Controllers.Extensions;

/// <summary>Helpers to read the values we put into the auth cookie at login.</summary>
public static class ClaimsPrincipalExtensions
{
    public const string EmployeeIdClaim = "EmployeeId";
    public const string FullNameClaim = "FullName";

    public static int GetUserId(this ClaimsPrincipal user) =>
        int.Parse(user.FindFirstValue(ClaimTypes.NameIdentifier) ?? "0");

    /// <summary>The employee record of the logged-in user, or null for the Admin account.</summary>
    public static int? GetEmployeeId(this ClaimsPrincipal user) =>
        int.TryParse(user.FindFirstValue(EmployeeIdClaim), out var id) ? id : null;

    public static string GetFullName(this ClaimsPrincipal user) =>
        user.FindFirstValue(FullNameClaim) ?? user.Identity?.Name ?? "";

    public static bool IsAdmin(this ClaimsPrincipal user) => user.IsInRole("Admin");
    public static bool IsManager(this ClaimsPrincipal user) => user.IsInRole("Manager");
}
