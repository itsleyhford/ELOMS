using System.ComponentModel.DataAnnotations;

namespace ELOMS.Models;

public class LeaveType
{
    public int Id { get; set; }

    [Required, StringLength(50)]
    public string Name { get; set; } = string.Empty;

    [Range(0, 365)]
    [Display(Name = "Default Days per Year")]
    public decimal DefaultDaysPerYear { get; set; }

    [Display(Name = "Paid")]
    public bool IsPaid { get; set; } = true;

    [Display(Name = "Requires a supporting document (handed to HR)")]
    public bool RequiresAttachment { get; set; }

    public DateTime CreatedAt { get; set; } = DateTime.Now;
    public DateTime UpdatedAt { get; set; } = DateTime.Now;

    /// <summary>Sick leave is the only type that may be filed late (business rule 1).</summary>
    public bool IsSickLeave => Name.Equals("Sick", StringComparison.OrdinalIgnoreCase);
}
