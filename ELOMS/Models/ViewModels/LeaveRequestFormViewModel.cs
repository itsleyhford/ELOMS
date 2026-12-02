using System.ComponentModel.DataAnnotations;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace ELOMS.Models.ViewModels;

public class LeaveRequestFormViewModel : IValidatableObject
{
    public int? Id { get; set; }

    [Required(ErrorMessage = "Please select a leave type.")]
    [Display(Name = "Leave Type")]
    public int? LeaveTypeId { get; set; }

    [Required(ErrorMessage = "Start date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "Start Date")]
    public DateTime? StartDate { get; set; }

    [Required(ErrorMessage = "End date is required.")]
    [DataType(DataType.Date)]
    [Display(Name = "End Date")]
    public DateTime? EndDate { get; set; }

    [Required(ErrorMessage = "Reason is required.")]
    [StringLength(500, MinimumLength = 5, ErrorMessage = "Reason must be between 5 and 500 characters.")]
    public string Reason { get; set; } = string.Empty;

    public IEnumerable<SelectListItem> LeaveTypes { get; set; } = Enumerable.Empty<SelectListItem>();

    /// <summary>Cross-field rule: the end date cannot be before the start date.</summary>
    public IEnumerable<ValidationResult> Validate(ValidationContext validationContext)
    {
        if (StartDate.HasValue && EndDate.HasValue && EndDate.Value.Date < StartDate.Value.Date)
        {
            yield return new ValidationResult("End date must be on or after the start date.", new[] { nameof(EndDate) });
        }
    }
}
