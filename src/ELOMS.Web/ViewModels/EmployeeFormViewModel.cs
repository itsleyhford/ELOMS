using System.ComponentModel.DataAnnotations;
using ELOMS.Web.Models.Enums;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELOMS.Web.ViewModels;

public class EmployeeFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Employee No. is required.")]
    [StringLength(20)]
    [Display(Name = "Employee No.")]
    public string EmployeeNo { get; set; } = string.Empty;

    [Required(ErrorMessage = "First name is required.")]
    [StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Last name is required.")]
    [StringLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Email is required.")]
    [EmailAddress(ErrorMessage = "Enter a valid email address.")]
    [StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone(ErrorMessage = "Enter a valid contact number.")]
    [StringLength(20)]
    [Display(Name = "Contact No.")]
    public string? ContactNo { get; set; }

    [Required(ErrorMessage = "Position is required.")]
    [StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "Employment Type")]
    public EmploymentType EmploymentType { get; set; } = EmploymentType.Regular;

    [Required(ErrorMessage = "Date hired is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Date Hired")]
    public DateTime? DateHired { get; set; }

    [Required(ErrorMessage = "Department is required.")]
    [Display(Name = "Department")]
    public int? DepartmentId { get; set; }

    [Display(Name = "Manager")]
    public int? ManagerId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    // Optional login account (only on Create).
    [StringLength(50, MinimumLength = 3)]
    [Display(Name = "Username (optional)")]
    public string? Username { get; set; }

    [StringLength(100, MinimumLength = 8, ErrorMessage = "Password must be at least 8 characters.")]
    [DataType(DataType.Password)]
    [Display(Name = "Initial Password")]
    public string? Password { get; set; }

    [Display(Name = "Role")]
    public UserRole Role { get; set; } = UserRole.Employee;

    public IEnumerable<SelectListItem> Departments { get; set; } = Enumerable.Empty<SelectListItem>();
    public IEnumerable<SelectListItem> Managers { get; set; } = Enumerable.Empty<SelectListItem>();

    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (DateHired.HasValue && DateHired.Value.Date > DateTime.Today)
        {
            yield return new ValidationResult("Date hired cannot be in the future.", new[] { nameof(DateHired) });
        }
        if (!string.IsNullOrWhiteSpace(Username) && string.IsNullOrWhiteSpace(Password) && Id == null)
        {
            yield return new ValidationResult("Enter an initial password for the new account.", new[] { nameof(Password) });
        }
        if (Role == UserRole.Admin && !string.IsNullOrWhiteSpace(Username))
        {
            yield return new ValidationResult("Employee accounts can only be Manager or Employee.", new[] { nameof(Role) });
        }
    }
}
