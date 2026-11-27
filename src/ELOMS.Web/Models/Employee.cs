using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using ELOMS.Web.Models.Enums;

namespace ELOMS.Web.Models;

public class Employee
{
    public int Id { get; set; }

    [Required, StringLength(20)]
    [Display(Name = "Employee No.")]
    public string EmployeeNo { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "First Name")]
    public string FirstName { get; set; } = string.Empty;

    [Required, StringLength(50)]
    [Display(Name = "Last Name")]
    public string LastName { get; set; } = string.Empty;

    [Required, EmailAddress, StringLength(100)]
    public string Email { get; set; } = string.Empty;

    [Phone, StringLength(20)]
    [Display(Name = "Contact No.")]
    public string? ContactNo { get; set; }

    [Required, StringLength(100)]
    public string Position { get; set; } = string.Empty;

    [Display(Name = "Employment Type")]
    public EmploymentType EmploymentType { get; set; } = EmploymentType.Regular;

    [DataType(DataType.Date)]
    [Display(Name = "Date Hired")]
    public DateTime DateHired { get; set; }

    [Display(Name = "Department")]
    public int DepartmentId { get; set; }

    [Display(Name = "Manager")]
    public int? ManagerId { get; set; }

    [Display(Name = "Active")]
    public bool IsActive { get; set; } = true;

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public Department? Department { get; set; }
    public Employee? Manager { get; set; }
    public User? User { get; set; }
    public ICollection<LeaveBalance> LeaveBalances { get; set; } = new List<LeaveBalance>();

    [NotMapped]
    [Display(Name = "Name")]
    public string FullName => $"{FirstName} {LastName}";
}
