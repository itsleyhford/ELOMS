using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;

namespace ELOMS.Web.Models;

/// <summary>How many days of one leave type an employee has for one year.</summary>
public class LeaveBalance
{
    public int Id { get; set; }
    public int EmployeeId { get; set; }
    public int LeaveTypeId { get; set; }
    public int Year { get; set; }

    [Range(0, 365)]
    [Display(Name = "Allocated Days")]
    public decimal AllocatedDays { get; set; }

    [Range(0, 365)]
    [Display(Name = "Used Days")]
    public decimal UsedDays { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    public Employee? Employee { get; set; }
    public LeaveType? LeaveType { get; set; }

    [NotMapped]
    public decimal RemainingDays => AllocatedDays - UsedDays;
}
